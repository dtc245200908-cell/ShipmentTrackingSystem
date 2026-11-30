using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Tracking.Api.Hubs;
using Tracking.Application.Interfaces;
using Tracking.Domain.Entities;
using Tracking.Infrastructure.Data;
using Tracking.Infrastructure.Repositories;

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

var app = builder.Build();

var allowedStatuses = new[]
{
    "Created",
    "InTransit",
    "AtHub",
    "Delivered",
    "Failed"
};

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

    var shipment = new Shipment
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
        IShipmentRepository repository,
        IHubContext<ShipmentHub> hubContext) =>
{
    if (string.IsNullOrWhiteSpace(request.Status))
    {
        return Results.BadRequest(
            new ApiError(
                "INVALID_STATUS",
                "Vui lòng nhập trạng thái bưu gửi."
            )
        );
    }

    var normalizedStatus = allowedStatuses.FirstOrDefault(status =>
        status.Equals(
            request.Status.Trim(),
            StringComparison.OrdinalIgnoreCase
        )
    );

    if (normalizedStatus is null)
    {
        return Results.BadRequest(
            new ApiError(
                "INVALID_STATUS",
                "Trạng thái phải là Created, InTransit, AtHub, Delivered hoặc Failed."
            )
        );
    }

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

    var updatedAt = DateTimeOffset.UtcNow;

    shipment.Status = normalizedStatus;

    if (!string.IsNullOrWhiteSpace(request.Location))
    {
        shipment.CurrentLocation = request.Location.Trim();
    }

    var shipmentEvent = new ShipmentEvent
    {
        TrackingCode = shipment.TrackingCode,
        Status = normalizedStatus,
        Location = shipment.CurrentLocation,
        OccurredAt = updatedAt
    };

    // Lưu trạng thái mới và lịch sử vào cùng một lần SaveChanges.
    await repository.UpdateStatusAsync(shipment, shipmentEvent);

    var message = new ShipmentStatusMessage(
        shipment.TrackingCode,
        shipment.Status,
        shipment.CurrentLocation,
        updatedAt
    );

    // Chỉ gửi thông báo đến khách hàng theo dõi đúng mã bưu gửi.
    await hubContext.Clients
        .Group(ShipmentGroups.ForTrackingCode(shipment.TrackingCode))
        .SendAsync("ShipmentStatusChanged", message);

    return Results.Ok(new
    {
        message = "Cập nhật trạng thái bưu gửi thành công.",
        shipment = new ShipmentDto(
            shipment.TrackingCode,
            shipment.SenderName,
            shipment.RecipientName,
            shipment.Status,
            shipment.CurrentLocation,
            shipment.CreatedAt
        )
    });
});

// 6. Endpoint kết nối SignalR.
app.MapHub<ShipmentHub>("/hubs/shipments");

app.Run();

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
