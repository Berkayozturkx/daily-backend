namespace NoteApp.Domain.Entities;

public class ShareLink
{
    public Guid ID {get;set;}
    public Guid NoteID {get;set;}
    public string Token {get; set;} = default!;
    public ShareMode Mode {get; set;}
    public string? PasswordHash {get; set;}
    public DateTime? ExpiresAt {get;set;}
    public DateTime CreatedAt{get;set;}

}