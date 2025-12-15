using Microsoft.AspNetCore.Mvc;
using NoteApp.Application.Auth;
using NoteApp.Application.Dtos;

namespace NoteApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly RegisterHandler _register;
    private readonly LoginHandler _login;

    public AuthController(RegisterHandler register, LoginHandler login)
    {
        _register = register;
        _login = login;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest req)
    {
        var success = await _register.HandleAsync(req);
        if (!success) return BadRequest("Email already exists");
        return Ok("User created");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        var token = await _login.HandleAsync(req);
        if (token == null) return Unauthorized();
        return Ok(new { token });
    }
}