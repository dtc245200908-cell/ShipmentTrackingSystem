
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Kho dữ liệu tạm thời trong bộ nhớ.
var shipments = new List<ShipmentDto>();

// 1. Kiểm tra API.
app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        service = "Tracking.Api",
        status = "running"
    });
});

// 2. Tạo bưu gửi mới.
app.MapPost("/shipments", (CreateShipmentRequest request) =>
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

    // Sinh mã theo dõi duy nhất.
    var trackingCode =
        "SP" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();

    var shipment = new ShipmentDto(
        trackingCode,
        request.SenderName.Trim(),
        request.RecipientName.Trim(),
        "Created",
        null,
        DateTimeOffset.UtcNow
    );

    shipments.Add(shipment);

    return Results.Created(
        $"/shipments/{shipment.TrackingCode}",
        shipment
    );
});

// 3. Tra cứu bưu gửi theo mã theo dõi.
app.MapGet("/shipments/{trackingCode}", (string trackingCode) =>
{
    var shipment = shipments.FirstOrDefault(item =>
        string.Equals(
            item.TrackingCode,
            trackingCode,
            StringComparison.OrdinalIgnoreCase
        )
    );

    if (shipment is null)
    {
        return Results.NotFound(
            new ApiError(
                "SHIPMENT_NOT_FOUND",
                "Không tìm thấy bưu gửi."
            )
        );
    }

    return Results.Ok(shipment);
});

app.Run();

// DTO yêu cầu tạo bưu gửi.
record CreateShipmentRequest(
    string SenderName,
    string RecipientName
);

// DTO phản hồi thông tin bưu gửi.
record ShipmentDto(
    string TrackingCode,
    string SenderName,
    string RecipientName,
    string Status,
    string? CurrentLocation,
    DateTimeOffset CreatedAt
);

// DTO phản hồi lỗi.
record ApiError(
    string Code,
    string Message
);
