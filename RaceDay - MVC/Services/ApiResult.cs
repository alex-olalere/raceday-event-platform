using System.Net;

namespace RaceDay.Mvc.Services
{
    // The outcome of a call to the RaceDay API.
    // Controllers check Success and show ErrorMessage / ValidationErrors to the user
    public class ApiResult
    {
        public bool Success { get; init; }

        public HttpStatusCode StatusCode { get; init; }

        public string? ErrorMessage { get; init; }
        public IReadOnlyDictionary<string, string[]> ValidationErrors { get; init; } =
            new Dictionary<string, string[]>();

        public bool IsNotFound => StatusCode == HttpStatusCode.NotFound;
        public bool IsForbidden => StatusCode == HttpStatusCode.Forbidden;
    }

    public class ApiResult<T> : ApiResult
    {
        public T? Data { get; init; }
    }
    public sealed class NoContent
    {
    }
}
