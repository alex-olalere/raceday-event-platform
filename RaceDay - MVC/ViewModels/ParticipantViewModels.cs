using System.ComponentModel.DataAnnotations;
using RaceDay.Mvc.Models.Api;

namespace RaceDay.Mvc.ViewModels
{
    // View models for the Participant area

    public class EventFilterViewModel
    {
        [StringLength(100)]
        [Display(Name = "Search")]
        public string? Search { get; set; }

        [Display(Name = "Event type")]
        public string? Type { get; set; }

        [Display(Name = "Location")]
        public int? LocationId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "From")]
        public DateTime? From { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "To")]
        public DateTime? To { get; set; }

        public bool HasFilters =>
            !string.IsNullOrWhiteSpace(Search) || !string.IsNullOrWhiteSpace(Type) ||
            LocationId.HasValue || From.HasValue || To.HasValue;
    }

    public class ParticipantEventsViewModel
    {
        public EventFilterViewModel Filter { get; set; } = new();
        public List<EventModel> Events { get; set; } = new();
        public List<LocationModel> Locations { get; set; } = new();

        // Event id -> my enrolment status (to show "You're entered" on cards)
        public Dictionary<int, string> MyStatuses { get; set; } = new();
    }

    public class EventDetailsViewModel
    {
        public EventModel Event { get; set; } = new();
        public List<CategoryModel> Categories { get; set; } = new();
        public EnrolmentModel? MyEnrolment { get; set; }

        // The category picked on the enrol form
        public int? CategoryId { get; set; }

        public bool CanEnrol => MyEnrolment == null && !Event.HasConcluded && Categories.Count > 0;
    }

    public class MyEnrolmentsViewModel
    {
        public List<EnrolmentModel> Upcoming { get; set; } = new();
        public List<EnrolmentModel> Past { get; set; } = new();
        public int Total => Upcoming.Count + Past.Count;
    }

    public class MyResultsViewModel
    {
        public List<ResultModel> Results { get; set; } = new();

        public int RacesCompleted => Results.Count;
        public int? BestPosition => Results.Count == 0 ? null : Results.Min(r => r.Position);
        public decimal TotalDistance => Results.Sum(r => r.Distance);
    }
}
