using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RaceDay___MS.Data;
using RaceDay___MS.DTOs;
using RaceDay___MS.Services;
using static RaceDay___MS.Model.RaceDayConstant;

namespace RaceDay___MS.Controllers
{
    // References
    // Lecturer demo project - CampusLibraryiAPI (controller structure, [Authorize(Roles)]) https://mystudies.iie.edu.za/d2l/le/lessons/95411/topics/7207054
    // https://learn.microsoft.com/en-us/aspnet/core/web-api/
    // https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/routing
    // https://learn.microsoft.com/en-us/aspnet/core/web-api/action-return-types
    // https://learn.microsoft.com/en-us/aspnet/core/security/authorization/role

    [ApiController]
    [Route("api/users")]
    [Produces("application/json")]
    [Authorize(Roles = Roles.All)]
    public class UsersController : ControllerBase
    {
        private readonly RaceDayDbContext _context;
        private readonly PasswordHashService _passwordService;
        private readonly IBlobStorage _blobStorage;
        private readonly string _container;

        public UsersController(
            RaceDayDbContext context,
            PasswordHashService passwordService,
            IBlobStorage blobStorage,
            IConfiguration configuration)
        {
            _context = context;
            _passwordService = passwordService;
            _blobStorage = blobStorage;
            _container = configuration["BlobStorage:ProfilePicturesContainer"] ?? "profile-pictures";
        }

        [HttpGet("{userId}")]
        [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMyProfile(int userId)
        {
            if (userId != User.GetUserId())
            {
                return Forbid();
            }

            var user = await _context.Users.FindAsync(userId);

            if (user == null)
            {
                return NotFound();
            }

            return Ok(UserResponseDto.FromEntity(user));
        }

        [HttpPut("{userId}")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateMyProfile(
            int userId,
            [FromForm] UpdateProfileDto request)
        {
            if (userId != User.GetUserId())
            {
                return Forbid();
            }

            var user = await _context.Users.FindAsync(userId);

            if (user == null)
            {
                return NotFound();
            }

            if (request.DateOfBirth > DateTime.Today)
            {
                ModelState.AddModelError(nameof(request.DateOfBirth), "Date of birth cannot be in the future.");
            }

            var email = request.Email.Trim().ToLowerInvariant();

            if (await _context.Users.AnyAsync(u => u.Email == email && u.UserId != userId))
            {
                ModelState.AddModelError(nameof(request.Email), "This email is already used by another account.");
            }

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            user.FullName = request.FullName.Trim();
            user.DateOfBirth = request.DateOfBirth!.Value.Date;
            user.Email = email;
            // Part 3 fix: only change the password when a new one is supplied,
            // otherwise a profile update from the MVC app would wipe the existing password
            if (!string.IsNullOrWhiteSpace(request.Password))
            {
                user.PasswordHash = _passwordService.HashPassword(request.Password);
            }
           
            user.CellNumber = request.CellNumber;

            if (request.ProfilePic != null)
            {
                var newUrl = await _blobStorage.UploadImageAsync(
                    request.ProfilePic, _container, $"user-{user.UserId}");

                await _blobStorage.DeleteImageAsync(user.Profile_Pic, _container);

                user.Profile_Pic = newUrl;
            }

            await _context.SaveChangesAsync();

            return Ok(UserResponseDto.FromEntity(user));
        }
    }
}