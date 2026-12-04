using System.ComponentModel.DataAnnotations;

namespace RaceDay___MS.DTOs
{
    // References
    // https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation
    // https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations.allowedvaluesattribute
    public class EnrollDto
    {
        [Required, Range(1, int.MaxValue)]
        public int CategoryId { get; set; }

        public DateTime? EnrollmentDate { get; set; }

        [RegularExpression("^Registered$",
            ErrorMessage = "A new enrollment's status can only be Registered.")]
        public string? Status { get; set; }

    }
}
