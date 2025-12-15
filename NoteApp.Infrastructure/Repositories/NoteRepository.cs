using Microsoft.EntityFrameworkCore;
using NoteApp.Domain.Entities;
using NoteApp.Domain.Repositories;

namespace NoteApp.Infrastructure.Repositories;

public class NoteRepository : INoteRepository
{
    private readonly AppDbContext _context;

    // 🔥 DOĞRU CONSTRUCTOR
    public NoteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Note note)
    {
        _context.Notes.Add(note);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Note note)
    {
        _context.Notes.Remove(note);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Note note)
    {
        _context.Notes.Update(note);
        await _context.SaveChangesAsync();
    }

    // 🔥 BURASI DA DÜZELTİLMELİ (Note yerine Note?)
    public async Task<Note?> GetByIdAsync(Guid id)
    {
        return await _context.Notes.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Note>> GetNotesByUserAsync(Guid ownerId)
    {
        return await _context.Notes
            .Where(x => x.OwnerId == ownerId)
            .ToListAsync();
    }
}
