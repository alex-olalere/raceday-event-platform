namespace RaceDay.Mvc.Models.Api
{
    // GET /api/events/mine - one row on the organiser dashboard (counts are calculated by the API)
    public class OrganiserEventSummary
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
