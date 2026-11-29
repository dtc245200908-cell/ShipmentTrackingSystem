# API Documentation

## 1. Tổng quan

Tracking API sử dụng ASP.NET Core Minimal API trên .NET 10.

API cung cấp chức năng tạo bưu gửi, cập nhật hành trình và tra cứu thông tin.

## 2. Danh sách API

| Method | Endpoint | Chức năng |
|---|---|---|
| POST | /shipments | Tạo bưu gửi |
| GET | /shipments/{trackingCode} | Tra cứu trạng thái |
| POST | /shipments/{trackingCode}/events | Cập nhật sự kiện |
| GET | /shipments/{trackingCode}/history | Tra cứu lịch sử |

## 3. Tạo bưu gửi

POST /shipments

Request dự kiến:

{
  "senderName": "Nguyen Van A",
  "recipientName": "Tran Thi B"
}

Response dự kiến: 201 Created

{
  "trackingCode": "SP123456789",
  "status": "Created",
  "createdAt": "2026-11-29T10:00:00Z"
}

## 4. Tra cứu bưu gửi

GET /shipments/{trackingCode}

Trả về thông tin bưu gửi và trạng thái hiện tại.

## 5. Cập nhật sự kiện

POST /shipments/{trackingCode}/events

Request dự kiến:

{
  "status": "InTransit",
  "location": "Buu cuc Ha Noi",
  "occurredAt": "2026-11-29T11:00:00Z"
}

API ghi nhận sự kiện mới và cập nhật trạng thái hiện tại.

## 6. Tra cứu lịch sử

GET /shipments/{trackingCode}/history

Trả về danh sách các sự kiện theo thời gian.

## 7. Các mã trạng thái HTTP dự kiến

| Status Code | Ý nghĩa |
|---|---|
| 200 | Yêu cầu thành công |
| 201 | Đã tạo bưu gửi |
| 400 | Dữ liệu không hợp lệ |
| 404 | Không tìm thấy bưu gửi |
| 409 | Xung đột dữ liệu hoặc trạng thái |

## 8. Ghi chú

Các request và response trong tài liệu là hợp đồng dự kiến ban đầu. Sẽ được kiểm tra và hoàn thiện khi triển khai API trong tuần 3 và tuần 4.
