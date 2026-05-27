using System.ComponentModel.DataAnnotations;

namespace aboriginal_art_gallery_api.Models;

public class Exhibition
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string ExhibitionName { get; set; } = "";

    [Required]
    [MaxLength(150)]
    public string Location { get; set; } = "";

    [Required]
    public DateTime ExhibitionDate { get; set; }
}