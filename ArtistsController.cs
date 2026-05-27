using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using aboriginal_art_gallery_api.Models;
using aboriginal_art_gallery_api.Persistence;

namespace aboriginal_art_gallery_api.Controllers;

/// <summary>
/// Controller for managing Aboriginal artists.
/// </summary>
[ApiController]
[Route("api/artists")]
public class ArtistsController : ControllerBase
{
    private readonly ArtGalleryContext _context;

    public ArtistsController(ArtGalleryContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retrieve all artists with their related artifacts.
    /// </summary>
    /// <returns>List of artists</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Artist>>> GetArtists()
    {
        return await _context.Artists
            .Include(a => a.Artifacts)
            .ToListAsync();
    }

    /// <summary>
    /// Retrieve a single artist by ID with related artifacts.
    /// </summary>
    /// <param name="id">Artist ID</param>
    /// <returns>Artist details</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<Artist>> GetArtist(int id)
    {
        var artist = await _context.Artists
            .Include(a => a.Artifacts)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (artist == null)
            return NotFound();

        return artist;
    }

    /// <summary>
    /// Create a new Aboriginal artist.
    /// </summary>
    /// <param name="artist">Artist object</param>
    /// <returns>Created artist</returns>
    [HttpPost]
    public async Task<ActionResult<Artist>> CreateArtist(Artist artist)
    {
        _context.Artists.Add(artist);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetArtist), new { id = artist.Id }, artist);
    }

    /// <summary>
    /// Update an existing artist.
    /// </summary>
    /// <param name="id">Artist ID</param>
    /// <param name="artist">Updated artist object</param>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateArtist(int id, Artist artist)
    {
        if (id != artist.Id)
            return BadRequest();

        _context.Entry(artist).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Delete an artist by ID.
    /// </summary>
    /// <param name="id">Artist ID</param>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteArtist(int id)
    {
        var artist = await _context.Artists.FindAsync(id);

        if (artist == null)
            return NotFound();

        _context.Artists.Remove(artist);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}