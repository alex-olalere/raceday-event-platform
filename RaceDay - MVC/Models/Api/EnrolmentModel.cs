namespace RaceDay.Mvc.Models.Api
{
    // Enrolment JSON returned by /api/events/{eventId}/enrollments and /api/users/{userId}/enrollments
    public class EnrolmentModel
    {
        public int EnrollmentId { get; set; }
        public int EventId { get; set; }
        public string EventName { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string ParticipantName { get; set; } = string.Empty;
        public string ParticipantEmail { get; set; } = string.Empty;
        public DateTime EnrollmentDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
