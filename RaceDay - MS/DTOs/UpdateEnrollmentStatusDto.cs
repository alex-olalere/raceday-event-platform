using System.ComponentModel.DataAnnotations;

namespace RaceDay___MS.DTOs
{
    public class UpdateEnrollmentStatusDto
    {
        [Required]
        [AllowedValues("Registered", "Cancelled", "Completed",
        ErrorMessage = "Status must be Registered, Cancelled or Completed.")]
        public string Status { get; set; } = string.Empty;
    }
}
