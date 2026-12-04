using System.ComponentModel.DataAnnotations;

namespace RaceDay___MS.DTOs
{
    public class ResultDto
    {
        [Required]
        [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d:[0-5]\d$",
        ErrorMessage = "Finishing time must be in the format hh:mm:ss.")]
        public string FinishingTime { get; set; } = string.Empty;

        [Required, Range(1, 100000)]
        public int Position { get; set; }
    }
}
