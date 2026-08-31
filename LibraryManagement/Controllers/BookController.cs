using AutoMapper;
using LibraryManagement.Data;
using LibraryManagement.Dtos;
using LibraryManagement.Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LibraryManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly LibraryDbContext dbContext;
        private readonly IMapper mapper;
        private readonly ILogger<BookController> logger;
        private readonly IConfiguration configuration;

        public BookController(
            LibraryDbContext dbContext,
            IMapper mapper,
            ILogger<BookController> logger,
            IConfiguration configuration)
        {
            this.dbContext = dbContext;
            this.mapper = mapper;
            this.logger = logger;
            this.configuration = configuration;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto loginDto)
        {
            try
            {
                var user = dbContext.Set<User>().FirstOrDefault(
                    u => u.Username == loginDto.Username);

                if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
                {
                    return Unauthorized("Invalid username or password");
                }

                var claims = new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(ClaimTypes.Name, user.Username?.ToString()),
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Role, user.Role?.ToString()),
                };

                var jwtKey = configuration["Jwt:Key"];
                if (string.IsNullOrEmpty(jwtKey))
                {
                    logger.LogError("JWT key is missing from configuration (Jwt:Key)");
                    return StatusCode(500, "Server authentication is misconfigured.");
                }

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: configuration["Jwt:Issuer"],
                    audience: configuration["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.UtcNow.AddHours(1),
                    signingCredentials: creds);

                string tokenString = new JwtSecurityTokenHandler().WriteToken(token);

                return Ok(new { token = tokenString, expiresAt = token.ValidTo });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error during login");
                return StatusCode(500, "An error occurred while logging in.");
            }
        }

        [HttpGet]
        public IActionResult GetBooks()
        {
            try
            {
                var books = dbContext.Books.ToList();
                var bookDto = mapper.Map<List<BookDto>>(books);
                return Ok(bookDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error fetching books");
                return StatusCode(500, "An error occurred while fetching books.");
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetBookById(int id)
        {
            try
            {
                var book = dbContext.Books.Find(id);
                if (book == null) return NotFound("Book not found");

                var bookDto = mapper.Map<BookDto>(book);
                return Ok(bookDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error fetching book with id {Id}", id);
                return StatusCode(500, "An error occurred while fetching the book.");
            }
        }

        [HttpPost]
        public IActionResult CreateBook(BookDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var book = mapper.Map<Book>(dto);
                dbContext.Books.Add(book);
                dbContext.SaveChanges();

                var resultDto = mapper.Map<BookDto>(book);
                return CreatedAtAction(nameof(GetBookById), new { id = book.Id }, resultDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error creating book");
                return StatusCode(500, "An error occurred while creating the book.");
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id, BookDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var book = dbContext.Books.Find(id);
                if (book == null) return NotFound("Book not found");

                mapper.Map(dto, book);
                dbContext.SaveChanges();

                var resultDto = mapper.Map<BookDto>(book);
                return Ok(resultDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error updating book with id {Id}", id);
                return StatusCode(500, "An error occurred while updating the book.");
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            try
            {
                var book = dbContext.Books.Find(id);
                if (book == null) return NotFound("Book not found");

                dbContext.Books.Remove(book);
                dbContext.SaveChanges();
                return NoContent();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error deleting book with id {Id}", id);
                return StatusCode(500, "An error occurred while deleting the book.");
            }
        }
    }
}