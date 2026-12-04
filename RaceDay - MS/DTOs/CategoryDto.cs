using System.ComponentModel.DataAnnotations;

namespace RaceDay___MS.DTOs
{
    // References
    // https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation
    // https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations.allowedvaluesattribute
    public class CategoryDto
    {
        
        [Required]
        [AllowedValues("Age", "Distance",
            ErrorMessage = "CategoryType must be Age or Distance.")]
        public string CategoryType { get; set; } = string.Empty;

        /// e.g. "Under 20", "Senior", "10km", "21km"
        [Required, StringLength(50, MinimumLength = 1)]
        public string CategoryName { get; set; } = string.Empty;
    }
}
