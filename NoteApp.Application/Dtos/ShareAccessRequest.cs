namespace NoteApp.Application.Dtos;

public class ShareAccessRequest
{
    public Guid ShareId { get; set; }
    public string Password { get; set; } = string.Empty;
}