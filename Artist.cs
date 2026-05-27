using System.ComponentModel.DataAnnotations;

namespace aboriginal_art_gallery_api.Models;

public class Artist
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = "";

    [Required]
    [MaxLength(100)]
    public string Tribe { get; set; } = "";

    [MaxLength(500)]
    public string Biography { get; set; } = "";

    public List<Artifact> Artifacts { get; set; } = new();
}