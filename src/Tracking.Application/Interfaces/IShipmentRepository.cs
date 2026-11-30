using Tracking.Domain.Entities;

namespace Tracking.Application.Interfaces;

public interface IShipmentRepository
{
    Task<Shipment?> GetByTrackingCodeAsync(
        string trackingCode,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Shipment shipment,
        ShipmentEvent initialEvent,
        CancellationToken cancellationToken = default);

    Task UpdateStatusAsync(
        Shipment shipment,
        ShipmentEvent shipmentEvent,
        CancellationToken cancellationToken = default);

    Task<List<ShipmentEvent>> GetHistoryAsync(
        string trackingCode,
        CancellationToken cancellationToken = default);
}
