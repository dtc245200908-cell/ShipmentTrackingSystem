# Yêu cầu hệ thống

## 1. Mục tiêu

Xây dựng hệ thống quản lý và theo dõi hành trình bưu gửi qua nhiều điểm xử lý.

## 2. Chức năng bắt buộc

1. Tạo bưu gửi mới và sinh mã theo dõi.
2. Cập nhật vị trí hoặc trạng thái tại từng điểm xử lý.
3. Lưu lịch sử hành trình.
4. Phát sự kiện khi trạng thái thay đổi.
5. Notification Service nhận sự kiện và gửi thông báo đến client.
6. Tra cứu trạng thái hiện tại theo mã bưu gửi.
7. Tra cứu toàn bộ lịch sử hành trình.
8. Hỗ trợ các trạng thái:
   - Created
   - InTransit
   - AtHub
   - Delivered
   - Failed

## 3. API tối thiểu

- POST /shipments
- GET /shipments/{trackingCode}
- POST /shipments/{trackingCode}/events
- GET /shipments/{trackingCode}/history

## 4. Dữ liệu tối thiểu

- Mã bưu gửi.
- Người gửi.
- Người nhận.
- Vị trí.
- Thời điểm.
- Trạng thái.

## 5. Kiến trúc

Operator Client -> Tracking API -> Database

Tracking API -> RabbitMQ -> Notification Service -> Customer Client
