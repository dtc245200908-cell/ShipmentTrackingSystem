
using System.Net.Http.Json;
using Microsoft.AspNetCore.SignalR.Client;

var apiBaseUrl = args.Length > 0
    ? args[0]
    : "http://localhost:5100";

var trackingCode = args.Length > 1
    ? args[1]
    : "";

if (string.IsNullOrWhiteSpace(trackingCode))
{
    Console.Write("Nhap ma theo doi buu gui: ");
    trackingCode = Console.ReadLine() ?? "";
}

if (string.IsNullOrWhiteSpace(trackingCode))
{
    Console.WriteLine("Ma theo doi khong duoc de trong.");
    return;
}

using var http = new HttpClient
{
    BaseAddress = new Uri(apiBaseUrl)
};

Console.WriteLine("\nDang tra cuu buu gui...");

try
{
    var response = await http.GetAsync(
        $"/shipments/{Uri.EscapeDataString(trackingCode)}");

    if (!response.IsSuccessStatusCode)
    {
        var error = await response.Content
            .ReadFromJsonAsync<ApiError>();

        Console.WriteLine($"\nLoi HTTP: {(int)response.StatusCode}");
        Console.WriteLine($"{error?.Code}: {error?.Message}");
        return;
    }

    var shipment = await response.Content
        .ReadFromJsonAsync<ShipmentDto>();

    if (shipment is null)
    {
        Console.WriteLine("Khong doc duoc thong tin buu gui.");
        return;
    }

    Console.WriteLine("\n================================");
    Console.WriteLine("       THONG TIN BUU GUI");
    Console.WriteLine("================================");
    Console.WriteLine($"Ma theo doi: {shipment.TrackingCode}");
    Console.WriteLine($"Nguoi gui: {shipment.SenderName}");
    Console.WriteLine($"Nguoi nhan: {shipment.RecipientName}");
    Console.WriteLine($"Trang thai: {shipment.Status}");
    Console.WriteLine(
        $"Vi tri hien tai: {shipment.CurrentLocation ?? "Chua cap nhat"}");
    Console.WriteLine($"Thoi diem tao: {shipment.CreatedAt}");
    Console.WriteLine("================================");

    var notificationUrl = args.Length > 2
        ? args[2]
        : "http://localhost:5300";

    await using var connection = new HubConnectionBuilder()
        .WithUrl($"{notificationUrl.TrimEnd('/')}/hubs/shipments")
        .WithAutomaticReconnect()
        .Build();

    connection.On<ShipmentStatusChangedEvent>(
        "ShipmentStatusChanged",
        notification =>
        {
            Console.WriteLine("\n===== THONG BAO MOI =====");
            Console.WriteLine($"Ma theo doi: {notification.TrackingCode}");
            Console.WriteLine($"Trang thai: {notification.Status}");
            Console.WriteLine(
                $"Vi tri: {notification.Location ?? "Chua cap nhat"}");
            Console.WriteLine($"Thoi diem: {notification.OccurredAt}");
            Console.WriteLine("=========================");
        });

    await connection.StartAsync();

    await connection.InvokeAsync(
        "SubscribeToShipment",
        trackingCode);

    Console.WriteLine(
        "\nDang lang nghe thong bao. Nhan Ctrl+C de thoat.");

    await Task.Delay(Timeout.InfiniteTimeSpan);
}
catch (HttpRequestException ex)
{
    Console.WriteLine("Khong the ket noi den Tracking API.");
    Console.WriteLine(ex.Message);
}
catch (Exception ex)
{
    Console.WriteLine("Loi khi ket noi hoac nhan thong bao.");
    Console.WriteLine(ex.Message);
}

record ShipmentDto(
    string TrackingCode,
    string SenderName,
    string RecipientName,
    string Status,
    string? CurrentLocation,
    DateTimeOffset CreatedAt
);

record ApiError(
    string Code,
    string Message
);

record ShipmentStatusChangedEvent(
    Guid EventId,
    string TrackingCode,
    string Status,
    string? Location,
    DateTimeOffset OccurredAt
);
