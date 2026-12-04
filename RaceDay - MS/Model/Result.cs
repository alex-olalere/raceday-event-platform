namespace RaceDay___MS.Model
{
    // References
    // Own Part 1 ERD (RaceDay)
    // https://learn.microsoft.com/en-us/ef/core/modeling/
    public class Result
    {
        public int ResultId { get; set; }
        public int EnrollmentId { get; set; }
        public TimeSpan FinishingTime { get; set; }
        public int Position { get; set; }
        public Enrollment? Enrollment { get; set; }
    }
}
