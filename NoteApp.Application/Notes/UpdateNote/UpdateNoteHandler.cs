using NoteApp.Application.Dtos;
using NoteApp.Domain.Repositories;

namespace NoteApp.Application.Notes.UpdateNote;

public class UpdateNoteHandler
{
    private readonly INoteRepository _repo;
    private readonly IEventPublisher _event;

    public UpdateNoteHandler(INoteRepository repo, IEventPublisher events)
    {
        _repo = repo;
        _event = events;
    }

    public async Task<bool> HandleAsync(Guid id, Guid userId, UpdateNoteRequest request)
    {
        var note = await _repo.GetByIdAsync(id);

        if (note == null || note.OwnerId != userId)
        {
            return false;
        }

        note.Title = request.Title;
        note.ContentMarkdown = request.ContentMarkdown;
        note.UpdatedAt = DateTime.UtcNow;

        await _repo.UpdateAsync(note);

        // EVENT
        await _event.PublishAsync("note.updated", new
        {
            NoteId = note.Id,
            UserId = userId,
            Timestamp = DateTime.UtcNow
        });

        return true;
    }
}