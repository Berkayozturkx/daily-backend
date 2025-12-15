using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using NoteApp.Domain.Repositories;
using NoteApp.Domain.Entities;
using Microsoft.Extensions.Configuration;

public class RabbitMqLogWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IConfiguration _configuration;

    public RabbitMqLogWorker(IServiceProvider serviceProvider, IConfiguration configuration)
    {
        _serviceProvider = serviceProvider;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory 
        { 
            HostName = _configuration["RabbitMq:HostName"],
            UserName = _configuration["RabbitMq:UserName"],
            Password = _configuration["RabbitMq:Password"]
        };
        using var connection = await factory.CreateConnectionAsync();
        using var channel = await connection.CreateChannelAsync();

        await channel.ExchangeDeclareAsync("noteapp.exchange", ExchangeType.Topic, durable: true);

        await channel.QueueDeclareAsync("noteapp.audit", durable: true, exclusive: false);
        await channel.QueueBindAsync("noteapp.audit", "noteapp.exchange", "note.*");

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (model, ea) =>
        {
            try
            {
                var json = Encoding.UTF8.GetString(ea.Body.ToArray());
                var payload = JsonSerializer.Deserialize<Dictionary<string, object>>(json);

                var logEntry = new LogEntry
                {
                    Id = Guid.NewGuid(),
                    EventType = ea.RoutingKey,
                    Timestamp = DateTime.UtcNow,
                    PayloadJson = json,
                    NoteId = payload.ContainsKey("NoteId") ? Guid.Parse(payload["NoteId"].ToString()!): null,
                    UserId = payload.ContainsKey("UserId") ? Guid.Parse(payload["UserId"].ToString()!) : null
                };

                using var scope = _serviceProvider.CreateScope();
                var repo = scope.ServiceProvider.GetRequiredService<ILogRepository>();
                
                await repo.SaveAsync(logEntry);

                Console.WriteLine($"✔ Log saved → {json}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving log: " + ex.Message);
            }
        };

        await channel.BasicConsumeAsync("noteapp.audit", autoAck: true, consumer);

        Console.WriteLine("🟢 LogWorker listening...");
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}
