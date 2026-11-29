# ShipmentTrackingSystem

## 1. Giới thiệu

ShipmentTrackingSystem là hệ thống quản lý và theo dõi hành trình bưu gửi qua nhiều điểm xử lý.

Mỗi khi trạng thái bưu gửi thay đổi, hệ thống ghi nhận sự kiện và gửi thông báo đến khách hàng đang theo dõi.

## 2. Kiến trúc hệ thống

- Tracking.Api: API quản lý bưu gửi.
- Tracking.Domain: Mô hình nghiệp vụ.
- Tracking.Application: Xử lý nghiệp vụ.
- Tracking.Infrastructure: Cơ sở dữ liệu và tích hợp hạ tầng.
- Notification.Service: Tiếp nhận sự kiện và gửi thông báo.
- Operator.Client: Ứng dụng dành cho nhân viên.
- Customer.Client: Ứng dụng dành cho khách hàng.
- Shared.Contracts: Hợp đồng dữ liệu giữa các service.

## 3. Công nghệ

- C#
- .NET 10
- ASP.NET Core Minimal API
- PostgreSQL (dự kiến)
- RabbitMQ
- Docker và Docker Compose
- Git và GitHub

## 4. Chức năng chính

- Tạo bưu gửi và sinh mã theo dõi.
- Cập nhật trạng thái và vị trí.
- Lưu lịch sử hành trình.
- Phát sự kiện qua RabbitMQ.
- Gửi thông báo đến khách hàng.
- Tra cứu trạng thái và lịch sử bưu gửi.

## 5. Build solution

Chạy các lệnh sau trong PowerShell:

    dotnet restore ShipmentTrackingSystem.slnx
    dotnet build ShipmentTrackingSystem.slnx

## 6. Cấu trúc mã nguồn

- src/: Các project của hệ thống.
- tests/: Các project kiểm thử.
- docs/: Tài liệu dự án.

## 7. Tiến độ

Dự án được triển khai trong 9 tuần. Chi tiết tại docs/weekly-progress.md.

Distributed Shipment Tracking System - .NET 10
