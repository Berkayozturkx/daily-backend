using Microsoft.AspNetCore.Mvc;
using NoteApp.Application.Dtos;
using NoteApp.Application.Notes.CreateNote;
using NoteApp.Application.Notes.GetNoteById;
using NoteApp.Application.Notes.GetNotes;
using NoteApp.Application.Notes.UpdateNote;
using NoteApp.Application.Notes.DeleteNote;
using Microsoft.AspNetCore.Authorization;

namespace NoteApp.Api.Controllers;


[Authorize]
[ApiController]
[Route("api/[controller]")]
public class NotesController : ControllerBase
{
    private readonly CreateNoteHandler _create;
    private readonly GetNoteByIdHandler _getById;
    private readonly GetNotesHandler _getNotes;
    private readonly UpdateNoteHandler _update;
    private readonly DeleteNoteHandler _delete;
    public NotesController(
        CreateNoteHandler create,
        GetNoteByIdHandler getById,
        GetNotesHandler getNotes,
        UpdateNoteHandler update,
        DeleteNoteHandler delete)
    {
        _create = create;
        _getById = getById;
        _getNotes = getNotes;
        _update = update;
        _delete = delete;
    }

    private Guid GetUserId()
    {
    var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
    
    if (userIdClaim == null)
        {
            throw new Exception("UserId claim missing in token");
        }

    return Guid.Parse(userIdClaim.Value);
    }

    private Guid? GetUserIdOrNull()
    {
        var claim = User.Claims.FirstOrDefault(c => c.Type == "userId");
        return claim != null ? Guid.Parse(claim.Value) : (Guid?)null;
    }

    // ---------------- CREATE ----------------
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateNoteRequest req)
    {
        var userId = GetUserIdOrNull();
        if (userId == null)
        {
            return Unauthorized();
        }
        
        var id = await _create.HandleAsync(req, userId.Value);

        return Ok(new { NoteId = id });
    }

    // ---------------- LIST ----------------
    [HttpGet]
    public async Task<IActionResult> List()
    {
        var userId = GetUserIdOrNull();
    if (userId == null)
        return Unauthorized();

        var notes = await _getNotes.HandleAsync(userId.Value);
        return Ok(notes);
    }

    // ---------------- GET BY ID ----------------
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var userId = GetUserIdOrNull();
    if (userId == null)
        return Unauthorized();
        
        var note = await _getById.HandleAsync(id, userId.Value);

        return Ok(note);
    }

    // ---------------- UPDATE ----------------
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateNoteRequest req)
    {
        var userId = GetUserIdOrNull();
    if (userId == null)
        return Unauthorized();

        var result = await _update.HandleAsync(id, userId.Value, req);

        if (!result)
            return NotFound();

        return Ok(new { Success = true });
    }

    // ---------------- DELETE ----------------
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetUserIdOrNull();
    if (userId == null)
        return Unauthorized();

        var result = await _delete.HandleAsync(id, userId.Value);

        if (!result)
            return NotFound();

        return Ok(new { Success = true });
    }
}
