using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RaceDay___MS.Data;
using RaceDay___MS.DTOs;
using RaceDay___MS.Model;
using RaceDay___MS.Services;

namespace RaceDay___MS.Controllers
{
    // References
    // Lecturer demo project - CampusLibraryiAPI (controller structure, [Authorize(Roles)]) https://mystudies.iie.edu.za/d2l/le/lessons/95411/topics/7207054
    // https://learn.microsoft.com/en-us/aspnet/core/web-api/
    // https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/routing
    // https://learn.microsoft.com/en-us/aspnet/core/web-api/action-return-types
    // https://learn.microsoft.com/en-us/aspnet/core/security/authorization/role

    [ApiController]
    [Route("api/auth")]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly RaceDayDbContext _context;
        private readonly JwtService _jwtService;
        private readonly PasswordHashService _passwordService;
        private readonly IBlobStorage _blobStorage;
        private readonly string _container;

        public AuthController(
            RaceDayDbContext context,
            JwtService jwtService,
            PasswordHashService passwordService,
            IBlobStorage blobStorage,
            IConfiguration configuration)
        {
            _context = context;
            _jwtService = jwtService;
            _passwordService = passwordService;
            _blobStorage = blobStorage;
            _container = configuration["BlobStorage:ProfilePicturesContainer"] ?? "profile-pictures";
        }

        [HttpPost("register")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Register(
            [FromForm] RegisterDto request)
        {
            if (request.DateOfBirth > DateTime.Today)
            {
                ModelState.AddModelError(nameof(request.DateOfBirth), "Date of birth cannot be in the future.");
                return ValidationProblem(ModelState);
            }

            var email = request.Email.Trim().ToLowerInvariant();

            if (await _context.Users.AnyAsync(u => u.Email == email))
            {
                return Conflict("Email is already registered.");
            }

            var user = new User
            {
                FullName = request.FullName.Trim(),
                DateOfBirth = request.DateOfBirth!.Value.Date,
                Role = request.Role,
                Email = email,
                PasswordHash = _passwordService.HashPassword(request.Password),
                CellNumber = request.CellNumber
            };

            if (request.ProfilePic != null)
            {
                user.Profile_Pic = await _blobStorage.UploadImageAsync(
                    request.ProfilePic, _container, "user");
            }

            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            return Created(
                $"/api/users/{user.UserId}",
                UserResponseDto.FromEntity(user));
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login(
            LoginDto request)
        {
            var email = request.Email.Trim().ToLowerInvariant();

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);

           
            if (user == null ||
                !_passwordService.VerifyPassword(request.Password, user.PasswordHash))
            {
                return Unauthorized("Invalid email or password.");
            }

            var token = _jwtService.GenerateToken(
                user.UserId,
                user.Email,
                user.FullName,
                user.Role);

            return Ok(new LoginResponseDto
            {
                Token = token,
                ExpiresAtUtc = DateTime.UtcNow.AddHours(JwtService.TokenLifetimeHours),
                UserId = user.UserId,
                FullName = user.FullName,
                Role = user.Role
            });
        }
    }
}