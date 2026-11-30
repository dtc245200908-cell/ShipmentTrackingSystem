namespace Tracking.Domain.Entities;

public class Shipment
{
    public string TrackingCode { get; set; } = string.Empty;

    public string SenderName { get; set; } = string.Empty;

    public string RecipientName { get; set; } = string.Empty;

    public string Status { get; set; } = "Created";

    public string? CurrentLocation { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    // Một bưu gửi có nhiều sự kiện trạng thái.
    public ICollection<ShipmentEvent> Events { get; set; }
        = new List<ShipmentEvent>();
}
