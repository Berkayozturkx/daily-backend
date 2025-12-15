namespace NoteApp.Domain.Entities;

public class Note
{
    public Guid Id {get; set;}
    public Guid OwnerId {get; set;}
    public string Title {get; set;} = default!;
    public string ContentMarkdown {get; set;} = default!;
    public DateTime CreatedAt {get; set;}
    public DateTime UpdatedAt {get;set;}
}