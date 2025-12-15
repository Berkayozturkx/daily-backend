namespace NoteApp.Application.Sharing;

public class ResolveShareRequest
{
    public string Token { get; set; } = default!;
    public string? Password { get; set; }
}