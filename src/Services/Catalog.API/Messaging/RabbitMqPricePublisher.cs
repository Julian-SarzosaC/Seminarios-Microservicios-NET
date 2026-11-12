using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

namespace Catalog.API.Messaging;

public sealed class RabbitMqPricePublisher(IConfiguration configuration, ILogger<RabbitMqPricePublisher> logger)
{
    public async Task PublishAsync(PriceChangedEvent priceChanged, CancellationToken cancellationToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = configuration["RabbitMq:HostName"] ?? "localhost",
            UserName = configuration["RabbitMq:UserName"] ?? "guest",
            Password = configuration["RabbitMq:Password"] ?? "guest"
        };

        await using var connection = await factory.CreateConnectionAsync(cancellationToken);
        await using var channel = await connection.CreateChannelAsync(cancellationToken: cancellationToken);

        const string exchange = "catalogitems";
        const string queue = "itemspricechanged";
        const string routingKey = "myRoutingKey";

        await channel.ExchangeDeclareAsync(exchange, ExchangeType.Direct, durable: true, cancellationToken: cancellationToken);
        await channel.QueueDeclareAsync(queue, durable: true, exclusive: false, autoDelete: false,
            arguments: null, cancellationToken: cancellationToken);
        await channel.QueueBindAsync(queue, exchange, routingKey, cancellationToken: cancellationToken);

        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(priceChanged));
        var properties = new BasicProperties { Persistent = true };
        await channel.BasicPublishAsync(exchange, routingKey, mandatory: false,
            basicProperties: properties, body: body, cancellationToken: cancellationToken);

        logger.LogInformation("Evento de cambio de precio publicado para producto {ProductId}", priceChanged.ProductId);
    }
}
