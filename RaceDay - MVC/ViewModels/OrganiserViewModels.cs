using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using RaceDay.Mvc.Models.Api;

namespace RaceDay.Mvc.ViewModels
{
    // View models for the Organiser area

    public class OrganiserDashboardViewModel
    {
        public string OrganiserName { get; set; } = string.Empty;
        public List<OrganiserEventSummary> Events { get; set; } = new();

        public IEnumerable<OrganiserEventSummary> UpcomingEvents => Events.Where(e => e.IsUpcoming).OrderBy(e => e.EventDate);
        public IEnumerable<OrganiserEventSummary> PastEvents => Events.Where(e => !e.IsUpcoming).OrderByDescending(e => e.EventDate);

        // Display totals for the stat tiles (the per-event counts come from the API)
        public int TotalEvents => Events.Count;
        public int UpcomingCount => Events.Count(e => e.IsUpcoming);
        public int TotalEnrolments => Events.Sum(e => e.TotalEnrolments);
        public int TotalResults => Events.Sum(e => e.ResultsCaptured);
    }

    public class EventFormViewModel
    {
        public int? EventId { get; set; }

        [Required(ErrorMessage = "Enter the event name.")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "The name must be between 3 and 150 characters.")]
        [Display(Name = "Event name")]
        public string Name { get; set; } = string.Empty;

        [StringLength(4000)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Choose the event date and start time.")]
        [Display(Name = "Date and start time")]
        public DateTime? EventDate { get; set; }

        [Required(ErrorMessage = "Enter the distance.")]
        [Range(0.1, 999.99, ErrorMessage = "Distance must be between 0.1 and 999.99 km.")]
        [Display(Name = "Distance (km)")]
        public decimal? Distance { get; set; }

        [Required(ErrorMessage = "Choose the event type.")]
        [Display(Name = "Event type")]
        public string EventType { get; set; } = "Run";

        [Required(ErrorMessage = "Choose a location.")]
        [Display(Name = "Location")]
        public int? LocationId { get; set; }

        [Display(Name = "Banner image")]
        public IFormFile? Banner { get; set; }

        // Shown on the edit page (posted back in a hidden field)
        public string? CurrentImageUrl { get; set; }

        [ValidateNever]
        public List<LocationModel> Locations { get; set; } = new();

        public bool IsEdit => EventId.HasValue;
    }

    public class LocationsPageViewModel
    {
        public List<LocationModel> Locations { get; set; } = new();
        public LocationFormViewModel NewLocation { get; set; } = new();
        public string? ReturnUrl { get; set; }
    }

    public class LocationFormViewModel
    {
        [Required(ErrorMessage = "Enter the venue name.")]
        [StringLength(150, MinimumLength = 2)]
        [Display(Name = "Venue name")]
        public string LocationName { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Address { get; set; }

        [Required(ErrorMessage = "Choose a province.")]
        public string? Province { get; set; }

        [StringLength(50)]
        [RegularExpression(@"^-?\d{1,2}(\.\d+)?,\s?-?\d{1,3}(\.\d+)?$", ErrorMessage = "Use latitude,longitude e.g. -26.2041,28.0473")]
        [Display(Name = "GPS coordinates")]
        public string? Coordinates { get; set; }
    }

    public class CategoriesPageViewModel
    {
        public EventModel Event { get; set; } = new();
        public List<CategoryModel> Categories { get; set; } = new();
        public CategoryFormViewModel NewCategory { get; set; } = new();

        // The category type already used by this event (shown as a hint - the API enforces the rule)
        public string? CurrentType => Categories.FirstOrDefault()?.CategoryType;
    }

    public class CategoryFormViewModel
    {
        public int EventId { get; set; }

        public int? CategoryId { get; set; }

        [Required(ErrorMessage = "Choose Age or Distance.")]
        [Display(Name = "Category type")]
        public string CategoryType { get; set; } = "Distance";

        [Required(ErrorMessage = "Enter a category name.")]
        [StringLength(50, MinimumLength = 1)]
        [Display(Name = "Category name")]
        public string CategoryName { get; set; } = string.Empty;
    }

    public class EnrolmentsPageViewModel
    {
        public EventModel Event { get; set; } = new();
        public List<EnrolmentModel> Enrolments { get; set; } = new();
        public string? CategoryFilter { get; set; }

        public IEnumerable<EnrolmentModel> Filtered =>
            string.IsNullOrEmpty(CategoryFilter)
                ? Enrolments
                : Enrolments.Where(e => e.CategoryName == CategoryFilter);

        public IEnumerable<string> CategoryNames => Enrolments.Select(e => e.CategoryName).Distinct().OrderBy(n => n);

        public int CountByStatus(string status) => Enrolments.Count(e => e.Status == status);
    }

    public class ResultsEntryViewModel
    {
        public int EventId { get; set; }

        // Display only - not posted back
        [ValidateNever]
        public EventModel Event { get; set; } = new();

        public List<ResultRowViewModel> Rows { get; set; } = new();

        [ValidateNever]
        public List<ResultModel> PublishedResults { get; set; } = new();
    }

    public class ResultRowViewModel
    {
        public int EnrollmentId { get; set; }
        public string ParticipantName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;

        [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d:[0-5]\d$", ErrorMessage = "Use hh:mm:ss")]
        [Display(Name = "Finish time")]
        public string? FinishingTime { get; set; }

        [Range(1, 100000, ErrorMessage = "Position must be 1 or more")]
        public int? Position { get; set; }

        // The values already published (so unchanged rows are not re-sent)
        public string? SavedFinishingTime { get; set; }
        public int? SavedPosition { get; set; }
    }
}

