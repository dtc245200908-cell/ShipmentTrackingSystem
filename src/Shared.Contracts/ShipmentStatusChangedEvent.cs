namespace Shared.Contracts;

public sealed class ShipmentStatusChangedEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();

    public string TrackingCode { get; init; } = string.Empty;

    public string Status { get; init; } = string.Empty;

    public string? Location { get; init; }

    public DateTimeOffset OccurredAt { get; init; }
}
