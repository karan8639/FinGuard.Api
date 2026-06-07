using Microsoft.AspNetCore.Mvc;
using FinGuard.Api.Data;
using FinGuard.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FinGuard.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProfileController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProfileController(AppDbContext context)
    {
        _context = context;
    }

    // POST: api/profile
    [HttpPost]
    public async Task<IActionResult> CreateProfile([FromBody] UserProfile profile)
    {
        if (profile == null) return BadRequest();

        profile.Id = Guid.NewGuid();
        profile.CreatedAt = DateTime.UtcNow;

        _context.UserProfiles.Add(profile);
        await _context.SaveChangesAsync();

        return Ok(profile);
    }

    // GET: api/profile/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetProfile(Guid id)
    {
        var profile = await _context.UserProfiles.FindAsync(id);
        if (profile == null) return NotFound();
        return Ok(profile);
    }
}