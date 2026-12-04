using RaceDay___MS.Model;

namespace RaceDay___MS.DTOs
{
    // References
    // https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation
    // https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations.allowedvaluesattribute
    public class EnrollmentResponseDto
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

        public static EnrollmentResponseDto FromEntity(Enrollment e) => new()
        {
            EnrollmentId = e.EnrollmentId,
            EventId = e.EventId,
            EventName = e.Event?.Name ?? string.Empty,
            EventDate = e.Event?.EventDate ?? default,
            CategoryId = e.CategoryId,
            CategoryName = e.Category?.CategoryName ?? string.Empty,
            UserId = e.UserId,
            ParticipantName = e.User?.FullName ?? string.Empty,
            ParticipantEmail = e.User?.Email ?? string.Empty,
            EnrollmentDate = e.EnrollmentDate,
            Status = e.Status
        };
    }
}
