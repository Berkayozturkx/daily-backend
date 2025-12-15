namespace NoteApp.Application.Dtos;

public class CreateNoteRequest
{
    public string Title {get;set;} = default!;
    public string ContentMarkdown {get;set;} = default!;

}