using Microsoft.EntityFrameworkCore;
using NoteApp.Domain.Entities;
using NoteApp.Infrastructure;

namespace NoteApp.Infrastructure;

public class AppDbContext: DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
    {
        
    }

    public DbSet<Note> Notes => Set<Note>();
    public DbSet<User> Users => Set<User>();
    public DbSet<ShareLink> ShareLinks => Set<ShareLink>();
    public DbSet<LogEntry> Logs => Set<LogEntry>();

}