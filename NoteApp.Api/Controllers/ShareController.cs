using Microsoft.AspNetCore.Mvc;
using NoteApp.Application.Sharing;
using NoteApp.Application.Dtos;
using Microsoft.AspNetCore.Authorization;

namespace NoteApp.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ShareController : ControllerBase
{
    private readonly ShareLinkService _service;
    private readonly IConfiguration _configuration;

    public ShareController(ShareLinkService service, IConfiguration configuration)
    {
        _service = service;
        _configuration = configuration;
    }

    private Guid? GetUserIdOrNull()
    {
        var claim = User.Claims.FirstOrDefault(c => c.Type == "userId");
        return claim != null ? Guid.Parse(claim.Value) : (Guid?)null;
    }

    // ---------------- CREATE OR UPDATE SHARE LINK ----------------
    [HttpPost("create")]
    public async Task<IActionResult> CreateShare([FromBody] CreateShareRequest req)
    {
        var userId = GetUserIdOrNull();
        if (userId == null)
            return Unauthorized();

        try
        {
            var token = await _service.CreateOrUpdateAsync(
                req.NoteId,
                userId.Value,
                req.Mode,
                req.Password,
                req.ExpiresAt
            );

            var baseUrl = _configuration["FrontendUrl"] ?? $"{Request.Scheme}://{Request.Host}";
            var url = $"{baseUrl}/s/{token}";
            return Ok(new { token, url });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    // ---------------- RESOLVE TOKEN - PASSWORD SAFE ----------------
    [AllowAnonymous]
    [HttpPost("resolve")]
    public async Task<IActionResult> ResolveShare([FromBody] ResolveShareRequest req)
    {
        Guid? userId = GetUserIdOrNull();

        var result = await _service.ResolveAsync(req.Token, req.Password, userId);

        if (result.Status == ShareResolveStatus.Success)
            return Ok(result.Note);

        if (result.Status == ShareResolveStatus.PasswordRequired)
            return Unauthorized(new { message = "Password required or invalid" });

        return NotFound();
    }

    // ---------------- GET SHARED NOTE BY TOKEN ----------------
    [AllowAnonymous]
    [HttpGet("note/{token}")]
    public async Task<IActionResult> GetSharedNote(string token, [FromQuery] string? password = null)
    {
        Guid? userId = GetUserIdOrNull();

        Console.WriteLine($"[ShareController] Resolving token: {token}");
        var result = await _service.ResolveAsync(token, password, userId);

        if (result.Status == ShareResolveStatus.Success)
        {
            Console.WriteLine($"[ShareController] Note found: {result.Note!.Id}");
            return Ok(result.Note);
        }

        Console.WriteLine($"[ShareController] Resolve failed: {result.Status}");

        return result.Status switch
        {
            ShareResolveStatus.NotFound => NotFound(),
            ShareResolveStatus.Expired => StatusCode(410, "Link expired"),
            ShareResolveStatus.Unauthorized => Forbid(),
            ShareResolveStatus.PasswordRequired => Unauthorized(new { message = "Password required" }),
            _ => NotFound()
        };
    }

    // ---------------- GET SHARED NOTE BY TOKEN (POST SUPPORT) ----------------
    [AllowAnonymous]
    [HttpPost("note/{token}")]
    public async Task<IActionResult> GetSharedNoteWithPost(string token, [FromBody] SharePasswordRequest? body)
    {
        return await GetSharedNote(token, body?.Password);
    }
}

public class SharePasswordRequest
{
    public string? Password { get; set; }
}
