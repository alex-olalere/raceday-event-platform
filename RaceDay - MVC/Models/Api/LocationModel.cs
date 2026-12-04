namespace RaceDay.Mvc.Models.Api
{
    // GET/POST /api/locations
    public class LocationModel
    {
        public int LocationId { get; set; }
        public string LocationName { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? Province { get; set; }
        public string? Coordinates { get; set; }
    }
}
