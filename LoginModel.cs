using System.ComponentModel.DataAnnotations;

namespace aboriginal_art_gallery_api.Models;

public class LoginModel
{
    [Required]
    public string Username { get; set; } = "";

    [Required]
    public string Password { get; set; } = "";
}