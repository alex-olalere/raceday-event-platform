using System.Globalization;
using Microsoft.AspNetCore.Mvc.Rendering;
using RaceDay.Mvc.Models.Api;

namespace RaceDay.Mvc.Helpers
{
    // Small presentation helpers used by the Razor views so every page formats
    // dates, distances, statuses and images in exactly the same way.
    public static class UiHelpers
    {
        private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

        public static string RoleDisplayName(string? role) =>
            role == RaceDayValues.Roles.Organiser ? "Organiser" : role ?? string.Empty;

        // Colour coding for enrolment statuses (green = registered/confirmed, blue = completed, red = cancelled)
        public static string StatusCss(string? status) => status switch
        {
            RaceDayValues.EnrolmentStatuses.Registered => "rd-status rd-status--registered",
            RaceDayValues.EnrolmentStatuses.Completed => "rd-status rd-status--completed",
            RaceDayValues.EnrolmentStatuses.Cancelled => "rd-status rd-status--cancelled",
            _ => "rd-status rd-status--pending"
        };

        public static string StatusIcon(string? status) => status switch
        {
            RaceDayValues.EnrolmentStatuses.Registered => "bi-check-circle-fill",
            RaceDayValues.EnrolmentStatuses.Completed => "bi-flag-fill",
            RaceDayValues.EnrolmentStatuses.Cancelled => "bi-x-circle-fill",
            _ => "bi-hourglass-split"
        };

        public static string EventTypeIcon(string? eventType) => eventType switch
        {
            "Walk" => "bi-person-walking",
            "Cycle" => "bi-bicycle",
            _ => "bi-lightning-charge-fill"
        };

        public static string Distance(decimal km) => km.ToString("0.##", Culture) + " km";

        public static string LongDate(DateTime date) => date.ToString("ddd, dd MMM yyyy", Culture);

        public static string ShortDate(DateTime date) => date.ToString("dd MMM yyyy", Culture);

        public static string Time(DateTime date) => date.ToString("HH:mm", Culture);

        public static string Day(DateTime date) => date.ToString("dd", Culture);

        public static string Month(DateTime date) => date.ToString("MMM", Culture).ToUpperInvariant();

        
        public static string Ordinal(int number)
        {
            var lastTwo = number % 100;

            if (lastTwo is >= 11 and <= 13)
            {
                return number + "th";
            }

            return (number % 10) switch
            {
                1 => number + "st",
                2 => number + "nd",
                3 => number + "rd",
                _ => number + "th"
            };
        }

        
        public static string? ImageUrl(string? blobUrl)
        {
            if (string.IsNullOrWhiteSpace(blobUrl) ||
                !Uri.TryCreate(blobUrl, UriKind.Absolute, out var uri))
            {
                return null;
            }

            var segments = uri.AbsolutePath.Trim('/').Split('/', StringSplitOptions.RemoveEmptyEntries);

            if (segments.Length < 2)
            {
                return null;
            }

            var container = Uri.UnescapeDataString(segments[^2]);
            var blob = Uri.UnescapeDataString(segments[^1]);

            return $"/media/{Uri.EscapeDataString(container)}/{Uri.EscapeDataString(blob)}";
        }

        // Highlights the current section in the navigation menu
        public static string ActiveClass(this IHtmlHelper html, string area, params string[] controllers)
        {
            var routeValues = html.ViewContext.RouteData.Values;
            var currentArea = routeValues["area"]?.ToString() ?? string.Empty;
            var currentController = routeValues["controller"]?.ToString() ?? string.Empty;

            var isActive = string.Equals(currentArea, area, StringComparison.OrdinalIgnoreCase) &&
                           controllers.Any(c => string.Equals(c, currentController, StringComparison.OrdinalIgnoreCase));

            return isActive ? "active" : string.Empty;
        }
    }
}
