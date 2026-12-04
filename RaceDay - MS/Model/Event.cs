using static RaceDay___MS.Model.RaceDayConstant;

namespace RaceDay___MS.Model
{
    // References
    // Own Part 1 ERD (RaceDay)
    // https://learn.microsoft.com/en-us/ef/core/modeling/
    public class Event
    {
        
        public int EventId { get; set; }
        public int LocationId { get; set; }

        //The organiser
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime EventDate { get; set; }
        public decimal Distance { get; set; }
        public string EventType { get; set; } = EventTypes.Run;
        public string? ImageUrl { get; set; }

        //References the foreign key relationship
        public  Location? Location { get; set; }
        public User? Organizer { get; set; }

        public ICollection<Category> Categories { get; set; } = new List<Category>();
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    }
}
