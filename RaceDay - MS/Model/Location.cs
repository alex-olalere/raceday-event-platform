namespace RaceDay___MS.Model
{
    // References
    // Own Part 1 ERD (RaceDay)
    // https://learn.microsoft.com/en-us/ef/core/modeling/
    public class Location
    {
        //All the attributes in the Location entity
        public int LocationId { get; set; }
        public string LocationName { get; set; } = string.Empty;
        public string? Address { get; set; } = string.Empty;
        public string Province { get; set; } = string.Empty;
        public string? Coordinates{ get; set; }

        //Creates the relationship between location and event entity
        public ICollection<Event> Events { get; set; } = new List<Event>();
    }
}
