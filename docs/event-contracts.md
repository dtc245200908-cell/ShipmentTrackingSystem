# Event Contracts

## 1. Tổng quan

Hệ thống sử dụng RabbitMQ để truyền sự kiện từ Tracking API đến Notification Service.

Mục tiêu là tách biệt quá trình cập nhật bưu gửi và quá trình gửi thông báo.

## 2. Tên sự kiện

ShipmentStatusChangedEvent

Sự kiện được phát khi trạng thái bưu gửi thay đổi.

## 3. Cấu trúc dữ liệu dự kiến

| Trường | Kiểu dữ liệu | Ý nghĩa |
|---|---|---|
| EventId | Guid | Mã sự kiện |
| TrackingCode | string | Mã theo dõi |
| Status | string | Trạng thái mới |
| Location | string? | Vị trí xử lý; có thể null nếu chưa xác định |
| OccurredAt | DateTimeOffset | Thời điểm xảy ra sự kiện |

## 4. Ví dụ thông điệp JSON

{
  "eventId": "c2f5f9a1-8e6d-4e11-9a21-123456789abc",
  "trackingCode": "SP123456789",
  "status": "InTransit",
  "location": "Buu cuc Ha Noi",
  "occurredAt": "2026-11-29T11:00:00Z"
}

## 5. Luồng xử lý

1. Tracking API nhận yêu cầu cập nhật trạng thái.
2. Tracking API lưu thông tin vào database.
3. Tracking API phát ShipmentStatusChangedEvent qua RabbitMQ.
4. Notification Service nhận sự kiện.
5. Notification Service gửi thông báo đến Customer Client.

## 6. Cấu hình RabbitMQ dự kiến

- Exchange: shipment.events
- Routing Key: shipment.status.changed
- Queue: notification.shipment-status

Tên Exchange, Routing Key và Queue là đề xuất ban đầu.

## 7. Nguyên tắc

- Hai service phải thống nhất cấu trúc thông điệp.
- Không truyền trực tiếp đối tượng nghiệp vụ của Tracking.Domain qua RabbitMQ.
- Sử dụng Shared.Contracts để quản lý hợp đồng dữ liệu.
- Notification Service xử lý sự kiện độc lập với Tracking API.

## 8. Ghi chú

Đây là hợp đồng thiết kế ban đầu. Việc triển khai publisher, consumer và cấu hình RabbitMQ sẽ thực hiện trong tuần 5 và tuần 6.
