namespace RaceDay___MS.DTOs
{
    // References
    // https://learn.microsoft.com/en-us/ef/core/querying/

    // Part 3: one row on the organiser dashboard - an event plus its enrolment statistics.
    // The counts are calculated by the API so the MVC app does not repeat any business logic.
    public class OrganiserEventSummaryDto
    {
        public int EventId { get; set; }

        public string Name { get; set; } = string.Empty;

        public DateTime EventDate { get; set; }

        public string EventType { get; set; } = string.Empty;

        public decimal Distance { get; set; }

        public string LocationName { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }

        public int TotalEnrolments { get; set; }

        public int RegisteredCount { get; set; }

        public int CompletedCount { get; set; }

        public int CancelledCount { get; set; }

        public int CategoryCount { get; set; }

        public int ResultsCaptured { get; set; }

        public bool IsUpcoming { get; set; }
    }
}
