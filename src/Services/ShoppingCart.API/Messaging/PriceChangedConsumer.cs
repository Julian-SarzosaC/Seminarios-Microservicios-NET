using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using ShoppingCart.API.Data;

namespace ShoppingCart.API.Messaging;

public sealed record PriceChangedEvent(int ProductId, string ProductName, decimal OldPrice, decimal NewPrice);

public sealed class PriceChangedConsumer(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<PriceChangedConsumer> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ConsumeAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogWarning(exception, "RabbitMQ no está disponible. Se intentará reconectar.");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }

    private async Task ConsumeAsync(CancellationToken cancellationToken)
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
        await channel.BasicQosAsync(0, 1, false, cancellationToken);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (_, arguments) =>
        {
            try
            {
                var message = JsonSerializer.Deserialize<PriceChangedEvent>(arguments.Body.Span);
                if (message is null) throw new JsonException("El evento está vacío.");

                using var scope = scopeFactory.CreateScope();
                var database = scope.ServiceProvider.GetRequiredService<CartContext>();
                var items = await database.CartItems
                    .Where(x => x.ProductId == message.ProductId)
                    .ToListAsync(cancellationToken);

                foreach (var item in items)
                {
                    item.UnitPrice = message.NewPrice;
                    item.ProductName = message.ProductName;
                }

                await database.SaveChangesAsync(cancellationToken);
                await channel.BasicAckAsync(arguments.DeliveryTag, false, cancellationToken);
                logger.LogInformation("Actualizado el precio del producto {ProductId} en {Count} carritos",
                    message.ProductId, items.Count);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "No se pudo procesar el evento de precio");
                await channel.BasicNackAsync(arguments.DeliveryTag, false, requeue: true, cancellationToken);
            }
        };

        await channel.BasicConsumeAsync(queue, autoAck: false, consumer: consumer, cancellationToken: cancellationToken);
        await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
    }
}
