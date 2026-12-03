
# ShipmentTrackingSystem

## 1. Giới thiệu

ShipmentTrackingSystem là hệ thống quản lý và theo dõi hành trình bưu gửi, được xây dựng bằng C# và .NET 10.

Hệ thống cho phép tạo bưu gửi, tra cứu bằng mã theo dõi, cập nhật trạng thái và lưu lịch sử vận chuyển. Website kết nối với Tracking API để lấy thông tin bưu gửi và sử dụng SignalR hỗ trợ cập nhật theo thời gian thực.

## 2. Công nghệ sử dụng

- C# và .NET 10
- Blazor Web App
- ASP.NET Core Web API
- SignalR
- PostgreSQL 17
- Entity Framework Core
- Docker và Docker Compose
- Git và GitHub

## 3. Các thành phần hệ thống

- `Shipment.Web`: Website quản lý và tra cứu bưu gửi.
- `Tracking.Api`: API xử lý nghiệp vụ và cung cấp dữ liệu bưu gửi.
- PostgreSQL: Lưu thông tin bưu gửi và lịch sử vận chuyển.
- SignalR: Hỗ trợ truyền thông tin cập nhật theo thời gian thực.

## 4. Các chức năng chính

- Tạo bưu gửi và sinh mã theo dõi.
- Tra cứu bưu gửi bằng mã theo dõi.
- Quản lý trạng thái bưu gửi.
- Lưu lịch sử hành trình.
- Kết nối Website với Tracking API.
- Hỗ trợ thông báo cập nhật theo thời gian thực.

## 5. Cổng truy cập

| Thành phần | Địa chỉ |
|---|---|
| Website | http://localhost:5200 |
| Tracking API | http://localhost:5100 |
| PostgreSQL | localhost:5433 |

## 6. Chạy hệ thống bằng Docker Compose

### Yêu cầu

- Windows 10/11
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

Truy cập website:

http://localhost:5200

### Một số lệnh Docker hữu ích

```powershell
docker compose logs -f
docker compose restart
docker compose stop
docker compose start
```

## 7. Dữ liệu PostgreSQL

Dữ liệu PostgreSQL được lưu trong Docker named volume `shipment_postgres_data`.

**Lưu ý:** Không sử dụng `docker compose down -v` hoặc xóa volume nếu muốn giữ dữ liệu bưu gửi.

## 8. Build solution

Nếu máy đã cài .NET SDK 10, có thể chạy:

```powershell
dotnet restore
dotnet build
```

## 9. Repository

GitHub: https://github.com/dtc245200908-cell/ShipmentTrackingSystem

Dự án được phát triển theo tiến độ môn học và cập nhật mã nguồn qua GitHub.
