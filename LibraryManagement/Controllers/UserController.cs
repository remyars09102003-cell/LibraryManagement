using LibraryManagement.Data;
using LibraryManagement.Dtos;
using LibraryManagement.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LibraryManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly LibraryDbContext dbContext;
        private readonly ILogger<UserController> logger;

        public UserController(
            LibraryDbContext dbContext,
            ILogger<UserController> logger)
        {
            this.dbContext = dbContext;
            this.logger = logger;
        }

        // POST: api/User/register
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
            {
                return BadRequest("Username and password are required.");
            }

            try
            {
                var exists = await dbContext.Users.AnyAsync(u => u.Username == dto.Username);
                if (exists)
                {
                    return Conflict("Username already taken.");
                }

                var user = new LibraryManagement.Entity.User
                {
                    Username = dto.Username,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                    Role = "User"
                };

                var entityEntry = dbContext.Users.Add(user);
                await dbContext.SaveChangesAsync();

                return Ok(new { message = "User registered successfully.", username = user.Username });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error registering user {Username}", dto.Username);
                return StatusCode(500, "An error occurred while registering the user.");
            }
        }

        // GET: api/User  (admin only — list all users, no password hashes exposed)
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUsers()
        {
            try
            {
                var users = await dbContext.Users
                    .Select(u => new { u.Id, u.Username, u.Role })
                    .ToListAsync();

                return Ok(users);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error fetching users");
                return StatusCode(500, "An error occurred while fetching users.");
            }
        }

        // GET: api/User/5  (admin only)
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUserById(int id)
        {
            try
            {
                var user = await dbContext.Users
                    
                    .Select(u => new { u.Id, u.Username, u.Role })
                    .FirstOrDefaultAsync();

                if (user == null) return NotFound("User not found");

                return Ok(user);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error fetching user with id {Id}", id);
                return StatusCode(500, "An error occurred while fetching the user.");
            }
        }

        // DELETE: api/User/5  (admin only)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                var user = await dbContext.Users.FindAsync(id);
                if (user == null) return NotFound("User not found");

                dbContext.Users.Remove(user);
                await dbContext.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error deleting user with id {Id}", id);
                return StatusCode(500, "An error occurred while deleting the user.");
            }
        }
    }
}