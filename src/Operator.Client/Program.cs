
using System.Net;
using System.Net.Http.Json;

// Lấy địa chỉ API từ tham số dòng lệnh.
var apiBaseUrl = args.Length > 0
    ? args[0]
    : "http://localhost:5100";

// Khởi tạo HttpClient.
using var http = new HttpClient
{
    BaseAddress = new Uri(apiBaseUrl)
};

Console.WriteLine("================================");
Console.WriteLine("    SHIPMENT OPERATOR CLIENT");
Console.WriteLine("================================");

// Nhập thông tin bưu gửi.
Console.Write("Nhap ten nguoi gui: ");
var senderName = Console.ReadLine() ?? "";

Console.Write("Nhap ten nguoi nhan: ");
var recipientName = Console.ReadLine() ?? "";

// Tạo request.
var request = new CreateShipmentRequest(
    senderName,
    recipientName
);

try
{
    // Bước 1: Gửi yêu cầu tạo bưu gửi.
    var response = await http.PostAsJsonAsync(
        "/shipments",
        request
    );

    // Bước 2: Kiểm tra mã trạng thái HTTP.
    if (response.StatusCode != HttpStatusCode.Created)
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

    // Bước 3: Đọc thông tin bưu gửi vừa tạo.
    var shipment = await response.Content
        .ReadFromJsonAsync<ShipmentDto>();

    if (shipment is null)
    {
        Console.WriteLine("Khong doc duoc du lieu phan hoi.");
        return;
    }

    Console.WriteLine("\nTao buu gui thanh cong!");
    Console.WriteLine($"Ma theo doi: {shipment.TrackingCode}");
    Console.WriteLine($"Trang thai: {shipment.Status}");

    // Bước 4: Đọc lại bưu gửi vừa tạo.
    var detailResponse = await http.GetAsync(
        $"/shipments/{Uri.EscapeDataString(shipment.TrackingCode)}"
    );

    if (!detailResponse.IsSuccessStatusCode)
    {
        Console.WriteLine("Khong the doc lai thong tin buu gui.");
        return;
    }

    var detail = await detailResponse.Content
        .ReadFromJsonAsync<ShipmentDto>();

    Console.WriteLine("\n--- CHI TIET BUU GUI ---");

    Console.WriteLine($"Ma theo doi: {detail?.TrackingCode}");
    Console.WriteLine($"Nguoi gui: {detail?.SenderName}");
    Console.WriteLine($"Nguoi nhan: {detail?.RecipientName}");
    Console.WriteLine($"Trang thai: {detail?.Status}");
}
catch (HttpRequestException ex)
{
    Console.WriteLine("Khong the ket noi den Tracking API.");
    Console.WriteLine(ex.Message);
}

// DTO yêu cầu.
record CreateShipmentRequest(
    string SenderName,
    string RecipientName
);

// DTO phản hồi.
record ShipmentDto(
    string TrackingCode,
    string SenderName,
    string RecipientName,
    string Status,
    string? CurrentLocation,
    DateTimeOffset CreatedAt
);

// DTO lỗi.
record ApiError(
    string Code,
    string Message
);
