using NoteApp.Domain.Entities;

namespace NoteApp.Domain.Repositories;

public interface IShareLinkRepository
{
    Task<ShareLink?> GetByTokenAsync(string token);
    Task<ShareLink?> GetByNoteIdAsync(Guid noteId);
    Task AddAsync(ShareLink link);
    Task UpdateAsync(ShareLink link);
}