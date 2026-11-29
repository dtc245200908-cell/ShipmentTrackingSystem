# Database Design

## 1. Tổng quan

Database dự kiến sử dụng PostgreSQL.

Database lưu thông tin bưu gửi và toàn bộ lịch sử hành trình.

Lưu ý: Đây là thiết kế ban đầu, sẽ được hoàn thiện trong tuần 2.

## 2. Bảng Shipments

Lưu thông tin hiện tại của bưu gửi.

| Trường | Kiểu dữ liệu dự kiến | Ý nghĩa |
|---|---|---|
| Id | bigint | Khóa chính |
| TrackingCode | varchar(32) | Mã theo dõi duy nhất |
| SenderName | text | Người gửi |
| RecipientName | text | Người nhận |
| CurrentStatus | varchar(20) | Trạng thái hiện tại |
| CurrentLocation | text | Vị trí hiện tại |
| CreatedAt | timestamptz | Thời điểm tạo |
| UpdatedAt | timestamptz | Thời điểm cập nhật |

## 3. Bảng ShipmentEvents

Lưu lịch sử thay đổi trạng thái và vị trí.

| Trường | Kiểu dữ liệu dự kiến | Ý nghĩa |
|---|---|---|
| Id | bigint | Khóa chính |
| ShipmentId | bigint | Khóa ngoại đến Shipments |
| Status | varchar(20) | Trạng thái sự kiện |
| Location | text | Vị trí xử lý |
| OccurredAt | timestamptz | Thời điểm sự kiện |
| Description | text | Nội dung bổ sung, nếu có |

## 4. Quan hệ dữ liệu

Một Shipment có thể có nhiều ShipmentEvents.

Quan hệ:

Shipments (1) -> (N) ShipmentEvents

## 5. Nguyên tắc

- TrackingCode phải duy nhất.
- Mỗi lần trạng thái thay đổi phải có lịch sử tương ứng.
- Bưu gửi mới có trạng thái Created.
- Thời gian lưu trữ thống nhất theo UTC.
- Không xóa lịch sử hành trình khi trạng thái mới được cập nhật.

## 6. Ghi chú

PostgreSQL và các kiểu dữ liệu trên là lựa chọn thiết kế ban đầu. Cấu trúc cuối cùng sẽ được xác nhận khi triển khai tuần 2.
