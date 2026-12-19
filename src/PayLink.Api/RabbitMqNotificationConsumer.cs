using System.Text;
using System.Text.Json;
using PayLink.Application.Events;
using PayLink.Application.Interfaces;
using PayLink.Application.Notifications;
using PayLink.Infrastructure.Messaging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace PayLink.Api;

// The other end of RabbitMqEventPublisher: picks up every PaymentFinishedEvent
// and runs the same notification logic the old direct call used to run.
public class RabbitMqNotificationConsumer : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly string _hostName;

    public RabbitMqNotificationConsumer(IServiceProvider services, string hostName)
    {
        _services = services;
        _hostName = hostName;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        IConnection connection;
        IModel channel;
        try
        {
            var factory = new ConnectionFactory { HostName = _hostName };
            connection = factory.CreateConnection();
            channel = connection.CreateModel();
            channel.QueueDeclare(RabbitMqEventPublisher.QueueName, durable: true, exclusive: false, autoDelete: false);
        }
        catch (Exception)
        {
            // No broker available (plain `dotnet run`, CI without docker compose) -
            // notifications just do not go out; everything else still works.
            return Task.CompletedTask;
        }

        var consumer = new EventingBasicConsumer(channel);
        consumer.Received += async (_, args) =>
        {
            var evt = JsonSerializer.Deserialize<PaymentFinishedEvent>(Encoding.UTF8.GetString(args.Body.ToArray()));
            if (evt != null)
            {
                using var scope = _services.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<IPayLinkDbContext>();
                var notifier = scope.ServiceProvider.GetRequiredService<IPaymentNotifier>();
                await PaymentFinishedEventHandler.HandleAsync(context, notifier, evt);
            }
            channel.BasicAck(args.DeliveryTag, multiple: false);
        };
        channel.BasicConsume(RabbitMqEventPublisher.QueueName, autoAck: false, consumer);

        stoppingToken.Register(() =>
        {
            channel.Dispose();
            connection.Dispose();
        });
        return Task.CompletedTask;
    }
}
