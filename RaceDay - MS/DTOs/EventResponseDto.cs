using RaceDay___MS.Model;

namespace RaceDay___MS.DTOs
{
    // References
    // https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation
    // https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations.allowedvaluesattribute
    
    public class EventResponseDto
    {
        public int EventId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime EventDate { get; set; }

        public decimal Distance { get; set; }

        public string EventType { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }

        public int LocationId { get; set; }

        public string LocationName { get; set; } = string.Empty;

        public int OrganiserId { get; set; }

        public string OrganiserName { get; set; } = string.Empty;
        public string? Province { get; set; }

        // Part 3: true once the event date has passed (results can then be captured)
        public bool HasConcluded { get; set; }

        public static EventResponseDto FromEntity(Event ev) => new()
        {
            EventId = ev.EventId,
            Name = ev.Name,
            Description = ev.Description,
            EventDate = ev.EventDate,
            Distance = ev.Distance,
            EventType = ev.EventType,
            ImageUrl = ev.ImageUrl,
            LocationId = ev.LocationId,
            LocationName = ev.Location?.LocationName ?? string.Empty,
            OrganiserId = ev.UserId,
            OrganiserName = ev.Organizer?.FullName ?? string.Empty,
            Province = ev.Location?.Province,
            HasConcluded = ev.EventDate <= DateTime.Now
        };
    }
}
