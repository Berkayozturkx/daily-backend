namespace NoteApp.Domain.Repositories;

public interface IEventPublisher
{
    Task PublishAsync(string routingKey, object message);
}