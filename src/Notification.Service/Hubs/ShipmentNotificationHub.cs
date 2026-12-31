
using Microsoft.AspNetCore.SignalR;

namespace Notification.Service.Hubs;

public sealed class ShipmentNotificationHub : Hub
{
    public async Task SubscribeToShipment(string trackingCode)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
        {
            throw new HubException("Ma theo doi khong hop le.");
        }

        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            $"shipment:{trackingCode.Trim()}");
    }

    public async Task UnsubscribeFromShipment(string trackingCode)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
        {
            return;
        }

        await Groups.RemoveFromGroupAsync(
            Context.ConnectionId,
            $"shipment:{trackingCode.Trim()}");
    }
}
