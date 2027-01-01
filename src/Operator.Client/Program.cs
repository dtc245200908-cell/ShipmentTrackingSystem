
using System.Net;
using System.Net.Http.Json;

var apiBaseUrl = args.Length > 0
    ? args[0]
    : "http://localhost:5100";

using var http = new HttpClient
{
    BaseAddress = new Uri(apiBaseUrl)
};

Console.WriteLine("================================");
Console.WriteLine("    SHIPMENT OPERATOR CLIENT");
Console.WriteLine("================================");

Console.Write("Nhap ten nguoi gui: ");
var senderName = Console.ReadLine() ?? "";

Console.Write("Nhap ten nguoi nhan: ");
var recipientName = Console.ReadLine() ?? "";

try
{
    // 1. Tao buu gui.
    var request = new CreateShipmentRequest(
        senderName,
        recipientName
    );

    var response = await http.PostAsJsonAsync(
        "/shipments",
        request
    );

    if (response.StatusCode != HttpStatusCode.Created)
    {
        await DisplayApiError(response);
        return;
    }

    var shipment = await response.Content
        .ReadFromJsonAsync<ShipmentDto>();

    if (shipment is null)
    {
        Console.WriteLine("Khong doc duoc du lieu phan hoi.");
        return;
    }

    Console.WriteLine("\nTao buu gui thanh cong!");
    DisplayShipment(shipment);

    // 2. Hoi cap nhat trang thai.
    Console.Write("\nBan co muon cap nhat trang thai? (y/n): ");
    var choice = Console.ReadLine()?.Trim();

    if (!string.Equals(choice, "y", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Ket thuc thao tac.");
        return;
    }

    // 3. Chon trang thai.
    string[] allowedStatuses =
    {
        "Created",
        "InTransit",
        "AtHub",
        "Delivered",
        "Failed"
    };

    Console.WriteLine("\n--- CAC TRANG THAI ---");

    foreach (var status in allowedStatuses)
    {
        Console.WriteLine($"- {status}");
    }

    Console.Write("\nNhap trang thai moi: ");
    var newStatus = Console.ReadLine()?.Trim() ?? "";

    var normalizedStatus = allowedStatuses.FirstOrDefault(status =>
        status.Equals(newStatus, StringComparison.OrdinalIgnoreCase));

    if (normalizedStatus is null)
    {
        Console.WriteLine("Trang thai khong hop le.");
        return;
    }

    // 4. Nhap vi tri.
    Console.Write("Nhap vi tri moi (co the de trong): ");
    var location = Console.ReadLine();

    // 5. Gui yeu cau cap nhat.
    var updateRequest = new UpdateShipmentStatusRequest(
        normalizedStatus,
        string.IsNullOrWhiteSpace(location) ? null : location.Trim()
    );

    var updateResponse = await http.PostAsJsonAsync(
        $"/shipments/{Uri.EscapeDataString(shipment.TrackingCode)}/events",
        updateRequest
    );

    if (!updateResponse.IsSuccessStatusCode)
    {
        await DisplayApiError(updateResponse);
        return;
    }

    var updateResult = await updateResponse.Content
    .ReadFromJsonAsync<UpdateShipmentResponse>();

Console.WriteLine("\nCap nhat trang thai thanh cong!");

if (updateResult?.Shipment is not null)
{
    DisplayShipment(updateResult.Shipment);
}
else
{
    Console.WriteLine("Khong doc duoc thong tin bưu gui sau cap nhat.");
}
}
catch (HttpRequestException ex)
{
    Console.WriteLine("Khong the ket noi den Tracking API.");
    Console.WriteLine(ex.Message);
}
catch (Exception ex)
{
    Console.WriteLine("Da xay ra loi.");
    Console.WriteLine(ex.Message);
}

static void DisplayShipment(ShipmentDto shipment)
{
    Console.WriteLine("\n--- CHI TIET BUU GUI ---");
    Console.WriteLine($"Ma theo doi: {shipment.TrackingCode}");
    Console.WriteLine($"Nguoi gui: {shipment.SenderName}");
    Console.WriteLine($"Nguoi nhan: {shipment.RecipientName}");
    Console.WriteLine($"Trang thai: {shipment.Status}");
    Console.WriteLine(
        $"Vi tri: {shipment.CurrentLocation ?? "Chua cap nhat"}"
    );
}

static async Task DisplayApiError(HttpResponseMessage response)
{
    var error = await response.Content.ReadFromJsonAsync<ApiError>();

    Console.WriteLine($"\nLoi HTTP: {(int)response.StatusCode}");
    Console.WriteLine($"{error?.Code}: {error?.Message}");
}

record CreateShipmentRequest(
    string SenderName,
    string RecipientName
);

record UpdateShipmentStatusRequest(
    string Status,
    string? Location
);

record ShipmentDto(
    string TrackingCode,
    string SenderName,
    string RecipientName,
    string Status,
    string? CurrentLocation,
    DateTimeOffset CreatedAt
);
record UpdateShipmentResponse(
    string Message,
    ShipmentDto Shipment
);

record ApiError(
    string Code,
    string Message
);
