using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using aboriginal_art_gallery_api.Models;
using aboriginal_art_gallery_api.Persistence;

namespace aboriginal_art_gallery_api.Controllers;

/// <summary>
/// Controller for managing Aboriginal art artifacts.
/// </summary>
[ApiController]
[Route("api/artifacts")]
public class ArtifactsController : ControllerBase
{
    private readonly ArtGalleryContext _context;

    public ArtifactsController(ArtGalleryContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retrieve all artifacts.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Artifact>>> GetArtifacts()
    {
        return await _context.Artifacts.ToListAsync();
    }

    /// <summary>
    /// Retrieve one artifact by ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Artifact>> GetArtifact(int id)
    {
        var artifact = await _context.Artifacts.FindAsync(id);

        if (artifact == null)
            return NotFound();

        return artifact;
    }

    /// <summary>
    /// Create a new artifact.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Artifact>> CreateArtifact(Artifact artifact)
    {
        _context.Artifacts.Add(artifact);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetArtifact), new { id = artifact.Id }, artifact);
    }

    /// <summary>
    /// Update an existing artifact.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateArtifact(int id, Artifact artifact)
    {
        if (id != artifact.Id)
            return BadRequest();

        _context.Entry(artifact).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Delete an artifact.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteArtifact(int id)
    {
        var artifact = await _context.Artifacts.FindAsync(id);

        if (artifact == null)
            return NotFound();

        _context.Artifacts.Remove(artifact);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}