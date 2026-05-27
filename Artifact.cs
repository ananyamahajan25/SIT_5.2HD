using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace aboriginal_art_gallery_api.Models;

public class Artifact
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = "";

    [Required]
    [MaxLength(50)]
    public string ArtType { get; set; } = "";

    [Range(1800, 2026)]
    public int YearCreated { get; set; }

    [Required]
    public int ArtistId { get; set; }

    [JsonIgnore]
    public Artist? Artist { get; set; }
}