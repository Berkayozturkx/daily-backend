using NoteApp.Domain.Entities;

namespace NoteApp.Domain.Repositories;

public interface IUserRepository
{
    Task AddAsync(User user);
    Task<User?> GetByEmailAsync(string mail);
}