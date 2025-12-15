namespace NoteApp.Domain.Entities;

public class User
{
    public Guid ID {get; set;}
    public string Email {get;set;} = default!;
    public string PasswordHash {get; set;} = default!;
}