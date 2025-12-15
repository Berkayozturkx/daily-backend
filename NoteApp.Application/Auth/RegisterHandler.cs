using NoteApp.Application.Dtos;
using NoteApp.Domain.Entities;
using NoteApp.Domain.Repositories;

namespace NoteApp.Application.Auth;

public class RegisterHandler
{
    private readonly IUserRepository _users;
    private readonly AuthService _auth;

    public RegisterHandler(IUserRepository users, AuthService auth)
    {
        _users = users;
        _auth = auth;
    }

    public async Task<bool> HandleAsync(RegisterRequest request)
    {
        if (await _users.GetByEmailAsync(request.Email) != null)
        {
            return false;
        }

        var user = new User
        {
            ID = Guid.NewGuid(),
            Email = request.Email,
            PasswordHash = _auth.HashPassword(request.Password),

        };

        await _users.AddAsync(user);
        return true;
    }

    
}