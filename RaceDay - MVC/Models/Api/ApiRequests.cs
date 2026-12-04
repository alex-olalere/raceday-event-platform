using Microsoft.AspNetCore.Http;

namespace RaceDay.Mvc.Models.Api
{
    // Request bodies sent to the API. Controllers map their view models onto these
    
    public record RegisterRequest(
        string FullName,
        DateTime? DateOfBirth,
        string Role,
        string Email,
        string Password,
        string? CellNumber,
        IFormFile? ProfilePic);

    public record UpdateProfileRequest(
        string FullName,
        DateTime? DateOfBirth,
        string Email,
        string? Password,
        string CellNumber,
        IFormFile? ProfilePic);

    public record EventRequest(
        int LocationId,
        string Name,
        string? Description,
        DateTime EventDate,
        decimal Distance,
        string EventType,
        IFormFile? Banner);

    public record LocationRequest(
        string LocationName,
        string? Address,
        string? Province,
        string? Coordinates);

    public record CategoryRequest(
        string CategoryType,
        string CategoryName);

    public record ResultRequest(
        string FinishingTime,
        int Position);

    public record EventFilter(
        string? Search,
        string? Type,
        int? LocationId,
        DateTime? From,
        DateTime? To);

    // An image streamed through the API from Azure Blob Storage
    public record ImageFile(byte[] Content, string ContentType);
}
