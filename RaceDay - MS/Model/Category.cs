using static RaceDay___MS.Model.RaceDayConstant;

namespace RaceDay___MS.Model
{
    // References
    // Own Part 1 ERD (RaceDay)
    // https://learn.microsoft.com/en-us/ef/core/modeling/
    public class Category
    {
        public int CategoryId { get; set; }
        public int EventId { get; set; }
        public string CategoryType { get; set; } = CategoryTypes.Distance;
        public string CategoryName { get; set; } = string.Empty;
        public Event? Event { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();


    }
}
