# ShipmentTrackingSystem

**Hệ thống quản lý và theo dõi hành trình bưu gửi** được xây dựng bằng C# và .NET 10, áp dụng kiến trúc ứng dụng phân tán với REST API, gRPC, PostgreSQL và SignalR.

## 1. Giới thiệu

ShipmentTrackingSystem hỗ trợ quản lý bưu gửi trong quá trình vận chuyển. Người dùng có thể tạo bưu gửi, tra cứu bằng mã theo dõi, cập nhật trạng thái và xem lịch sử vận chuyển.

Hệ thống sử dụng nhiều thành phần độc lập để xử lý nghiệp vụ, lưu trữ dữ liệu và truyền thông tin giữa các dịch vụ.

## 2. Công nghệ sử dụng

- C# và .NET 10
- ASP.NET Core Web API
- Blazor Web App
- gRPC và Protocol Buffers
- SignalR
- Entity Framework Core
- PostgreSQL 17
- Docker và Docker Compose
- Git và GitHub

## 3. Kiến trúc hệ thống

Các thành phần chính:

| Thành phần | Vai trò |
|---|---|
| `Shipment.Web` | Giao diện website quản lý và tra cứu bưu gửi |
| `Tracking.Api` | REST API tiếp nhận yêu cầu và điều phối nghiệp vụ |
| `Shipment.GrpcService` | Dịch vụ gRPC xử lý cập nhật trạng thái bưu gửi |
| `Tracking.Application` | Xử lý nghiệp vụ ứng dụng |
| `Tracking.Domain` | Chứa các thực thể và quy tắc nghiệp vụ |
| `Tracking.Infrastructure` | Truy cập cơ sở dữ liệu và triển khai hạ tầng |
| `Notification.Service` | Thành phần dịch vụ thông báo |
| `Customer.Client` | Ứng dụng phía khách hàng |
| `Operator.Client` | Ứng dụng phía nhân viên vận hành |
| `Shared.Contracts` | Chia sẻ các hợp đồng dữ liệu |

### Luồng xử lý cập nhật trạng thái

1. Client gửi yêu cầu cập nhật trạng thái đến `Tracking.Api`.
2. REST API gọi `Shipment.GrpcService` thông qua gRPC.
3. gRPC service kiểm tra yêu cầu và xử lý cập nhật dữ liệu.
4. Thông tin bưu gửi và sự kiện vận chuyển được lưu trong PostgreSQL.
5. Tracking API sử dụng SignalR để gửi thông báo cập nhật đến các client đang theo dõi bưu gửi.

## 4. Các chức năng chính

- Tạo bưu gửi và sinh mã theo dõi.
- Tra cứu bưu gửi bằng mã theo dõi.
- Cập nhật trạng thái bưu gửi.
- Kiểm tra dữ liệu đầu vào và xử lý lỗi nghiệp vụ.
- Lưu thông tin bưu gửi và lịch sử sự kiện vận chuyển.
- Giao tiếp giữa các dịch vụ bằng gRPC.
- Cung cấp REST API cho client.
- Cập nhật trạng thái theo thời gian thực thông qua SignalR.
- Triển khai các dịch vụ bằng Docker Compose.

## 5. Cổng truy cập

| Thành phần | Địa chỉ |
|---|---|
| Shipment Web | http://localhost:5200 |
| Tracking API | http://localhost:5100 |
| PostgreSQL | localhost:5433 |
| Shipment gRPC Service | `shipment-grpc:5264` trong Docker network |

Lưu ý: gRPC service sử dụng HTTP/2. Địa chỉ `shipment-grpc:5264` là địa chỉ nội bộ giữa các container trong Docker Compose.

## 6. Cấu trúc solution

```text
ShipmentTrackingSystem/
├── src/
│   ├── Customer.Client/
│   ├── Notification.Service/
│   ├── Operator.Client/
│   ├── Shared.Contracts/
│   ├── Shipment.GrpcService/
│   │   └── Protos/
│   │       └── shipment.proto
│   ├── Shipment.Web/
│   ├── Tracking.Api/
│   ├── Tracking.Application/
│   ├── Tracking.Domain/
│   └── Tracking.Infrastructure/
├── tests/
│   ├── Notification.UnitTests/
│   ├── Tracking.IntegrationTests/
│   └── Tracking.UnitTests/
├── docker-compose.yml
├── ShipmentTrackingSystem.slnx
└── README.md
```

## 7. Cài đặt và chạy hệ thống bằng Docker Compose

### Yêu cầu

- Windows 10/11
- .NET 10 SDK
- Docker Desktop
- Git

### Cấu hình môi trường

Tạo file `.env` tại thư mục gốc dự án:

```env
POSTGRES_DB=shipment_tracking
POSTGRES_USER=shipment_user
POSTGRES_PASSWORD=THAY_BANG_MAT_KHAU_RIENG
```

Không chia sẻ hoặc commit file `.env` lên GitHub.

### Khởi chạy

Mở PowerShell tại thư mục dự án:

```powershell
docker compose up -d --build
```

Kiểm tra trạng thái container:

```powershell
docker compose ps
```

Theo dõi log:

```powershell
docker compose logs -f
```

Truy cập website:

http://localhost:5200

### Một số lệnh Docker hữu ích

```powershell
docker compose restart
docker compose stop
docker compose start
```

## 8. Build và kiểm thử

Khôi phục các package:

```powershell
dotnet restore .\ShipmentTrackingSystem.slnx
```

Build toàn bộ solution:

```powershell
dotnet build .\ShipmentTrackingSystem.slnx
```

Chạy kiểm thử:

```powershell
dotnet test .\ShipmentTrackingSystem.slnx
```

**Kết quả kiểm tra đã thực hiện trong quá trình phát triển:**

- Build solution thành công.
- 3/3 test projects chạy thành công.
- Không có test thất bại hoặc bị bỏ qua trong lần kiểm thử đã ghi nhận.
- Đã kiểm tra luồng REST API gọi gRPC và lưu dữ liệu PostgreSQL trong môi trường Docker.

## 9. Dữ liệu PostgreSQL

Dữ liệu PostgreSQL được lưu trong Docker named volume:

```text
shipment_postgres_data
```

**Lưu ý:** Không sử dụng `docker compose down -v` hoặc xóa volume nếu muốn giữ dữ liệu bưu gửi.

## 10. Repository

GitHub: https://github.com/dtc245200908-cell/ShipmentTrackingSystem

Nhánh phát triển chính: `main`

Dự án được phát triển theo từng giai đoạn, bổ sung dần các thành phần của hệ thống phân tán như REST API, cơ sở dữ liệu PostgreSQL, SignalR, Docker và gRPC.
