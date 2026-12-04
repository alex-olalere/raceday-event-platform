using RaceDay___MS.Model;

namespace RaceDay___MS.DTOs
{
    public class LocationResponseDto
    {
        public int LocationId { get; set; }

        public string LocationName { get; set; } = string.Empty;

        public string? Address { get; set; }

        public string? Province { get; set; }

        public string? Coordinates { get; set; }

        public static LocationResponseDto FromEntity(Location location) => new()
        {
            LocationId = location.LocationId,
            LocationName = location.LocationName,
            Address = location.Address,
            Province = location.Province,
            Coordinates = location.Coordinates
        };
    }
}
