using Microsoft.AspNetCore.SignalR;

namespace Tracking.Api.Hubs;

public sealed class ShipmentHub : Hub
{
    // Khách hàng đăng ký theo dõi một mã bưu gửi.
    public Task WatchShipment(string trackingCode)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
        {
            throw new HubException("Mã theo dõi không hợp lệ.");
        }

        return Groups.AddToGroupAsync(
            Context.ConnectionId,
            ShipmentGroups.ForTrackingCode(trackingCode)
        );
    }

    // Khách hàng ngừng theo dõi một mã bưu gửi.
    public Task StopWatchingShipment(string trackingCode)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
        {
            return Task.CompletedTask;
        }

        return Groups.RemoveFromGroupAsync(
            Context.ConnectionId,
            ShipmentGroups.ForTrackingCode(trackingCode)
        );
    }
}

public static class ShipmentGroups
{
    public static string ForTrackingCode(string trackingCode)
    {
        return $"shipment:{trackingCode.Trim().ToUpperInvariant()}";
    }
}
