# Tiến độ dự án ShipmentTrackingSystem

## Tuần 1 – Phân tích và khởi tạo dự án
- [x] Kiểm tra .NET 10 SDK.
- [x] Kiểm tra Git.
- [x] Kiểm tra Docker và Docker Compose.
- [x] Tạo solution ShipmentTrackingSystem.
- [x] Tạo 8 project trong src.
- [x] Tạo 3 project kiểm thử.
- [x] Thiết lập quan hệ tham chiếu.
- [x] Build solution thành công.
- [x] Hoàn thiện cấu hình và tài liệu.
- [x] Khởi tạo Git và repository GitHub riêng.
- [x] Đẩy mã nguồn lên GitHub.

## Tuần 2 – RESTful API và Client
- [x] Xây dựng Tracking API bằng ASP.NET Core Minimal API.
- [x] Tạo DTO cho request, response và lỗi.
- [x] API POST /shipments.
- [x] API GET /shipments/{trackingCode}.
- [x] Kiểm tra dữ liệu đầu vào và phản hồi 400.
- [x] Xử lý trường hợp không tìm thấy bưu gửi và phản hồi 404.
- [x] Kiểm thử tạo bưu gửi và tra cứu.
- [x] Xây dựng Operator Client sử dụng HttpClient.
- [x] Xây dựng Customer Client sử dụng HttpClient.
- [x] Kiểm tra luồng Client và API.
- [x] Build toàn bộ solution thành công.
- [x] Chạy kiểm thử tự động: 3 thành công, 0 thất bại.
- [x] Commit và push mã nguồn lên GitHub.

Ghi chú:
- Dữ liệu bưu gửi hiện được lưu tạm trong bộ nhớ.
- Chưa có lưu trữ dữ liệu bền vững.
- Các test xUnit hiện tại là test mẫu, chưa phải bộ kiểm thử nghiệp vụ.

## Tuần 3 – Database và Persistence
- [ ] Thiết kế entity Shipment và ShipmentEvent.
- [ ] Thiết kế PostgreSQL database.
- [ ] Cấu hình EF Core.
- [ ] Xây dựng DbContext.
- [ ] Tạo migration.
- [ ] Xây dựng repository và persistence.
- [ ] Kiểm tra lưu và truy xuất dữ liệu.

## Tuần 4 – Trạng thái và lịch sử hành trình
- [ ] Xây dựng API cập nhật sự kiện.
- [ ] Xây dựng API tra cứu lịch sử.
- [ ] Hoàn thiện quy tắc chuyển đổi trạng thái.
- [ ] Lưu lịch sử hành trình.
- [ ] Kiểm thử bằng Postman.

## Tuần 5 – RabbitMQ
- [ ] Thiết kế event contract.
- [ ] Cấu hình RabbitMQ.
- [ ] Xây dựng publisher.
- [ ] Kiểm tra phát sự kiện.

## Tuần 6 – Notification Service
- [ ] Xây dựng consumer.
- [ ] Nhận sự kiện RabbitMQ.
- [ ] Gửi thông báo đến Customer Client.
- [ ] Kiểm thử xử lý lỗi cơ bản.

## Tuần 7 – Hoàn thiện Client
- [ ] Hoàn thiện Operator Client.
- [ ] Hoàn thiện Customer Client.
- [ ] Tích hợp thông báo.
- [ ] Kiểm thử luồng người dùng.

## Tuần 8 – Docker và tích hợp
- [ ] Dockerfile cho từng ứng dụng .NET.
- [ ] Hoàn thiện docker-compose.yml.
- [ ] Cấu hình Docker network.
- [ ] Tách cấu hình môi trường.
- [ ] Kiểm thử toàn hệ thống.
- [ ] Kiểm tra khả năng phục hồi.

## Tuần 9 – Kiểm thử và bàn giao
- [ ] Kiểm thử tổng thể.
- [ ] Hoàn thiện báo cáo.
- [ ] Hoàn thiện README.
- [ ] Hoàn thiện hướng dẫn triển khai.
- [ ] Chuẩn bị demo.
- [ ] Kiểm tra GitHub và mã nguồn bàn giao.
