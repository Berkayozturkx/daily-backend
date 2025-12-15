using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using NoteApp.Domain.Repositories;

namespace NoteApp.Infrastructure.Messaging;

public class EventPublisher : IEventPublisher
{
    private readonly ConnectionFactory _factory;

    public EventPublisher(string hostName, string userName, string password)
    {
        _factory = new ConnectionFactory
        {
            HostName = hostName,
            UserName = userName,
            Password = password
        };
    }

    public async Task PublishAsync(string routingKey, object message)
    {
        await using var connection = await _factory.CreateConnectionAsync();
        await using var channel = await connection.CreateChannelAsync();

        // EXCHANGE
    await channel.ExchangeDeclareAsync(
        exchange: "noteapp.exchange",
        type: ExchangeType.Topic,
        durable: true
    );

    // NORMAL LOG QUEUE → WORKER TÜKETİR
    await channel.QueueDeclareAsync(
        queue: "logs",
        durable: true,
        exclusive: false,
        autoDelete: false
    );

    await channel.QueueBindAsync(
        queue: "logs",
        exchange: "noteapp.exchange",
        routingKey: routingKey
    );

    // 🔥 AUDIT QUEUE → HİÇBİR ZAMAN TÜKETİLMEZ
    await channel.QueueDeclareAsync(
        queue: "audit.logs",
        durable: true,
        exclusive: false,
        autoDelete: false
    );

    // routingKey fark etmeksizin TÜM event’leri kopyalıyoruz
    await channel.QueueBindAsync(
        queue: "audit.logs",
        exchange: "noteapp.exchange",
        routingKey: "#"
    );

    var json = JsonSerializer.Serialize(message);
    var body = Encoding.UTF8.GetBytes(json);

    await channel.BasicPublishAsync(
        exchange: "noteapp.exchange",
        routingKey: routingKey,
        mandatory: false,
        body: body
    );
    }
}
