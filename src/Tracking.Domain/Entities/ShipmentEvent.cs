namespace Tracking.Domain.Entities;

public class ShipmentEvent
{
    public long Id { get; set; }

    public string TrackingCode { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string? Location { get; set; }

    public DateTimeOffset OccurredAt { get; set; }

    // Quan hệ với bưu gửi.
    public Shipment? Shipment { get; set; }
}
