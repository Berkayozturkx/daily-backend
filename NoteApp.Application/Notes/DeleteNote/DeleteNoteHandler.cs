using NoteApp.Domain.Repositories;

namespace NoteApp.Application.Notes.DeleteNote;

public class DeleteNoteHandler
{
    private readonly INoteRepository _repo;
    private readonly IEventPublisher _event;


    public DeleteNoteHandler(INoteRepository repo, IEventPublisher eventPublisher)
    {
        _repo = repo;
        _event = eventPublisher;
    }

    public async Task<bool> HandleAsync(Guid id, Guid userId)
    {
        var note = await _repo.GetByIdAsync(id);

        if (note == null || note.OwnerId != userId)
        {
            return false;
        }

        await _repo.DeleteAsync(note);

        // EVENT
        await _event.PublishAsync("note.deleted", new
        {
            NoteId = note.Id,
            UserId = userId,
            Timestamp = DateTime.UtcNow
        });

        return true;
    }
}