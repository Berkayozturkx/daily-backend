using NoteApp.Domain.Entities;
using NoteApp.Domain.Repositories;
using System.Security.Cryptography;
using System.Text;

namespace NoteApp.Application.Sharing;

public class ShareLinkService
{
    private readonly IShareLinkRepository _repo;
    private readonly INoteRepository _notes;

    private readonly IEventPublisher _event;

    public ShareLinkService(IShareLinkRepository repo, INoteRepository notes, IEventPublisher eventPublisher)
    {
        _repo = repo;
        _notes = notes;
        _event = eventPublisher;
    }

    private string Hash(string input)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes);
    }

    public async Task<string> CreateOrUpdateAsync(Guid noteId, Guid userId, ShareMode mode, string? password, DateTime? expiresAt)
    {
        var note = await _notes.GetByIdAsync(noteId);

        // 1️⃣ Not var mı?
        if (note == null)
            throw new Exception("Note not found");

        // 2️⃣ Bu notun sahibi bu kullanıcı mı?
        if (note.OwnerId != userId)
            throw new UnauthorizedAccessException("You cannot share a note you do not own.");

        // 3️⃣ Var olan sharelink varsa getir
        var existing = await _repo.GetByNoteIdAsync(noteId);
        var token = existing?.Token ?? Guid.NewGuid().ToString("N");

        var link = existing ?? new ShareLink{
        ID = Guid.NewGuid(),
        NoteID = noteId,
        Token = token,
        CreatedAt = DateTime.UtcNow
        };

        link.Mode = mode;
        link.ExpiresAt = expiresAt;
        link.PasswordHash = password == null ? null : Hash(password);

        if (existing == null)
            await _repo.AddAsync(link);
        else
            await _repo.UpdateAsync(link);

        
        await _event.PublishAsync("note.shared", new
        {
            NoteId = noteId,
            UserId = userId,
            Mode = mode.ToString(),
            Timestamp = DateTime.UtcNow
        });

        return token;
}

    public async Task<ShareResolveResult> ResolveAsync(string token, string? password, Guid? userId)
    {
        Console.WriteLine($"[ShareService] Checking token: {token}");
        var link = await _repo.GetByTokenAsync(token);
        if (link == null)
        {
            Console.WriteLine("[ShareService] Link is null");
            return new ShareResolveResult { Status = ShareResolveStatus.NotFound };
        }

        var note = await _notes.GetByIdAsync(link.NoteID);
        if (note == null)
        {
            Console.WriteLine($"[ShareService] Note {link.NoteID} is null");
            return new ShareResolveResult { Status = ShareResolveStatus.NotFound };
        }

        // EXPIRED CHECK
        if (link.ExpiresAt != null && link.ExpiresAt < DateTime.UtcNow)
        {
            Console.WriteLine("[ShareService] Link expired");
            return new ShareResolveResult { Status = ShareResolveStatus.Expired };
        }

        switch (link.Mode)
        {
            case ShareMode.Private:
                // Private not = sadece sahibi görebilir
                if (userId != note.OwnerId)
                {
                    Console.WriteLine("[ShareService] Mode Private, user not owner");
                    return new ShareResolveResult { Status = ShareResolveStatus.Unauthorized };
                }
                break;

            case ShareMode.Protected:
                // Sahibi ise → şifre isteme
                if (userId == note.OwnerId)
                    break;

                // Sahibi değilse → şifre zorunlu
                if (password == null || link.PasswordHash != Hash(password))
                {
                    Console.WriteLine("[ShareService] Password required or invalid");
                    return new ShareResolveResult { Status = ShareResolveStatus.PasswordRequired };
                }
                break;

            case ShareMode.Public:
                // Herkes görebilir
                break;
        }

        await _event.PublishAsync("note.viewed", new
        {
            Token = token,
            NoteId = link.NoteID,
            ViewerUserId = userId, // anon kullanıcılar için null olabilir
            Timestamp = DateTime.UtcNow
        });

        return new ShareResolveResult { Status = ShareResolveStatus.Success, Note = note };
    }
}

public class ShareResolveResult
{
    public ShareResolveStatus Status { get; set; }
    public Note? Note { get; set; }
}

public enum ShareResolveStatus
{
    Success,
    NotFound,
    Expired,
    Unauthorized,
    PasswordRequired
}