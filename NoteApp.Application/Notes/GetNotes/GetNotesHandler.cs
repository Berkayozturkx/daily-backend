using NoteApp.Domain.Entities;
using NoteApp.Domain.Repositories;

namespace NoteApp.Application.Notes.GetNotes;

public class GetNotesHandler
{
    private readonly INoteRepository _repo;

    public GetNotesHandler(INoteRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<Note>> HandleAsync(Guid userId)
    {
        return await _repo.GetNotesByUserAsync(userId);
    }
}