using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RaceDay___MS.Data;
using RaceDay___MS.DTOs;
using RaceDay___MS.Model;
using RaceDay___MS.Services;
using System.Globalization;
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
    [Route("api/results")]
    [Produces("application/json")]
    [Authorize]
    public class ResultsController : ControllerBase
    {
        private readonly RaceDayDbContext _context;

        public ResultsController(
            RaceDayDbContext context)
        {
            _context = context;
        }
        [HttpPost("~/api/enrollments/{enrollmentId}/results")]
        [Authorize(Roles = Roles.Organizer)]
        [ProducesResponseType(typeof(ResultResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ResultResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CaptureResult(
            int enrollmentId,
            ResultDto request)
        {
            var enrollment = await _context.Enrollments
                .Include(e => e.Event)
                .Include(e => e.Result)
                .FirstOrDefaultAsync(e => e.EnrollmentId == enrollmentId);

            if (enrollment == null)
            {
                return NotFound();
            }

            if (enrollment.Event!.UserId != User.GetUserId())
            {
                return Forbid();
            }

            if (enrollment.Status == EnrollmentStatuses.Cancelled)
            {
                return BadRequest("Cannot capture a result for a cancelled enrollment.");
            }

            // Part 3: results are only captured once the event has concluded
            if (enrollment.Event!.EventDate > DateTime.Now)
            {
                return BadRequest("Results can only be captured after the event has taken place.");
            }

            var finishingTime = TimeSpan.ParseExact(
                request.FinishingTime, @"hh\:mm\:ss", CultureInfo.InvariantCulture);

            var positionTaken = await _context.Results.AnyAsync(r =>
                r.Position == request.Position &&
                r.Enrollment!.EventId == enrollment.EventId &&
                r.EnrollmentId != enrollmentId);

            if (positionTaken)
            {
                return BadRequest($"Position {request.Position} has already been assigned in this event.");
            }

            var isNew = enrollment.Result == null;

            if (isNew)
            {
                enrollment.Result = new Result
                {
                    EnrollmentId = enrollmentId,
                    FinishingTime = finishingTime,
                    Position = request.Position
                };
            }
            else
            {
                enrollment.Result!.FinishingTime = finishingTime;
                enrollment.Result.Position = request.Position;
            }

            enrollment.Status = EnrollmentStatuses.Completed;

            await _context.SaveChangesAsync();

            var saved = ResultResponseDto.FromEntity(
                await WithDetails().FirstAsync(r => r.EnrollmentId == enrollmentId));

            return isNew
                ? Created($"/api/users/{enrollment.UserId}/results", saved)
                : Ok(saved);
        }


        [HttpGet("~/api/users/{userId}/results")]
        [Authorize(Roles = Roles.Participant)]
        [ProducesResponseType(typeof(IEnumerable<ResultResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetMyResults(int userId)
        {
            if (userId != User.GetUserId())
            {
                return Forbid();
            }

            var results = await WithDetails()
                .Where(r => r.Enrollment!.UserId == userId)
                .ToListAsync();

            var dtos = results
                .Select(ResultResponseDto.FromEntity)
                .OrderByDescending(r => r.EventDate)
                .ToList();

            await AddFinisherTotalsAsync(dtos);

            return Ok(dtos);
        }

        // Part 3: all results captured for one event (used by the organiser results-entry page)
        [HttpGet("~/api/events/{eventId}/results")]
        [Authorize(Roles = Roles.Organizer)]
        [ProducesResponseType(typeof(IEnumerable<ResultResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetEventResults(int eventId)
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

            var results = await WithDetails()
                .Where(r => r.Enrollment!.EventId == eventId)
                .OrderBy(r => r.Position)
                .ToListAsync();

            var dtos = results.Select(ResultResponseDto.FromEntity).ToList();

            await AddFinisherTotalsAsync(dtos);

            return Ok(dtos);
        }

        // Fills in TotalFinishers (number of results captured per event) for each result
        private async Task AddFinisherTotalsAsync(List<ResultResponseDto> results)
        {
            var eventIds = results.Select(r => r.EventId).Distinct().ToList();

            // Grouped on the Enrollment table's EventId column so it translates to a simple GROUP BY
            var totals = await _context.Enrollments
                .Where(e => eventIds.Contains(e.EventId) && e.Result != null)
                .GroupBy(e => e.EventId)
                .Select(g => new { EventId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.EventId, x => x.Count);

            foreach (var result in results)
            {
                result.TotalFinishers = totals.GetValueOrDefault(result.EventId);
            }
        }

        private IQueryable<Result> WithDetails() =>
            _context.Results
                .AsNoTracking()
                .Include(r => r.Enrollment).ThenInclude(e => e!.Event)
                .Include(r => r.Enrollment).ThenInclude(e => e!.User)
                .Include(r => r.Enrollment).ThenInclude(e => e!.Category);
    }
}
