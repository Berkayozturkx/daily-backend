using NoteApp.Domain.Entities;

namespace NoteApp.Domain.Repositories;

public interface ILogRepository
{
    Task SaveAsync(LogEntry entry);
}