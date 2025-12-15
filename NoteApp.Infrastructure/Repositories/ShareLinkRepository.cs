using Microsoft.EntityFrameworkCore;
using NoteApp.Domain.Entities;
using NoteApp.Domain.Repositories;

namespace NoteApp.Infrastructure.Repositories;

public class ShareLinkRepository : IShareLinkRepository
{
    private readonly AppDbContext _context;

    public ShareLinkRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(ShareLink link)
    {
        _context.ShareLinks.Add(link);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(ShareLink link)
    {
        _context.ShareLinks.Update(link);
        await _context.SaveChangesAsync();
    }

    public async Task<ShareLink?> GetByTokenAsync(string token)
    {
        return await _context.ShareLinks.FirstOrDefaultAsync(x => x.Token == token);
    }

    public async Task<ShareLink?> GetByNoteIdAsync(Guid noteId)
    {
        return await _context.ShareLinks.FirstOrDefaultAsync(x => x.NoteID == noteId);
    }

}