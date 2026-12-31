using System.Text.Json;
using System.Runtime.ExceptionServices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using Shared.Contracts;
using Tracking.Application.Interfaces;

namespace Tracking.Infrastructure.Messaging;

public sealed class RabbitMqShipmentEventPublisher : IShipmentEventPublisher, IAsyncDisposable
{
    private const string ExchangeName = "shipment.events";
    private const string RoutingKey = "shipment.status.changed";
    private const string QueueName = "notification.shipment-status";
    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    private readonly ConnectionFactory _connectionFactory;
    private readonly ILogger<RabbitMqShipmentEventPublisher> _logger;
    private readonly SemaphoreSlim _publishLock = new(1, 1);
    private IConnection? _connection;
    private IChannel? _channel;

    public RabbitMqShipmentEventPublisher(
        IConfiguration configuration,
        ILogger<RabbitMqShipmentEventPublisher> logger)
    {
        var rabbitMqConfiguration = configuration.GetSection("RabbitMQ");
        var hostName = rabbitMqConfiguration["HostName"];
        var userName = rabbitMqConfiguration["UserName"];
        var password = rabbitMqConfiguration["Password"];
        var port = 5672;

        if (string.IsNullOrWhiteSpace(hostName))
        {
            throw new InvalidOperationException(
                "RabbitMQ host must be configured.");
        }

        var configuredPort = rabbitMqConfiguration["Port"];
        if (configuredPort is not null &&
            (!int.TryParse(configuredPort, out port) || port is < 1 or > 65535))
        {
            throw new InvalidOperationException(
                "RabbitMQ port must be a valid TCP port.");
        }

        _connectionFactory = new ConnectionFactory
        {
            HostName = hostName,
            Port = port,
            VirtualHost = rabbitMqConfiguration["VirtualHost"] ?? "/",
            AutomaticRecoveryEnabled = true,
            TopologyRecoveryEnabled = true,
            NetworkRecoveryInterval = TimeSpan.FromSeconds(10)
        };

        if (!string.IsNullOrWhiteSpace(userName))
        {
            _connectionFactory.UserName = userName;
        }

        if (!string.IsNullOrWhiteSpace(password))
        {
            _connectionFactory.Password = password;
        }

        _logger = logger;
    }

    public async Task PublishAsync(
        ShipmentStatusChangedEvent shipmentEvent,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(shipmentEvent);
        var body = JsonSerializer.SerializeToUtf8Bytes(shipmentEvent, JsonOptions);

        await _publishLock.WaitAsync(cancellationToken);
        try
        {
            var channel = await EnsureChannelAsync(cancellationToken);
            var properties = new BasicProperties
            {
                Persistent = true,
                ContentType = "application/json",
                MessageId = shipmentEvent.EventId.ToString("D"),
                Type = nameof(ShipmentStatusChangedEvent)
            };

            await channel.BasicPublishAsync(
                ExchangeName,
                RoutingKey,
                mandatory: true,
                basicProperties: properties,
                body: body,
                cancellationToken: cancellationToken);

            _logger.LogDebug(
                "Published shipment status event {EventId} for {TrackingCode}.",
                shipmentEvent.EventId,
                shipmentEvent.TrackingCode);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Failed to publish shipment status event {EventId}.",
                shipmentEvent.EventId);
            throw;
        }
        finally
        {
            _publishLock.Release();
        }
    }

    private async Task<IChannel> EnsureChannelAsync(
        CancellationToken cancellationToken)
    {
        if (_connection?.IsOpen == true && _channel?.IsOpen == true)
        {
            return _channel;
        }

        await DisposeConnectionAsync();

        var connection = await _connectionFactory.CreateConnectionAsync(
            cancellationToken: cancellationToken);
        try
        {
            var channelOptions = new CreateChannelOptions(
                publisherConfirmationsEnabled: true,
                publisherConfirmationTrackingEnabled: true);
            var channel = await connection.CreateChannelAsync(
                channelOptions,
                cancellationToken: cancellationToken);
            try
            {
                await channel.ExchangeDeclareAsync(
                    ExchangeName,
                    ExchangeType.Topic,
                    durable: true,
                    autoDelete: false,
                    cancellationToken: cancellationToken);
                await channel.QueueDeclareAsync(
                    QueueName,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    cancellationToken: cancellationToken);
                await channel.QueueBindAsync(
                    QueueName,
                    ExchangeName,
                    RoutingKey,
                    cancellationToken: cancellationToken);
            }
            catch
            {
                await channel.DisposeAsync();
                throw;
            }

            _connection = connection;
            _channel = channel;
            return channel;
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }

    private async ValueTask DisposeConnectionAsync()
    {
        var channel = _channel;
        var connection = _connection;
        _channel = null;
        _connection = null;

        Exception? channelException = null;
        try
        {
            if (channel is not null)
            {
                await channel.DisposeAsync();
            }
        }
        catch (Exception exception)
        {
            channelException = exception;
        }

        try
        {
            if (connection is not null)
            {
                await connection.DisposeAsync();
            }
        }
        catch (Exception connectionException)
        {
            if (channelException is not null)
            {
                _logger.LogError(
                    connectionException,
                    "RabbitMQ connection disposal also failed after channel disposal failed: {ChannelException}",
                    channelException);
                ExceptionDispatchInfo.Capture(channelException).Throw();
            }

            throw;
        }

        if (channelException is not null)
        {
            ExceptionDispatchInfo.Capture(channelException).Throw();
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _publishLock.WaitAsync();
        try
        {
            await DisposeConnectionAsync();
        }
        finally
        {
            _publishLock.Release();
            _publishLock.Dispose();
        }
    }
}
