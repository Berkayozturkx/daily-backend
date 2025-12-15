using NoteApp.Application.Dtos;
using NoteApp.Domain.Entities;
using NoteApp.Domain.Repositories;

namespace NoteApp.Application.Auth;

public class LoginHandler
{
    private readonly IUserRepository _users;
    private readonly AuthService _auth;

    public LoginHandler(IUserRepository users, AuthService auth)
    {
        _users = users;
        _auth = auth;
    }

    public async Task<string?> HandleAsync(LoginRequest request)
    {
        var user = await _users.GetByEmailAsync(request.Email);

        if (user == null)
        {
            return null;
        }

        var hashed = _auth.HashPassword(request.Password);

        if (hashed != user.PasswordHash)
        {
            return null;
        }

        return _auth.GenerateToken(user);
    }
}