using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using RaceDay.Mvc.Models.Api;

namespace RaceDay.Mvc.Services
{
    // References
    // https://learn.microsoft.com/en-us/dotnet/core/extensions/httpclient-factory#typed-clients
    // https://learn.microsoft.com/en-us/dotnet/fundamentals/networking/http/httpclient
    // https://learn.microsoft.com/en-us/aspnet/core/web-api/handle-errors#validation-failure-error-response
    // https://learn.microsoft.com/en-us/dotnet/api/system.net.http.multipartformdatacontent

    // Typed HttpClient that talks to the RaceDay Part 2 API.
    // - attaches the JWT from the session to every request
    // - turns API errors (validation problems, 404, 409 ...) into friendly ApiResult messages
    public class RaceDayApiClient : IRaceDayApiClient
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        private readonly HttpClient _http;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<RaceDayApiClient> _logger;

        public RaceDayApiClient(
            HttpClient http,
            IHttpContextAccessor httpContextAccessor,
            ILogger<RaceDayApiClient> logger)
        {
            _http = http;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        private ISession? Session => _httpContextAccessor.HttpContext?.Session;

        // ---------------- Auth ----------------

        public Task<ApiResult<LoginResponse>> LoginAsync(string email, string password) =>
            SendAsync<LoginResponse>(HttpMethod.Post, "api/auth/login",
                JsonContent.Create(new { email, password }, options: JsonOptions), sendToken: false);

        public Task<ApiResult<UserModel>> RegisterAsync(RegisterRequest request)
        {
            var form = new MultipartFormDataContent();
            AddField(form, "FullName", request.FullName);
            AddField(form, "DateOfBirth", FormatDate(request.DateOfBirth));
            AddField(form, "Role", request.Role);
            AddField(form, "Email", request.Email);
            AddField(form, "Password", request.Password);
            AddField(form, "CellNumber", request.CellNumber);
            AddFile(form, "ProfilePic", request.ProfilePic);

            return SendAsync<UserModel>(HttpMethod.Post, "api/auth/register", form, sendToken: false);
        }

        // ---------------- Users ----------------

        public Task<ApiResult<UserModel>> GetUserAsync(int userId) =>
            SendAsync<UserModel>(HttpMethod.Get, $"api/users/{userId}");

        public Task<ApiResult<UserModel>> UpdateProfileAsync(int userId, UpdateProfileRequest request)
        {
            var form = new MultipartFormDataContent();
            AddField(form, "FullName", request.FullName);
            AddField(form, "DateOfBirth", FormatDate(request.DateOfBirth));
            AddField(form, "Email", request.Email);
            AddField(form, "Password", request.Password);
            AddField(form, "CellNumber", request.CellNumber);
            AddFile(form, "ProfilePic", request.ProfilePic);

            return SendAsync<UserModel>(HttpMethod.Put, $"api/users/{userId}", form);
        }

        // ---------------- Locations ----------------

        public Task<ApiResult<List<LocationModel>>> GetLocationsAsync() =>
            SendAsync<List<LocationModel>>(HttpMethod.Get, "api/locations");

        public Task<ApiResult<LocationModel>> CreateLocationAsync(LocationRequest request) =>
            SendAsync<LocationModel>(HttpMethod.Post, "api/locations", JsonContent.Create(request, options: JsonOptions));

        // ---------------- Events ----------------

        public Task<ApiResult<List<EventModel>>> GetUpcomingEventsAsync(EventFilter filter)
        {
            var query = new List<string>();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query.Add($"search={Uri.EscapeDataString(filter.Search.Trim())}");
            }

            if (!string.IsNullOrWhiteSpace(filter.Type))
            {
                query.Add($"type={Uri.EscapeDataString(filter.Type)}");
            }

            if (filter.LocationId.HasValue)
            {
                query.Add($"locationId={filter.LocationId.Value}");
            }

            if (filter.From.HasValue)
            {
                query.Add($"from={filter.From.Value:yyyy-MM-dd}");
            }

            if (filter.To.HasValue)
            {
                query.Add($"to={filter.To.Value:yyyy-MM-dd}");
            }

            var url = query.Count == 0 ? "api/events" : "api/events?" + string.Join("&", query);

            return SendAsync<List<EventModel>>(HttpMethod.Get, url);
        }

        public Task<ApiResult<EventModel>> GetEventAsync(int eventId) =>
            SendAsync<EventModel>(HttpMethod.Get, $"api/events/{eventId}");

        public Task<ApiResult<List<OrganiserEventSummary>>> GetMyEventsAsync() =>
            SendAsync<List<OrganiserEventSummary>>(HttpMethod.Get, "api/events/mine");

        public Task<ApiResult<EventModel>> CreateEventAsync(EventRequest request) =>
            SendAsync<EventModel>(HttpMethod.Post, "api/events", EventForm(request));

        public Task<ApiResult<EventModel>> UpdateEventAsync(int eventId, EventRequest request) =>
            SendAsync<EventModel>(HttpMethod.Put, $"api/events/{eventId}", EventForm(request));

        public Task<ApiResult> DeleteEventAsync(int eventId) =>
            SendNoContentAsync(HttpMethod.Delete, $"api/events/{eventId}");

        // ---------------- Categories ----------------

        public Task<ApiResult<List<CategoryModel>>> GetCategoriesAsync(int eventId) =>
            SendAsync<List<CategoryModel>>(HttpMethod.Get, $"api/events/{eventId}/categories");

        public Task<ApiResult<CategoryModel>> AddCategoryAsync(int eventId, CategoryRequest request) =>
            SendAsync<CategoryModel>(HttpMethod.Post, $"api/events/{eventId}/categories",
                JsonContent.Create(request, options: JsonOptions));

        public Task<ApiResult<CategoryModel>> UpdateCategoryAsync(int categoryId, CategoryRequest request) =>
            SendAsync<CategoryModel>(HttpMethod.Put, $"api/categories/{categoryId}",
                JsonContent.Create(request, options: JsonOptions));

        public Task<ApiResult> DeleteCategoryAsync(int categoryId) =>
            SendNoContentAsync(HttpMethod.Delete, $"api/categories/{categoryId}");

        // ---------------- Enrolments ----------------

        public Task<ApiResult<EnrolmentModel>> EnrolAsync(int eventId, int categoryId) =>
            SendAsync<EnrolmentModel>(HttpMethod.Post, $"api/events/{eventId}/enrollments",
                JsonContent.Create(new { categoryId }, options: JsonOptions));

        public Task<ApiResult<List<EnrolmentModel>>> GetMyEnrolmentsAsync(int userId) =>
            SendAsync<List<EnrolmentModel>>(HttpMethod.Get, $"api/users/{userId}/enrollments");

        public Task<ApiResult<List<EnrolmentModel>>> GetEventEnrolmentsAsync(int eventId) =>
            SendAsync<List<EnrolmentModel>>(HttpMethod.Get, $"api/events/{eventId}/enrollments");

        public Task<ApiResult<EnrolmentModel>> UpdateEnrolmentStatusAsync(int enrolmentId, string status) =>
            SendAsync<EnrolmentModel>(HttpMethod.Put, $"api/enrollments/{enrolmentId}/status",
                JsonContent.Create(new { status }, options: JsonOptions));

        // ---------------- Results ----------------

        public Task<ApiResult<ResultModel>> CaptureResultAsync(int enrolmentId, ResultRequest request) =>
            SendAsync<ResultModel>(HttpMethod.Post, $"api/enrollments/{enrolmentId}/results",
                JsonContent.Create(request, options: JsonOptions));

        public Task<ApiResult<List<ResultModel>>> GetMyResultsAsync(int userId) =>
            SendAsync<List<ResultModel>>(HttpMethod.Get, $"api/users/{userId}/results");

        public Task<ApiResult<List<ResultModel>>> GetEventResultsAsync(int eventId) =>
            SendAsync<List<ResultModel>>(HttpMethod.Get, $"api/events/{eventId}/results");

        // ---------------- Files (Azure Blob Storage via the API) ----------------

        public async Task<ApiResult<ImageFile>> GetImageAsync(string container, string blobName)
        {
            var url = $"api/files/{Uri.EscapeDataString(container)}/{Uri.EscapeDataString(blobName)}";

            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            AttachToken(request);

            try
            {
                using var response = await _http.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    return new ApiResult<ImageFile> { Success = false, StatusCode = response.StatusCode };
                }

                var bytes = await response.Content.ReadAsByteArrayAsync();
                var contentType = response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream";

                return new ApiResult<ImageFile>
                {
                    Success = true,
                    StatusCode = response.StatusCode,
                    Data = new ImageFile(bytes, contentType)
                };
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                _logger.LogWarning(ex, "Could not load image {Container}/{Blob} from the API", container, blobName);
                return new ApiResult<ImageFile> { Success = false, StatusCode = HttpStatusCode.ServiceUnavailable };
            }
        }

        // ---------------- Helpers ----------------

        private static MultipartFormDataContent EventForm(EventRequest request)
        {
            var form = new MultipartFormDataContent();
            AddField(form, "LocationId", request.LocationId.ToString(CultureInfo.InvariantCulture));
            AddField(form, "Name", request.Name);
            AddField(form, "Description", request.Description);
            AddField(form, "EventDate", request.EventDate.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture));
            AddField(form, "Distance", request.Distance.ToString(CultureInfo.InvariantCulture));
            AddField(form, "EventType", request.EventType);
            AddFile(form, "ImageUrl", request.Banner);
            return form;
        }

        private static void AddField(MultipartFormDataContent form, string name, string? value)
        {
            if (value != null)
            {
                form.Add(new StringContent(value), name);
            }
        }

        private static void AddFile(MultipartFormDataContent form, string name, IFormFile? file)
        {
            if (file == null || file.Length == 0)
            {
                return;
            }

            var content = new StreamContent(file.OpenReadStream());
            content.Headers.ContentType = new MediaTypeHeaderValue(
                string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType);

            form.Add(content, name, Path.GetFileName(file.FileName));
        }

        private static string? FormatDate(DateTime? date) =>
            date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        private void AttachToken(HttpRequestMessage request)
        {
            var token = Session?.GetToken();

            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }

        private async Task<ApiResult> SendNoContentAsync(HttpMethod method, string url) =>
            await SendAsync<NoContent>(method, url);

        private async Task<ApiResult<T>> SendAsync<T>(
            HttpMethod method,
            string url,
            HttpContent? content = null,
            bool sendToken = true)
        {
            using var request = new HttpRequestMessage(method, url) { Content = content };

            if (sendToken)
            {
                AttachToken(request);
            }

            var hadToken = request.Headers.Authorization != null;

            HttpResponseMessage response;

            try
            {
                response = await _http.SendAsync(request);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                _logger.LogError(ex, "RaceDay API call failed: {Method} {Url}", method, url);

                return new ApiResult<T>
                {
                    Success = false,
                    StatusCode = HttpStatusCode.ServiceUnavailable,
                    ErrorMessage = "We can't reach the RaceDay service right now. Please try again in a moment."
                };
            }

            using (response)
            {
                // The stored token was rejected (expired or invalid) - handled globally
                if (response.StatusCode == HttpStatusCode.Unauthorized && hadToken)
                {
                    throw new SessionExpiredException();
                }

                if (!response.IsSuccessStatusCode)
                {
                    return await ReadErrorAsync<T>(response);
                }

                if (typeof(T) == typeof(NoContent) || response.StatusCode == HttpStatusCode.NoContent)
                {
                    return new ApiResult<T> { Success = true, StatusCode = response.StatusCode };
                }

                try
                {
                    var data = await response.Content.ReadFromJsonAsync<T>(JsonOptions);

                    return new ApiResult<T> { Success = true, StatusCode = response.StatusCode, Data = data };
                }
                catch (JsonException ex)
                {
                    _logger.LogError(ex, "Could not read the API response for {Method} {Url}", method, url);

                    return new ApiResult<T>
                    {
                        Success = false,
                        StatusCode = HttpStatusCode.InternalServerError,
                        ErrorMessage = "The RaceDay service sent a response we couldn't read."
                    };
                }
            }
        }

        // Converts an API error body into a friendly message and field errors.
        // Handles ValidationProblemDetails, ProblemDetails, plain JSON strings and empty bodies.
        private async Task<ApiResult<T>> ReadErrorAsync<T>(HttpResponseMessage response)
        {
            var body = await response.Content.ReadAsStringAsync();
            var errors = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
            string? message = null;

            if (!string.IsNullOrWhiteSpace(body))
            {
                try
                {
                    using var document = JsonDocument.Parse(body);
                    var root = document.RootElement;

                    if (root.ValueKind == JsonValueKind.String)
                    {
                        message = root.GetString();
                    }
                    else if (root.ValueKind == JsonValueKind.Object)
                    {
                        if (root.TryGetProperty("errors", out var fieldErrors) &&
                            fieldErrors.ValueKind == JsonValueKind.Object)
                        {
                            foreach (var field in fieldErrors.EnumerateObject())
                            {
                                if (field.Value.ValueKind != JsonValueKind.Array)
                                {
                                    continue;
                                }

                                errors[CleanFieldName(field.Name)] = field.Value
                                    .EnumerateArray()
                                    .Where(m => m.ValueKind == JsonValueKind.String)
                                    .Select(m => m.GetString() ?? string.Empty)
                                    .ToArray();
                            }
                        }

                        if (root.TryGetProperty("detail", out var detail) &&
                            detail.ValueKind == JsonValueKind.String)
                        {
                            message = detail.GetString();
                        }
                    }
                }
                catch (JsonException)
                {
                    // Plain-text error (not JSON) - only show it if it is short and not an HTML page
                    var text = body.Trim();

                    if (text.Length <= 300 && !text.StartsWith('<'))
                    {
                        message = text;
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(message))
            {
                message = errors.Count > 0
                    ? "Please correct the highlighted fields and try again."
                    : FriendlyMessage(response.StatusCode);
            }

            _logger.LogInformation("API returned {Status}: {Message}", (int)response.StatusCode, message);

            return new ApiResult<T>
            {
                Success = false,
                StatusCode = response.StatusCode,
                ErrorMessage = message,
                ValidationErrors = errors
            };
        }

        // "$.categoryId" or "request.Email" -> "CategoryId" / "Email"
        private static string CleanFieldName(string name)
        {
            var cleaned = name.StartsWith("$.") ? name[2..] : name;
            var lastDot = cleaned.LastIndexOf('.');

            if (lastDot >= 0)
            {
                cleaned = cleaned[(lastDot + 1)..];
            }

            return cleaned.Length == 0
                ? cleaned
                : char.ToUpperInvariant(cleaned[0]) + cleaned[1..];
        }

        private static string FriendlyMessage(HttpStatusCode status) => status switch
        {
            HttpStatusCode.BadRequest => "Some of the details entered are not valid. Please check and try again.",
            HttpStatusCode.Unauthorized => "Your email or password is incorrect.",
            HttpStatusCode.Forbidden => "You don't have permission to do that.",
            HttpStatusCode.NotFound => "We couldn't find what you were looking for.",
            HttpStatusCode.Conflict => "That conflicts with existing information.",
            HttpStatusCode.ServiceUnavailable => "The service is temporarily unavailable. Please try again shortly.",
            _ => "Something went wrong on our side. Please try again."
        };
    }
}
