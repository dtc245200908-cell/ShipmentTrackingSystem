
using System.Net.Http.Json;

// Địa chỉ Tracking API.
var apiBaseUrl = args.Length > 0
    ? args[0]
    : "http://localhost:5100";

// Nhận mã theo dõi từ tham số hoặc nhập trực tiếp.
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
    // Gửi yêu cầu GET đến Tracking API.
    var response = await http.GetAsync(
        $"/shipments/{Uri.EscapeDataString(trackingCode)}"
    );

    // Xử lý phản hồi lỗi.
    if (!response.IsSuccessStatusCode)
    {
        var error = await response.Content
            .ReadFromJsonAsync<ApiError>();

        Console.WriteLine(
            $"\nLoi HTTP: {(int)response.StatusCode}"
        );

        Console.WriteLine(
            $"{error?.Code}: {error?.Message}"
        );

        return;
    }

    // Đọc dữ liệu bưu gửi.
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
        $"Vi tri hien tai: {shipment.CurrentLocation ?? "Chua cap nhat"}"
    );
    Console.WriteLine($"Thoi diem tao: {shipment.CreatedAt}");

    Console.WriteLine("================================");
}
catch (HttpRequestException ex)
{
    Console.WriteLine("Khong the ket noi den Tracking API.");
    Console.WriteLine(ex.Message);
}

// DTO phản hồi bưu gửi.
record ShipmentDto(
    string TrackingCode,
    string SenderName,
    string RecipientName,
    string Status,
    string? CurrentLocation,
    DateTimeOffset CreatedAt
);

// DTO phản hồi lỗi.
record ApiError(
    string Code,
    string Message
);

