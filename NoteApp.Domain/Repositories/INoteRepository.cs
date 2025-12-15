using NoteApp.Domain.Entities;

namespace NoteApp.Domain.Repositories;

public interface INoteRepository
{
    Task<Note?> GetByIdAsync(Guid id);
    Task<List<Note>> GetNotesByUserAsync(Guid ownerId);
    Task AddAsync(Note note);
    Task UpdateAsync(Note note);
    Task DeleteAsync(Note note);
}