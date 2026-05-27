using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using aboriginal_art_gallery_api.Models;
using aboriginal_art_gallery_api.Persistence;

namespace aboriginal_art_gallery_api.Controllers;

/// <summary>
/// Controller for managing users and login functionality.
/// </summary>
[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly ArtGalleryContext _context;

    public UsersController(ArtGalleryContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retrieve all users.
    /// </summary>
    /// <returns>List of registered users</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserModel>>> GetUsers()
    {
        return await _context.Users.ToListAsync();
    }

    /// <summary>
    /// Login using username and password.
    /// </summary>
    /// <param name="login">Login details</param>
    /// <returns>Login result with username and role</returns>
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginModel login)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u =>
                u.Username == login.Username &&
                u.Password == login.Password);

        if (user == null)
            return Unauthorized("Invalid username or password.");

        return Ok(new
        {
            Message = "Login successful",
            Username = user.Username,
            Role = user.Role
        });
    }
}