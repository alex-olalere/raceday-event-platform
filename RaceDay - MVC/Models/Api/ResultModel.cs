namespace RaceDay.Mvc.Models.Api
{
    // Result JSON returned by /api/users/{userId}/results and /api/events/{eventId}/results
    public class ResultModel
    {
        public int ResultId { get; set; }
        public int EnrollmentId { get; set; }
        public int EventId { get; set; }
        public string EventName { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string ParticipantName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string FinishingTime { get; set; } = string.Empty;
        public int Position { get; set; }
        public DateTime EventDate { get; set; }
        public string EventType { get; set; } = string.Empty;
        public decimal Distance { get; set; }
        public int TotalFinishers { get; set; }
    }
}
