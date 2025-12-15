using NoteApp.Application.Dtos;
using NoteApp.Domain.Entities;
using NoteApp.Domain.Repositories;


namespace NoteApp.Application.Notes.CreateNote;

public class CreateNoteHandler
{
    private readonly INoteRepository _noteRepository;
    private readonly IEventPublisher _eventPublisher;

    public CreateNoteHandler (INoteRepository noteRepository, IEventPublisher eventPublisher)
    {
        _noteRepository = noteRepository;
        _eventPublisher = eventPublisher;
    }

    public async Task<Guid> HandleAsync(CreateNoteRequest request, Guid userID)
    {
        var note = new Note
        {
            Id = Guid.NewGuid(),
            OwnerId = userID,
            Title = request.Title,
            ContentMarkdown = request.ContentMarkdown,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _noteRepository.AddAsync(note);

        await _eventPublisher.PublishAsync("note.created", new 
        {
            NoteId = note.Id,
            UserId = userID,
            Timestamp = DateTime.UtcNow
        });
        
        return note.Id;
    }
}