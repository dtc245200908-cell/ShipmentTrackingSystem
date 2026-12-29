using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Shipment.Contracts;
using Tracking.Application.Interfaces;
using Tracking.Domain.Entities;

namespace Shipment.GrpcService.Services;

public class ShipmentStatusGrpcService
    : ShipmentStatusService.ShipmentStatusServiceBase
{
    private readonly IShipmentRepository _repository;

    private static readonly string[] AllowedStatuses =
    {
        "Created",
        "InTransit",
        "AtHub",
        "Delivered",
        "Failed"
    };

    public ShipmentStatusGrpcService(IShipmentRepository repository)
    {
        _repository = repository;
    }

    public override async Task<UpdateShipmentStatusResponse> UpdateShipmentStatus(
        UpdateShipmentStatusRequest request,
        ServerCallContext context)
    {
        // 1. Kiểm tra mã bưu gửi.
        if (string.IsNullOrWhiteSpace(request.TrackingCode))
        {
            throw new RpcException(
                new Status(StatusCode.InvalidArgument,
                    "Mã bưu gửi không được để trống.")
            );
        }

        // 2. Kiểm tra trạng thái.
        if (string.IsNullOrWhiteSpace(request.Status))
        {
            throw new RpcException(
                new Status(StatusCode.InvalidArgument,
                    "Trạng thái không được để trống.")
            );
        }

        var normalizedStatus = AllowedStatuses.FirstOrDefault(status =>
            status.Equals(
                request.Status.Trim(),
                StringComparison.OrdinalIgnoreCase
            )
        );

        if (normalizedStatus is null)
        {
            throw new RpcException(
                new Status(StatusCode.InvalidArgument,
                    "Trạng thái bưu gửi không hợp lệ.")
            );
        }

        // 3. Tìm bưu gửi.
        var shipment = await _repository.GetByTrackingCodeAsync(
            request.TrackingCode,
            context.CancellationToken
        );

        if (shipment is null)
        {
            throw new RpcException(
                new Status(StatusCode.NotFound,
                    "Không tìm thấy bưu gửi.")
            );
        }

        // 4. Cập nhật trạng thái.
        var updatedAt = DateTimeOffset.UtcNow;

        shipment.Status = normalizedStatus;

        if (!string.IsNullOrWhiteSpace(request.Location))
        {
            shipment.CurrentLocation = request.Location.Trim();
        }

        // 5. Tạo sự kiện lịch sử.
        var shipmentEvent = new ShipmentEvent
        {
            TrackingCode = shipment.TrackingCode,
            Status = normalizedStatus,
            Location = shipment.CurrentLocation,
            OccurredAt = updatedAt
        };

        // 6. Lưu trạng thái và lịch sử vào PostgreSQL.
        await _repository.UpdateStatusAsync(
            shipment,
            shipmentEvent,
            context.CancellationToken
        );

        // 7. Trả kết quả qua gRPC.
        return new UpdateShipmentStatusResponse
        {
            TrackingCode = shipment.TrackingCode,
            SenderName = shipment.SenderName,
            RecipientName = shipment.RecipientName,
            Status = shipment.Status,
            CurrentLocation = shipment.CurrentLocation ?? "",
            CreatedAt = Timestamp.FromDateTime(
                shipment.CreatedAt.UtcDateTime
            ),
            UpdatedAt = Timestamp.FromDateTime(
                updatedAt.UtcDateTime
            )
        };
    }
}