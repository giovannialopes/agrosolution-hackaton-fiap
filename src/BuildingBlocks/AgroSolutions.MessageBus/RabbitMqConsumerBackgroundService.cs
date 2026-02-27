using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace AgroSolutions.MessageBus;

public class RabbitMqConsumerBackgroundService<T> : BackgroundService where T : IntegrationEvent
{
    private readonly IServiceProvider _serviceProvider;
    private readonly RabbitMqSettings _settings;
    private readonly string _queueName;
    private readonly string _routingKey;
    private readonly ILogger _logger;
    private IConnection? _connection;
    private IModel? _channel;

    public RabbitMqConsumerBackgroundService(
        IServiceProvider serviceProvider,
        IOptions<RabbitMqSettings> settings,
        string queueName,
        string routingKey,
        ILogger logger)
    {
        _serviceProvider = serviceProvider;
        _settings = settings.Value;
        _queueName = queueName;
        _routingKey = routingKey;
        _logger = logger;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        stoppingToken.Register(() => _logger.LogInformation("Consumer for {Queue} is stopping", _queueName));

        var factory = new ConnectionFactory
        {
            HostName = _settings.Host,
            Port = _settings.Port,
            UserName = _settings.Username,
            Password = _settings.Password,
            VirtualHost = _settings.VirtualHost,
            DispatchConsumersAsync = true
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();

        _channel.ExchangeDeclare(_settings.ExchangeName, ExchangeType.Topic, durable: true);
        _channel.QueueDeclare(_queueName, durable: true, exclusive: false, autoDelete: false);
        _channel.QueueBind(_queueName, _settings.ExchangeName, _routingKey);
        _channel.BasicQos(0, 10, false);

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.Received += async (_, ea) =>
        {
            try
            {
                var json = Encoding.UTF8.GetString(ea.Body.ToArray());
                var @event = JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                if (@event is null)
                {
                    _logger.LogWarning("Failed to deserialize event from queue {Queue}", _queueName);
                    _channel.BasicNack(ea.DeliveryTag, false, false);
                    return;
                }

                using var scope = _serviceProvider.CreateScope();
                var handler = scope.ServiceProvider.GetRequiredService<IEventConsumer<T>>();
                await handler.HandleAsync(@event, stoppingToken);

                _channel.BasicAck(ea.DeliveryTag, false);
                _logger.LogInformation("Processed event {EventType} from {Queue}", @event.EventType, _queueName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing message from {Queue}", _queueName);
                _channel.BasicNack(ea.DeliveryTag, false, true);
            }
        };

        _channel.BasicConsume(_queueName, false, consumer);
        _logger.LogInformation("Consumer started for queue {Queue} with routing key {RoutingKey}", _queueName, _routingKey);

        return Task.CompletedTask;
    }

    public override void Dispose()
    {
        _channel?.Close();
        _channel?.Dispose();
        _connection?.Close();
        _connection?.Dispose();
        base.Dispose();
    }
}
