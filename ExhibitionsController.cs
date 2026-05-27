using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using aboriginal_art_gallery_api.Models;
using aboriginal_art_gallery_api.Persistence;

namespace aboriginal_art_gallery_api.Controllers;

/// <summary>
/// Controller for managing gallery exhibitions.
/// </summary>
[ApiController]
[Route("api/exhibitions")]
public class ExhibitionsController : ControllerBase
{
    private readonly ArtGalleryContext _context;

    public ExhibitionsController(ArtGalleryContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retrieve all exhibitions.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Exhibition>>> GetExhibitions()
    {
        return await _context.Exhibitions.ToListAsync();
    }

    /// <summary>
    /// Retrieve one exhibition by ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Exhibition>> GetExhibition(int id)
    {
        var exhibition = await _context.Exhibitions.FindAsync(id);

        if (exhibition == null)
            return NotFound();

        return exhibition;
    }

    /// <summary>
    /// Create a new exhibition.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Exhibition>> CreateExhibition(Exhibition exhibition)
    {
        _context.Exhibitions.Add(exhibition);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetExhibition), new { id = exhibition.Id }, exhibition);
    }

    /// <summary>
    /// Update an existing exhibition.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateExhibition(int id, Exhibition exhibition)
    {
        if (id != exhibition.Id)
            return BadRequest();

        _context.Entry(exhibition).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Delete an exhibition.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteExhibition(int id)
    {
        var exhibition = await _context.Exhibitions.FindAsync(id);

        if (exhibition == null)
            return NotFound();

        _context.Exhibitions.Remove(exhibition);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}