namespace NoteApp.Application.Dtos;
public class UpdateNoteRequest
{
    public string Title {get;set;} = default!;
    public string ContentMarkdown {get;set;} = default!;
}