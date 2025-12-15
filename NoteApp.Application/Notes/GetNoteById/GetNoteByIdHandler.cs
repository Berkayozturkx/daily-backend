using NoteApp.Domain.Entities;
using NoteApp.Domain.Repositories;

namespace NoteApp.Application.Notes.GetNoteById;

public class GetNoteByIdHandler
{
    private readonly INoteRepository _repo;

    public GetNoteByIdHandler(INoteRepository repo)
    {
        _repo = repo;
    }

    public async Task<Note?> HandleAsync(Guid id, Guid userId)
    {
        var note = await _repo.GetByIdAsync(id);

        if (note == null || note.OwnerId != userId)
        {
            return null;
        }

        return note;
    }
}