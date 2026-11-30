using Microsoft.EntityFrameworkCore;
using Tracking.Application.Interfaces;
using Tracking.Domain.Entities;
using Tracking.Infrastructure.Data;

namespace Tracking.Infrastructure.Repositories;

public class ShipmentRepository : IShipmentRepository
{
    private readonly TrackingDbContext _context;

    public ShipmentRepository(TrackingDbContext context)
    {
        _context = context;
    }

    public async Task<Shipment?> GetByTrackingCodeAsync(
        string trackingCode,
        CancellationToken cancellationToken = default)
    {
        return await _context.Shipments
            .Include(s => s.Events)
            .FirstOrDefaultAsync(
                s => s.TrackingCode == trackingCode.Trim().ToUpperInvariant(),
                cancellationToken);
    }

    public async Task AddAsync(
        Shipment shipment,
        ShipmentEvent initialEvent,
        CancellationToken cancellationToken = default)
    {
        initialEvent.TrackingCode = shipment.TrackingCode;
        initialEvent.Shipment = shipment;

        shipment.Events.Add(initialEvent);

        await _context.Shipments.AddAsync(
            shipment,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateStatusAsync(
        Shipment shipment,
        ShipmentEvent shipmentEvent,
        CancellationToken cancellationToken = default)
    {
        shipmentEvent.TrackingCode = shipment.TrackingCode;
        shipmentEvent.Shipment = shipment;

        shipment.Events.Add(shipmentEvent);

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<ShipmentEvent>> GetHistoryAsync(
        string trackingCode,
        CancellationToken cancellationToken = default)
    {
        return await _context.ShipmentEvents
            .AsNoTracking()
            .Where(e =>
                e.TrackingCode == trackingCode.Trim().ToUpperInvariant())
            .OrderBy(e => e.OccurredAt)
            .ToListAsync(cancellationToken);
    }
}
