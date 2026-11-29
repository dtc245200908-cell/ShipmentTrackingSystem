# Kiến trúc hệ thống

## 1. Tổng quan

Hệ thống được tổ chức thành nhiều thành phần chạy độc lập và giao tiếp qua mạng.

## 2. Các thành phần

### Tracking API
Tiếp nhận yêu cầu HTTP, xử lý nghiệp vụ bưu gửi và làm việc với database.

### Tracking.Domain
Chứa các entity và quy tắc nghiệp vụ cốt lõi.

### Tracking.Application
Chứa các dịch vụ và giao diện xử lý nghiệp vụ.

### Tracking.Infrastructure
Triển khai lưu trữ dữ liệu và tích hợp RabbitMQ.

### Notification.Service
Nhận thông điệp từ RabbitMQ và gửi thông báo đến khách hàng.

### Operator.Client
Cho phép nhân viên tạo bưu gửi và cập nhật hành trình.

### Customer.Client
Cho phép khách hàng tra cứu và theo dõi bưu gửi.

### Shared.Contracts
Chứa hợp đồng dữ liệu trao đổi giữa các service.

## 3. Mô hình trao đổi thông điệp

### Request-Response
Operator Client và Customer Client gọi Tracking API qua HTTP.

### Message Queue
Tracking API phát sự kiện thông qua RabbitMQ.

### Notification
Notification Service nhận sự kiện và gửi thông báo đến Customer Client.

## 4. Công nghệ

- C# và .NET 10.
- ASP.NET Core Minimal API.
- PostgreSQL dự kiến.
- RabbitMQ.
- Docker Compose.

## 5. Nguyên tắc kiến trúc

- Các service chạy độc lập.
- Hợp đồng dữ liệu giữa service phải rõ ràng.
- Cấu hình môi trường không đặt trực tiếp trong mã nguồn.
- Các thành phần có logging.
- Có phương án xử lý khi thành phần tạm thời không hoạt động.

## 6. Trạng thái thiết kế

Tài liệu kiến trúc ban đầu. Sẽ được cập nhật trong quá trình triển khai.
