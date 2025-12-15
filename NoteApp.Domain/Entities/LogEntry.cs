namespace NoteApp.Domain.Entities;
public class LogEntry
{
    public Guid Id { get; set; }
    public string EventType { get; set; } = default!;
    public Guid? UserId { get; set; }
    public Guid? NoteId { get; set; }
    public DateTime Timestamp { get; set; }
    public string PayloadJson { get; set; } = default!;
}
