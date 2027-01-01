
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared.Contracts;
using Microsoft.AspNetCore.SignalR;
using Notification.Service.Hubs;

namespace Notification.Service;

public sealed class Worker(
    IConfiguration configuration,
    ILogger<Worker> logger,
    IHubContext<ShipmentNotificationHub> hubContext) : BackgroundService
{
    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var settings = configuration.GetSection("RabbitMQ");

        var hostName = settings["HostName"]
            ?? throw new InvalidOperationException(
                "RabbitMQ HostName is not configured.");

        var userName = settings["UserName"];
        var password = settings["Password"];

        if (string.IsNullOrWhiteSpace(userName) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "RabbitMQ credentials are not configured.");
        }

        var port = settings.GetValue<int>("Port", 5672);
        var queueName = settings["QueueName"]
            ?? "notification.shipment-status";

        var factory = new ConnectionFactory
        {
            HostName = hostName,
            Port = port,
            UserName = userName,
            Password = password,
            VirtualHost = settings["VirtualHost"] ?? "/",
            AutomaticRecoveryEnabled = true,
            TopologyRecoveryEnabled = true,
            NetworkRecoveryInterval = TimeSpan.FromSeconds(10)
        };

        await using var connection =
            await factory.CreateConnectionAsync(stoppingToken);

        await using var channel =
            await connection.CreateChannelAsync(
                cancellationToken: stoppingToken);

        await channel.BasicQosAsync(
            prefetchSize: 0,
            prefetchCount: 1,
            global: false,
            cancellationToken: stoppingToken);

        logger.LogInformation(
            "Connected to RabbitMQ. Listening on queue {QueueName}.",
            queueName);

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (_, eventArgs) =>
        {
            try
            {
                var shipmentEvent =
                    JsonSerializer.Deserialize<ShipmentStatusChangedEvent>(
                        eventArgs.Body.Span,
                        JsonOptions);

                if (shipmentEvent is null ||
                    string.IsNullOrWhiteSpace(shipmentEvent.TrackingCode))
                {
                    throw new InvalidDataException(
                        "Invalid shipment status event.");
                }

                logger.LogInformation(
                    """
                    ===== THONG BAO BUU GUI =====
                    Ma theo doi: {TrackingCode}
                    Trang thai: {Status}
                    Vi tri: {Location}
                    Thoi diem: {OccurredAt}
                    =============================
                    """,
                    shipmentEvent.TrackingCode,
                    shipmentEvent.Status,
                    shipmentEvent.Location ?? "Chua cap nhat",
                    shipmentEvent.OccurredAt);

                // Gửi thông báo đến Customer Client qua SignalR.
                await hubContext.Clients
                    .Group($"shipment:{shipmentEvent.TrackingCode}")
                    .SendAsync(
                        "ShipmentStatusChanged",
                        shipmentEvent,
                        stoppingToken);

                // Chỉ ACK sau khi xử lý và gửi thông báo thành công.
                await channel.BasicAckAsync(
                    eventArgs.DeliveryTag,
                    multiple: false,
                    cancellationToken: stoppingToken);
            }
            catch (Exception exception)
            {
                logger.LogError(
                    exception,
                    "Failed to process shipment notification.");

                await channel.BasicNackAsync(
                    eventArgs.DeliveryTag,
                    multiple: false,
                    requeue: false,
                    cancellationToken: stoppingToken);
            }
        };

        await channel.ExchangeDeclareAsync(
            "shipment.events",
            ExchangeType.Topic,
            durable: true,
            autoDelete: false,
            cancellationToken: stoppingToken);
        await channel.QueueDeclareAsync(
            queueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: stoppingToken);
        await channel.QueueBindAsync(
            queueName,
            "shipment.events",
            "shipment.status.changed",
            cancellationToken: stoppingToken);

        await channel.BasicConsumeAsync(
            queue: queueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken);

        await Task.Delay(
            Timeout.InfiniteTimeSpan,
            stoppingToken);
    }
}
