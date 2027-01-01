@'
# ShipmentTrackingSystem

**Hệ thống quản lý và theo dõi hành trình bưu gửi** được xây dựng bằng C# và .NET 10, áp dụng kiến trúc ứng dụng phân tán với REST API, gRPC, RabbitMQ, SignalR và PostgreSQL.

## 1. Giới thiệu

ShipmentTrackingSystem hỗ trợ quản lý bưu gửi trong quá trình vận chuyển. Hệ thống cho phép tạo bưu gửi, tra cứu bằng mã theo dõi, cập nhật trạng thái và xem lịch sử vận chuyển.

Hệ thống được tổ chức thành nhiều thành phần độc lập, sử dụng REST API và gRPC cho xử lý nghiệp vụ, PostgreSQL để lưu trữ dữ liệu, RabbitMQ để truyền tải sự kiện và SignalR để gửi thông báo theo thời gian thực.

## 2. Công nghệ sử dụng

- C# và .NET 10
- ASP.NET Core Web API
- Blazor Web App
- gRPC và Protocol Buffers
- RabbitMQ 4
- SignalR
- Entity Framework Core
- PostgreSQL 17
- Docker và Docker Compose
- Git và GitHub

## 3. Kiến trúc hệ thống

### Các thành phần chính

| Thành phần | Vai trò |
|---|---|
| `Shipment.Web` | Giao diện website quản lý và tra cứu bưu gửi |
| `Tracking.Api` | REST API tiếp nhận yêu cầu và điều phối nghiệp vụ |
| `Shipment.GrpcService` | Dịch vụ gRPC xử lý cập nhật trạng thái bưu gửi |
| `Tracking.Application` | Xử lý nghiệp vụ ứng dụng |
| `Tracking.Domain` | Chứa các thực thể và quy tắc nghiệp vụ |
| `Tracking.Infrastructure` | Truy cập cơ sở dữ liệu và triển khai hạ tầng |
| `Notification.Service` | Tiêu thụ sự kiện RabbitMQ và gửi thông báo qua SignalR |
| `Operator.Client` | Ứng dụng console dành cho nhân viên vận hành |
| `Customer.Client` | Ứng dụng console dành cho khách hàng theo dõi bưu gửi |
| `Shared.Contracts` | Chia sẻ các hợp đồng dữ liệu giữa các thành phần |

### Luồng xử lý cập nhật trạng thái

1. Nhân viên vận hành gửi yêu cầu cập nhật trạng thái bưu gửi đến `Tracking.Api`.
2. `Tracking.Api` gọi `Shipment.GrpcService` thông qua gRPC.
3. gRPC service kiểm tra trạng thái và xử lý nghiệp vụ cập nhật.
4. Dữ liệu bưu gửi và lịch sử sự kiện được lưu trong PostgreSQL.
5. Tracking API phát hành sự kiện cập nhật trạng thái lên RabbitMQ.
6. `Notification.Service` tiêu thụ sự kiện từ RabbitMQ.
7. Notification Service gửi thông báo đến các khách hàng đang theo dõi mã bưu gửi thông qua SignalR.
8. `Customer.Client` nhận và hiển thị thông báo cập nhật theo thời gian thực.

### Kiến trúc Pub/Sub

- Exchange: `shipment.events`
- Exchange type: `topic`
- Queue: `notification.shipment-status`
- Routing key: `shipment.status.changed`
- Notification Service đăng ký nhận sự kiện từ queue.
- Queue và exchange được khai báo dạng durable để hỗ trợ lưu giữ thông điệp khi subscriber tạm thời không hoạt động.

RabbitMQ đảm nhiệm truyền tải sự kiện giữa các thành phần. SignalR đảm nhiệm gửi thông báo từ server đến client. Hai công nghệ có vai trò khác nhau và bổ trợ cho nhau.

## 4. Các chức năng chính

### Quản lý bưu gửi

- Tạo bưu gửi và sinh mã theo dõi.
- Tra cứu thông tin bưu gửi bằng mã theo dõi.
- Cập nhật trạng thái bưu gửi.
- Lưu và xem lịch sử sự kiện vận chuyển.
- Kiểm tra dữ liệu đầu vào và xử lý lỗi nghiệp vụ.

### Giao tiếp giữa các dịch vụ

- REST API cung cấp các endpoint nghiệp vụ.
- gRPC xử lý yêu cầu cập nhật trạng thái.
- RabbitMQ truyền tải sự kiện cập nhật trạng thái theo mô hình Pub/Sub.
- Notification Service tiêu thụ sự kiện từ RabbitMQ.
- SignalR gửi thông báo cập nhật theo thời gian thực.

### Ứng dụng phía người dùng

- Operator Client: tạo bưu gửi, xem thông tin và cập nhật trạng thái.
- Customer Client: tra cứu bưu gửi, xem lịch sử vận chuyển và nhận thông báo realtime.
- Customer Client hỗ trợ tự động kết nối lại SignalR và đăng ký lại mã bưu gửi sau khi kết nối được khôi phục.

### Các trạng thái bưu gửi

- `Created`
- `InTransit`
- `AtHub`
- `Delivered`
- `Failed`

## 5. REST API

Các endpoint chính:

| Phương thức | Endpoint | Chức năng |
|---|---|---|
| POST | `/shipments` | Tạo bưu gửi |
| GET | `/shipments/{trackingCode}` | Tra cứu bưu gửi |
| POST | `/shipments/{trackingCode}/events` | Cập nhật trạng thái bưu gửi |
| GET | `/shipments/{trackingCode}/history` | Xem lịch sử vận chuyển |

Địa chỉ API khi chạy bằng Docker Compose:

`http://localhost:5100`

## 6. Cổng truy cập và dịch vụ

| Thành phần | Địa chỉ |
|---|---|
| Shipment Web | `http://localhost:5200` |
| Tracking API | `http://localhost:5100` |
| PostgreSQL | `localhost:5433` |
| RabbitMQ AMQP | `localhost:5673` |
| RabbitMQ Management UI | `http://localhost:15673` |
| Notification Service | `http://localhost:5300` |
| SignalR Hub | `/hubs/shipments` |
| Shipment gRPC Service | `shipment-grpc:5264` trong Docker network |

Lưu ý:

- gRPC service sử dụng HTTP/2 và được các container gọi qua Docker network.
- Notification Service cung cấp SignalR Hub tại `/hubs/shipments`.
- Hai ứng dụng console Operator Client và Customer Client được chạy riêng, không phải dịch vụ web được publish trong Docker Compose.

## 7. Cấu trúc solution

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
