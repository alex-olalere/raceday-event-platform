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

    // Rule: an event uses EITHER Age OR Distance categories (the first category fixes the type)
    [ApiController]
    [Route("api/categories")]
    [Produces("application/json")]
    [Authorize]
    public class CategoriesController : ControllerBase
    {
        private readonly RaceDayDbContext _context;

        public CategoriesController(
            RaceDayDbContext context)
        {
            _context = context;
        }

        [HttpPost("~/api/events/{eventId}/categories")]
        [Authorize(Roles = Roles.Organizer)]
        [ProducesResponseType(typeof(CategoryResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AddCategory(
            int eventId,
            CategoryDto request)
        {
            var ev = await _context.Events
                .Include(e => e.Categories)
                .FirstOrDefaultAsync(e => e.EventId == eventId);

            if (ev == null)
            {
                return NotFound("Event not found.");
            }

            if (ev.UserId != User.GetUserId())
            {
                return Forbid();
            }

            var name = request.CategoryName.Trim();
            var error = CheckRules(ev.Categories, request.CategoryType, name);

            if (error != null)
            {
                return BadRequest(error);
            }

            var category = new Category
            {
                EventId = eventId,
                CategoryType = request.CategoryType,
                CategoryName = name
            };

            _context.Categories.Add(category);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetCategories),
                new { eventId },
                CategoryResponseDto.FromEntity(category));
        }

        [HttpGet("~/api/events/{eventId}/categories")]
        [Authorize(Roles = Roles.All)]
        [ProducesResponseType(typeof(IEnumerable<CategoryResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCategories(int eventId)
        {
            if (!await _context.Events.AnyAsync(e => e.EventId == eventId))
            {
                return NotFound("Event not found.");
            }

            var categories = await _context.Categories
                .Where(c => c.EventId == eventId)
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            return Ok(categories.Select(CategoryResponseDto.FromEntity));
        }

       
        [HttpPut("{categoriesId}")]
        [Authorize(Roles = Roles.Organizer)]
        [ProducesResponseType(typeof(CategoryResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateCategory(
            int categoriesId,
            CategoryDto request)
        {
            var category = await _context.Categories
                .Include(c => c.Event)
                .FirstOrDefaultAsync(c => c.CategoryId == categoriesId);

            if (category == null)
            {
                return NotFound();
            }

            if (category.Event!.UserId != User.GetUserId())
            {
                return Forbid();
            }

            var otherCategories = await _context.Categories
                .Where(c => c.EventId == category.EventId && c.CategoryId != categoriesId)
                .ToListAsync();

            var name = request.CategoryName.Trim();
            var error = CheckRules(otherCategories, request.CategoryType, name);

            if (error != null)
            {
                return BadRequest(error);
            }

            category.CategoryType = request.CategoryType;
            category.CategoryName = name;

            await _context.SaveChangesAsync();

            return Ok(CategoryResponseDto.FromEntity(category));
        }

        [HttpDelete("{categoriesId}")]
        [Authorize(Roles = Roles.Organizer)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCategory(int categoriesId)
        {
            var category = await _context.Categories
                .Include(c => c.Event)
                .FirstOrDefaultAsync(c => c.CategoryId == categoriesId);

            if (category == null)
            {
                return NotFound();
            }

            if (category.Event!.UserId != User.GetUserId())
            {
                return Forbid();
            }

            if (await _context.Enrollments.AnyAsync(e => e.CategoryId == categoriesId))
            {
                return BadRequest("This category has enrollments and cannot be deleted.");
            }

            _context.Categories.Remove(category);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Returns an error message, or null if the category is allowed
        private static string? CheckRules(
            IEnumerable<Category> existing,
            string categoryType,
            string categoryName)
        {
            var list = existing.ToList();

            var otherType = list.FirstOrDefault(c => c.CategoryType != categoryType);

            if (otherType != null)
            {
                return $"This event already uses {otherType.CategoryType} categories. An event cannot mix Age and Distance categories.";
            }

            if (list.Any(c => string.Equals(c.CategoryName, categoryName, StringComparison.OrdinalIgnoreCase)))
            {
                return $"Category '{categoryName}' already exists for this event.";
            }

            return null;
        }
    }
}