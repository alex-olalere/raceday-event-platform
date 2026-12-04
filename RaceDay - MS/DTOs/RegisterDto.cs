using RaceDay___MS.Validation;
using System.ComponentModel.DataAnnotations;

namespace RaceDay___MS.DTOs
{
    public class RegisterDto
    {
     
        [Required, StringLength(100, MinimumLength = 2)]
        public string FullName { get; set; } = string.Empty;

        public DateTime? DateOfBirth { get; set; }

        /// "Organizer" or "Participant". 
        [Required]
        [AllowedValues("Organizer", "Participant",
            ErrorMessage = "Role must be either Organizer or Participant.")]
        public string Role { get; set; } = string.Empty;

        /// Unique email address
        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(100, MinimumLength = 8)]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).+$",
            ErrorMessage = "Password must contain at least one letter and one number.")]
        public string Password { get; set; } = string.Empty;

        /// Optional cell number, e.g. "0821234567".</summary>
        [Phone, StringLength(20)]
        public string? CellNumber { get; set; }

        [ImageFile]
        public IFormFile? ProfilePic { get; set; }
    }
}
