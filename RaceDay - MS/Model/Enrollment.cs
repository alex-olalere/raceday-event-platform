using static RaceDay___MS.Model.RaceDayConstant;

namespace RaceDay___MS.Model
{
    // References
    // Own Part 1 ERD (RaceDay)
    // https://learn.microsoft.com/en-us/ef/core/modeling/
    public class Enrollment
    {
        public int EnrollmentId { get; set; }
        public int CategoryId { get; set; }
        public int UserId { get; set; }
        public int EventId { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public string Status { get; set; } = EnrollmentStatuses.Registered;
        public Category? Category { get; set; }
        public User? User { get; set; }
        public Event? Event { get; set; }
        public Result? Result { get; set; }
    }
}
