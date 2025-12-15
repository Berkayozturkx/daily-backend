using NoteApp.Domain.Entities;
using NoteApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace NoteApp.Infrastructure.Repositories;

public class LogRepository : ILogRepository
{
    private readonly AppDbContext _context;

    public LogRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task SaveAsync(LogEntry entry)
    {
        _context.Set<LogEntry>().Add(entry);
        await _context.SaveChangesAsync();
    }
}