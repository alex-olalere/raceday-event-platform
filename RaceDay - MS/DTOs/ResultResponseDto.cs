using RaceDay___MS.Model;

namespace RaceDay___MS.DTOs
{
    public class ResultResponseDto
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
        // Part 3: extra details for the participant's "My Results" page
        public DateTime EventDate { get; set; }
        public string EventType { get; set; } = string.Empty;
        public decimal Distance { get; set; }

        // Total number of results captured for the event (e.g. 47th out of 312 finishers)
        public int TotalFinishers { get; set; }

        public static ResultResponseDto FromEntity(Result r) => new()
        {
            ResultId = r.ResultId,
            EnrollmentId = r.EnrollmentId,
            EventId = r.Enrollment?.EventId ?? 0,
            EventName = r.Enrollment?.Event?.Name ?? string.Empty,
            UserId = r.Enrollment?.UserId ?? 0,
            ParticipantName = r.Enrollment?.User?.FullName ?? string.Empty,
            CategoryName = r.Enrollment?.Category?.CategoryName ?? string.Empty,
            FinishingTime = r.FinishingTime.ToString(@"hh\:mm\:ss"),
            Position = r.Position,
            EventDate = r.Enrollment?.Event?.EventDate ?? default,
            EventType = r.Enrollment?.Event?.EventType ?? string.Empty,
            Distance = r.Enrollment?.Event?.Distance ?? 0
        };
    }
}
