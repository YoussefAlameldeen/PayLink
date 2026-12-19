using System.Text;
using System.Text.Json;
using PayLink.Application.Events;
using RabbitMQ.Client;

namespace PayLink.Infrastructure.Messaging;

// Notifications evolved from a direct in-process call to this: PaymentService
// only publishes an event, it does not know who (if anyone) is listening.
// RabbitMqNotificationConsumer (Api) is the one real listener.
//
// If RabbitMQ is not reachable (no docker compose, plain `dotnet run`, CI
// without the broker), this degrades to a no-op instead of failing every
// payment - notifications are a side channel, not the payment itself.
public class RabbitMqEventPublisher : IEventPublisher, IDisposable
{
    public const string QueueName = "payment-finished";

    private readonly IConnection? _connection;
    private readonly IModel? _channel;

    public RabbitMqEventPublisher(string hostName)
    {
        try
        {
            var factory = new ConnectionFactory { HostName = hostName };
            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();
            _channel.QueueDeclare(QueueName, durable: true, exclusive: false, autoDelete: false);
        }
        catch (Exception)
        {
            _connection = null;
            _channel = null;
        }
    }

    public Task PublishPaymentFinishedAsync(PaymentFinishedEvent evt)
    {
        if (_channel == null)
        {
            return Task.CompletedTask;
        }

        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(evt));
        _channel.BasicPublish(exchange: "", routingKey: QueueName, body: body);
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
    }
}
