using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Tracking.Api.Hubs;
using Tracking.Application.Interfaces;
using Tracking.Domain.Entities;
using ShipmentEntity = Tracking.Domain.Entities.Shipment;
using Tracking.Infrastructure.Data;
using Tracking.Infrastructure.Messaging;
using Tracking.Infrastructure.Repositories;
using Shared.Contracts;
using Grpc.Core;
using Grpc.Net.Client;
using ShipmentStatusGrpcClient =
    global::Shipment.Contracts.ShipmentStatusService.ShipmentStatusServiceClient;
using GrpcUpdateShipmentStatusRequest =
    global::Shipment.Contracts.UpdateShipmentStatusRequest;

var builder = WebApplication.CreateBuilder(args);

// Đăng ký SignalR.
builder.Services.AddSignalR();

// Đọc chuỗi kết nối PostgreSQL.
var connectionString =
    builder.Configuration.GetConnectionString("TrackingDatabase")
    ?? throw new InvalidOperationException(
        "Chưa cấu hình ConnectionStrings:TrackingDatabase."
    );

// Đăng ký EF Core và Repository.
builder.Services.AddDbContext<TrackingDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<IShipmentRepository, ShipmentRepository>();
builder.Services.AddSingleton<IShipmentEventPublisher, RabbitMqShipmentEventPublisher>();

// Đăng ký kết nối đến Shipment gRPC Server.
var grpcAddress =
    builder.Configuration["Grpc:ShipmentServiceUrl"]
    ?? throw new InvalidOperationException(
        "Chưa cấu hình Grpc:ShipmentServiceUrl."
    );

builder.Services.AddSingleton(_ =>
    GrpcChannel.ForAddress(grpcAddress)
);

builder.Services.AddSingleton(serviceProvider =>
    new ShipmentStatusGrpcClient(
        serviceProvider.GetRequiredService<GrpcChannel>()
    )
);
var app = builder.Build();



// 1. Kiểm tra API.
app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        service = "Tracking.Api",
        status = "running"
    });
});

// 2. Tạo bưu gửi mới và lưu PostgreSQL.
app.MapPost("/shipments", async (
    CreateShipmentRequest request,
    IShipmentRepository repository) =>
{
    if (string.IsNullOrWhiteSpace(request.SenderName) ||
        string.IsNullOrWhiteSpace(request.RecipientName))
    {
        return Results.BadRequest(
            new ApiError(
                "INVALID_SHIPMENT",
                "Vui lòng nhập đầy đủ thông tin người gửi và người nhận."
            )
        );
    }

    var trackingCode =
        "SP" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();

    var createdAt = DateTimeOffset.UtcNow;

    var shipment = new ShipmentEntity
{
        TrackingCode = trackingCode,
        SenderName = request.SenderName.Trim(),
        RecipientName = request.RecipientName.Trim(),
        Status = "Created",
        CurrentLocation = null,
        CreatedAt = createdAt
    };

    var initialEvent = new ShipmentEvent
    {
        TrackingCode = trackingCode,
        Status = "Created",
        Location = null,
        OccurredAt = createdAt
    };

    await repository.AddAsync(shipment, initialEvent);

    var response = new ShipmentDto(
        shipment.TrackingCode,
        shipment.SenderName,
        shipment.RecipientName,
        shipment.Status,
        shipment.CurrentLocation,
        shipment.CreatedAt
    );

    return Results.Created(
        $"/shipments/{trackingCode}",
        response
    );
});

// 3. Tra cứu thông tin bưu gửi.
app.MapGet("/shipments/{trackingCode}", async (
    string trackingCode,
    IShipmentRepository repository) =>
{
    var shipment = await repository.GetByTrackingCodeAsync(trackingCode);

    if (shipment is null)
    {
        return Results.NotFound(
            new ApiError(
                "SHIPMENT_NOT_FOUND",
                "Không tìm thấy bưu gửi."
            )
        );
    }

    return Results.Ok(new ShipmentDto(
        shipment.TrackingCode,
        shipment.SenderName,
        shipment.RecipientName,
        shipment.Status,
        shipment.CurrentLocation,
        shipment.CreatedAt
    ));
});

// 4. Tra cứu lịch sử bưu gửi.
app.MapGet("/shipments/{trackingCode}/history", async (
    string trackingCode,
    IShipmentRepository repository) =>
{
    var shipment = await repository.GetByTrackingCodeAsync(trackingCode);

    if (shipment is null)
    {
        return Results.NotFound(
            new ApiError(
                "SHIPMENT_NOT_FOUND",
                "Không tìm thấy bưu gửi."
            )
        );
    }

    var history = await repository.GetHistoryAsync(trackingCode);

    var response = history.Select(item => new ShipmentEventDto(
        item.Id,
        item.TrackingCode,
        item.Status,
        item.Location,
        item.OccurredAt
    )).ToList();

    return Results.Ok(response);
});

// 5. Cập nhật trạng thái, lưu lịch sử và phát thông báo SignalR.
app.MapPost(
    "/shipments/{trackingCode}/events",
    async (
        string trackingCode,
        UpdateShipmentStatusRequest request,
        ShipmentStatusGrpcClient grpcClient,
        IHubContext<ShipmentHub> hubContext,
        IShipmentEventPublisher eventPublisher,
        CancellationToken cancellationToken) =>
{
    try
    {
        var grpcRequest = new GrpcUpdateShipmentStatusRequest
        {
            TrackingCode = trackingCode,
            Status = request.Status ?? "",
            Location = request.Location ?? ""
        };

        var response = await grpcClient.UpdateShipmentStatusAsync(
            grpcRequest,
            deadline: DateTime.UtcNow.AddSeconds(5),
            cancellationToken: cancellationToken
        );

        var currentLocation =
            string.IsNullOrWhiteSpace(response.CurrentLocation)
                ? null
                : response.CurrentLocation;

        var updatedAt = response.UpdatedAt.ToDateTimeOffset();

        var message = new ShipmentStatusMessage(
            response.TrackingCode,
            response.Status,
            currentLocation,
            updatedAt
        );

        var signalRTask = SendSignalRAsync(
            hubContext,
            response.TrackingCode,
            message,
            cancellationToken
        );
        var publishTask = eventPublisher.PublishAsync(
            new ShipmentStatusChangedEvent
            {
                TrackingCode = response.TrackingCode,
                Status = response.Status,
                Location = currentLocation,
                OccurredAt = updatedAt
            },
            cancellationToken
        );
        await Task.WhenAll(signalRTask, publishTask);

        return Results.Ok(new
        {
            message = "Cập nhật trạng thái bưu gửi thành công.",
            shipment = new ShipmentDto(
                response.TrackingCode,
                response.SenderName,
                response.RecipientName,
                response.Status,
                currentLocation,
                response.CreatedAt.ToDateTimeOffset()
            )
        });
    }
    catch (RpcException exception)
    {
        return exception.StatusCode switch
        {
            StatusCode.InvalidArgument =>
                Results.BadRequest(
                    new ApiError("INVALID_STATUS", exception.Status.Detail)
                ),

            StatusCode.NotFound =>
                Results.NotFound(
                    new ApiError("SHIPMENT_NOT_FOUND", exception.Status.Detail)
                ),

            StatusCode.DeadlineExceeded =>
                Results.Json(
                    new ApiError("GRPC_TIMEOUT", "Dịch vụ cập nhật quá thời gian chờ."),
                    statusCode: 504
                ),

            StatusCode.Unavailable =>
                Results.Json(
                    new ApiError("GRPC_UNAVAILABLE", "Dịch vụ gRPC hiện không khả dụng."),
                    statusCode: 503
                ),

            _ =>
                Results.Json(
                    new ApiError("GRPC_ERROR", "Có lỗi xảy ra khi cập nhật bưu gửi."),
                    statusCode: 502
                )
        };
    }
});


// 6. Endpoint kết nối SignalR.
app.MapHub<ShipmentHub>("/hubs/shipments");

app.Run();

static async Task SendSignalRAsync(
    IHubContext<ShipmentHub> hubContext,
    string trackingCode,
    ShipmentStatusMessage message,
    CancellationToken cancellationToken)
{
    await hubContext.Clients
        .Group(ShipmentGroups.ForTrackingCode(trackingCode))
        .SendAsync(
            "ShipmentStatusChanged",
            message,
            cancellationToken
        );
}

// DTO yêu cầu tạo bưu gửi.
record CreateShipmentRequest(
    string SenderName,
    string RecipientName
);

// DTO thông tin bưu gửi.
record ShipmentDto(
    string TrackingCode,
    string SenderName,
    string RecipientName,
    string Status,
    string? CurrentLocation,
    DateTimeOffset CreatedAt
);

// DTO yêu cầu cập nhật trạng thái.
record UpdateShipmentStatusRequest(
    string Status,
    string? Location
);

// DTO lịch sử trạng thái.
record ShipmentEventDto(
    long Id,
    string TrackingCode,
    string Status,
    string? Location,
    DateTimeOffset OccurredAt
);

// DTO thông báo SignalR.
record ShipmentStatusMessage(
    string TrackingCode,
    string Status,
    string? CurrentLocation,
    DateTimeOffset UpdatedAt
);

// DTO phản hồi lỗi.
record ApiError(
    string Code,
    string Message
);