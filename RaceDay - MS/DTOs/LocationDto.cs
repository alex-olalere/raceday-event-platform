using System.ComponentModel.DataAnnotations;

namespace RaceDay___MS.DTOs
{
    // References
    // https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation
    // https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations.allowedvaluesattribute
    
    public class LocationDto
    {
        [Required, StringLength(150, MinimumLength = 2)]
        public string LocationName { get; set; } = string.Empty;

       
        [StringLength(200)]
        public string? Address { get; set; } = string.Empty;


        [StringLength(100)]
        public string? Province { get; set; } = string.Empty;

        [StringLength(50)]
        [RegularExpression(@"^-?\d{1,2}(\.\d+)?,\s?-?\d{1,3}(\.\d+)?$",
            ErrorMessage = "Coordinates must be in the form latitude,longitude.")]
        public string? Coordinates { get; set; }
    }
}
