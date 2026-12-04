namespace RaceDay.Mvc.ViewModels
{
    public class EmptyStateViewModel
    {
        public string Icon { get; set; } = "bi-flag-fill";
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? ActionText { get; set; }
        public string? ActionUrl { get; set; }
    }
}
