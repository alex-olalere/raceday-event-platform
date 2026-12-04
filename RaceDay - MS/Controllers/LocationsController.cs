using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RaceDay___MS.Data;
using RaceDay___MS.DTOs;
using RaceDay___MS.Model;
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
    [Route("api/locations")]
    [Produces("application/json")]
    // Part 3: any logged-in user can read locations (participants filter events by location);
    // only organisers can create them.
    [Authorize(Roles = Roles.All)]
    public class LocationsController : ControllerBase
    {
        private readonly RaceDayDbContext _context;

        public LocationsController(
            RaceDayDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        [Authorize(Roles = Roles.Organizer)]
        [ProducesResponseType(typeof(LocationResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> CreateLocation(
            LocationDto request)
        {
            var location = new Location
            {
                LocationName = request.LocationName.Trim(),
                Address = request.Address.Trim(),
                Province = request.Province.Trim(),
                Coordinates = request.Coordinates?.Replace(" ", string.Empty)
            };

            _context.Locations.Add(location);

            await _context.SaveChangesAsync();

            return Created(
                $"/api/locations/{location.LocationId}",
                LocationResponseDto.FromEntity(location));
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<LocationResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetLocations()
        {
            var locations = await _context.Locations
                .OrderBy(l => l.LocationName)
                .ToListAsync();

            return Ok(locations.Select(LocationResponseDto.FromEntity));
        }
    }
}