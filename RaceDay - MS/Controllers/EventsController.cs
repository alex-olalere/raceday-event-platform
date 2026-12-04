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
    [Route("api/events")]
    [Produces("application/json")]
    [Authorize(Roles = Roles.All)]
    public class EventsController : ControllerBase
    {
        private readonly RaceDayDbContext _context;
        private readonly IBlobStorage _blobStorage;
        private readonly string _bannerContainer;

        public EventsController(
            RaceDayDbContext context,
            IBlobStorage blobStorage,
            IConfiguration configuration)
        {
            _context = context;
            _blobStorage = blobStorage;
            _bannerContainer = configuration["BlobStorage:EventBannersContainer"] ?? "event-banners";
        }

        [HttpPost]
        [Authorize(Roles = Roles.Organizer)]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(EventResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> CreateEvent(
            [FromForm] EventDto request)
        {
            if (!await IsValidAsync(request))
            {
                return ValidationProblem(ModelState);
            }

            var ev = new Event
            {
                UserId = User.GetUserId()
            };

            Apply(request, ev);

            if (request.ImageUrl != null)
            {
                ev.ImageUrl = await _blobStorage.UploadImageAsync(
                    request.ImageUrl, _bannerContainer, "event");
            }

            _context.Events.Add(ev);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetEvent),
                new { eventId = ev.EventId },
                EventResponseDto.FromEntity((await LoadEventAsync(ev.EventId))!));
        }
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<EventResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetEvents(
            [FromQuery] string? type,
            [FromQuery] int? locationId,
            [FromQuery] string? search,
            [FromQuery] DateTime? from,
            [FromQuery] DateTime? to)
        {
            var now = DateTime.Now;

            IQueryable<Event> query = _context.Events
                .Include(e => e.Location)
                .Include(e => e.Organizer)
                .Where(e => e.EventDate >= now);

            if (!string.IsNullOrWhiteSpace(type))
            {
                query = query.Where(e => e.EventType == type);
            }

            if (locationId.HasValue)
            {
                query = query.Where(e => e.LocationId == locationId.Value);
            }

            // Part 3: extra filters used by the participant home page
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();

                query = query.Where(e =>
                    e.Name.Contains(term) ||
                    (e.Description != null && e.Description.Contains(term)) ||
                    e.Location!.LocationName.Contains(term));
            }

            if (from.HasValue)
            {
                var start = from.Value.Date;
                query = query.Where(e => e.EventDate >= start);
            }

            if (to.HasValue)
            {
                var end = to.Value.Date.AddDays(1);
                query = query.Where(e => e.EventDate < end);
            }

            var events = await query
                .OrderBy(e => e.EventDate)
                .ToListAsync();

            return Ok(events.Select(EventResponseDto.FromEntity));
        }

        // Part 3: organiser dashboard - every event this organiser created (past and upcoming)
        // with the total number of enrolments per event.
        [HttpGet("mine")]
        [Authorize(Roles = Roles.Organizer)]
        [ProducesResponseType(typeof(IEnumerable<OrganiserEventSummaryDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetMyEvents()
        {
            var userId = User.GetUserId();
            var now = DateTime.Now;

            var events = await _context.Events
                .AsNoTracking()
                .Where(e => e.UserId == userId)
                .OrderBy(e => e.EventDate)
                .Select(e => new OrganiserEventSummaryDto
                {
                    EventId = e.EventId,
                    Name = e.Name,
                    EventDate = e.EventDate,
                    EventType = e.EventType,
                    Distance = e.Distance,
                    ImageUrl = e.ImageUrl,
                    LocationName = e.Location != null ? e.Location.LocationName : string.Empty,
                    TotalEnrolments = e.Enrollments.Count(),
                    RegisteredCount = e.Enrollments.Count(en => en.Status == EnrollmentStatuses.Registered),
                    CompletedCount = e.Enrollments.Count(en => en.Status == EnrollmentStatuses.Completed),
                    CancelledCount = e.Enrollments.Count(en => en.Status == EnrollmentStatuses.Cancelled),
                    CategoryCount = e.Categories.Count(),
                    ResultsCaptured = e.Enrollments.Count(en => en.Result != null),
                    IsUpcoming = e.EventDate >= now
                })
                .ToListAsync();

            return Ok(events);
        }

        [HttpGet("{eventId}")]
        [ProducesResponseType(typeof(EventResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetEvent(int eventId)
        {
            var ev = await LoadEventAsync(eventId);

            if (ev == null)
            {
                return NotFound();
            }

            return Ok(EventResponseDto.FromEntity(ev));
        }

        [HttpPut("{eventId}")]
        [Authorize(Roles = Roles.Organizer)]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(EventResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateEvent(
            int eventId,
            [FromForm] EventDto request)
        {
            var ev = await _context.Events.FindAsync(eventId);

            if (ev == null)
            {
                return NotFound();
            }

            if (ev.UserId != User.GetUserId())
            {
                return Forbid();
            }

            if (!await IsValidAsync(request))
            {
                return ValidationProblem(ModelState);
            }

            Apply(request, ev);

            if (request.ImageUrl != null)
            {
                var newUrl = await _blobStorage.UploadImageAsync(
                    request.ImageUrl, _bannerContainer, $"event-{eventId}");

                await _blobStorage.DeleteImageAsync(ev.ImageUrl, _bannerContainer);

                ev.ImageUrl = newUrl;
            }

            await _context.SaveChangesAsync();

            return Ok(EventResponseDto.FromEntity((await LoadEventAsync(eventId))!));
        }
        [HttpDelete("{eventId}")]
        [Authorize(Roles = Roles.Organizer)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteEvent(int eventId)
        {
            var ev = await _context.Events.FindAsync(eventId);

            if (ev == null)
            {
                return NotFound();
            }

            if (ev.UserId != User.GetUserId())
            {
                return Forbid();
            }

            var enrollments = await _context.Enrollments
                .Include(e => e.Result)
                .Where(e => e.EventId == eventId)
                .ToListAsync();

            _context.Results.RemoveRange(enrollments.Where(e => e.Result != null).Select(e => e.Result!));
            _context.Enrollments.RemoveRange(enrollments);
            _context.Categories.RemoveRange(_context.Categories.Where(c => c.EventId == eventId));
            _context.Events.Remove(ev);

            await _context.SaveChangesAsync();

            await _blobStorage.DeleteImageAsync(ev.ImageUrl, _bannerContainer);

            return NoContent();
        }

        // Methods for  event value validation

        private Task<Event?> LoadEventAsync(int eventId) =>
            _context.Events
                .AsNoTracking()
                .Include(e => e.Location)
                .Include(e => e.Organizer)
                .FirstOrDefaultAsync(e => e.EventId == eventId);

        // Validates event data before creating/updating the event
        private async Task<bool> IsValidAsync(EventDto request)
        {
            if (!await _context.Locations.AnyAsync(l => l.LocationId == request.LocationId))
            {
                ModelState.AddModelError(nameof(request.LocationId), "Location does not exist.");
            }

            if (request.EventDate <= DateTime.Now)
            {
                ModelState.AddModelError(nameof(request.EventDate), "Event date must be in the future.");
            }

            return ModelState.IsValid;
        }

        private static void Apply(EventDto request, Event ev)
        {
            ev.LocationId = request.LocationId;
            ev.Name = request.Name.Trim();
            ev.Description = request.Description;
            ev.EventDate = request.EventDate!.Value;
            ev.Distance = request.Distance!.Value;
            ev.EventType = request.EventType;
        }
    }
}
