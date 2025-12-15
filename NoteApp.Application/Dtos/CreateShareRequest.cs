using NoteApp.Domain.Entities;
namespace NoteApp.Application.Sharing;

public class CreateShareRequest
{
    public Guid NoteId { get; set; }
    public ShareMode Mode { get; set; }
    public string? Password { get; set; }
    public DateTime? ExpiresAt { get; set; }
}