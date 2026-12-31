using Shared.Contracts;

namespace Tracking.Application.Interfaces;

public interface IShipmentEventPublisher
{
    Task PublishAsync(
        ShipmentStatusChangedEvent shipmentEvent,
        CancellationToken cancellationToken = default);
}
