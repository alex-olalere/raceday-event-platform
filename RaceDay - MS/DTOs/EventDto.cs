using RaceDay___MS.Validation;
using System.ComponentModel.DataAnnotations;

namespace RaceDay___MS.DTOs
{
    // References
    // https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation
    // https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations.allowedvaluesattribute
    public class EventDto
    {
        [Required, Range(1, int.MaxValue)]
        public int LocationId { get; set; }

        
        [Required, StringLength(150, MinimumLength = 3)]
        public string Name { get; set; } = string.Empty;

        
        [StringLength(4000)]
        public string? Description { get; set; }

        
        [Required]
        public DateTime? EventDate { get; set; }

        
        [Required, Range(0.1, 999.99)]
        public decimal? Distance { get; set; }

        
        [Required]
        [AllowedValues("Run", "Walk", "Cycle",
            ErrorMessage = "EventType must be Run, Walk or Cycle.")]
        public string EventType { get; set; } = string.Empty;

        [ImageFile]
        public IFormFile? ImageUrl { get; set; }
    }
}
