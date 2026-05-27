using System.ComponentModel.DataAnnotations;

namespace aboriginal_art_gallery_api.Models;

public class UserModel
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Username { get; set; } = "";

    [Required]
    public string Password { get; set; } = "";

    [Required]
    [MaxLength(50)]
    public string Role { get; set; } = "";
}