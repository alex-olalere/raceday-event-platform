using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RaceDay___MS.Data;
using RaceDay___MS.DTOs;
using RaceDay___MS.Model;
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
    [Route("api/enrollments")]
    [Produces("application/json")]
    [Authorize]
    public class EnrollmentsController : ControllerBase
    {
        private readonly RaceDayDbContext _context;

        public EnrollmentsController(
            RaceDayDbContext context)
        {
            _context = context;
        }

        [HttpPost("~/api/events/{eventId}/enrollments")]
        [Authorize(Roles = Roles.Participant)]
        [ProducesResponseType(typeof(EnrollmentResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Enrol(
            int eventId,
            EnrollDto request)
        {
            var ev = await _context.Events.FindAsync(eventId);

            if (ev == null)
            {
                return NotFound("Event not found.");
            }

            if (!await _context.Categories.AnyAsync(
                    c => c.CategoryId == request.CategoryId && c.EventId == eventId))
            {
                return NotFound("Category not found for this event.");
            }

            if (ev.EventDate < DateTime.Now)
            {
                return BadRequest("This event has already taken place.");
            }

            var userId = User.GetUserId();

            if (await _context.Enrollments.AnyAsync(
                    e => e.UserId == userId && e.EventId == eventId))
            {
                return Conflict("You are already enrolled in this event.");
            }

            var enrollment = new Enrollment
            {
                UserId = userId,
                EventId = eventId,
                CategoryId = request.CategoryId,
                EnrollmentDate = request.EnrollmentDate ?? DateTime.Now,
                Status = EnrollmentStatuses.Registered
            };

            _context.Enrollments.Add(enrollment);

            await _context.SaveChangesAsync();

            var created = await WithDetails()
                .FirstAsync(e => e.EnrollmentId == enrollment.EnrollmentId);

            return Created(
                $"/api/users/{userId}/enrollments",
                EnrollmentResponseDto.FromEntity(created));
        }
        [HttpGet("~/api/users/{userId}/enrollments")]
        [Authorize(Roles = Roles.Participant)]
        [ProducesResponseType(typeof(IEnumerable<EnrollmentResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetMyEnrollments(int userId)
        {
            if (userId != User.GetUserId())
            {
                return Forbid();
            }

            var enrollments = await WithDetails()
                .Where(e => e.UserId == userId)
                .OrderBy(e => e.Event!.EventDate)
                .ToListAsync();

            return Ok(enrollments.Select(EnrollmentResponseDto.FromEntity));
        }

        [HttpGet("~/api/events/{eventId}/enrollments")]
        [Authorize(Roles = Roles.Organizer)]
        [ProducesResponseType(typeof(IEnumerable<EnrollmentResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetEventEnrollments(int eventId)
        {
            var ev = await _context.Events.FindAsync(eventId);

            if (ev == null)
            {
                return NotFound("Event not found.");
            }

            if (ev.UserId != User.GetUserId())
            {
                return Forbid();
            }

            var enrollments = await WithDetails()
                .Where(e => e.EventId == eventId)
                .OrderBy(e => e.Category!.CategoryName)
                .ThenBy(e => e.User!.FullName)
                .ToListAsync();

            return Ok(enrollments.Select(EnrollmentResponseDto.FromEntity));
        }

        [HttpPut("{enrollmentsId}/status")]
        [Authorize(Roles = Roles.Organizer)]
        [ProducesResponseType(typeof(EnrollmentResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateStatus(
            int enrollmentsId,
            UpdateEnrollmentStatusDto request)
        {
            var enrollment = await _context.Enrollments
                .Include(e => e.Event)
                .FirstOrDefaultAsync(e => e.EnrollmentId == enrollmentsId);

            if (enrollment == null)
            {
                return NotFound();
            }

            if (enrollment.Event!.UserId != User.GetUserId())
            {
                return Forbid();
            }

            enrollment.Status = request.Status;

            await _context.SaveChangesAsync();

            var updated = await WithDetails()
                .FirstAsync(e => e.EnrollmentId == enrollmentsId);

            return Ok(EnrollmentResponseDto.FromEntity(updated));
        }

        private IQueryable<Enrollment> WithDetails() =>
            _context.Enrollments
                .AsNoTracking()
                .Include(e => e.Event)
                .Include(e => e.Category)
                .Include(e => e.User);
    }
}