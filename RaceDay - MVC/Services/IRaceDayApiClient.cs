using RaceDay.Mvc.Models.Api;

namespace RaceDay.Mvc.Services
{
    // Every operation the MVC app performs goes through one of these API calls.
    
    public interface IRaceDayApiClient
    {
        // Auth
        Task<ApiResult<LoginResponse>> LoginAsync(string email, string password);
        Task<ApiResult<UserModel>> RegisterAsync(RegisterRequest request);

        // Users / profile
        Task<ApiResult<UserModel>> GetUserAsync(int userId);
        Task<ApiResult<UserModel>> UpdateProfileAsync(int userId, UpdateProfileRequest request);

        // Locations
        Task<ApiResult<List<LocationModel>>> GetLocationsAsync();
        Task<ApiResult<LocationModel>> CreateLocationAsync(LocationRequest request);

        // Events
        Task<ApiResult<List<EventModel>>> GetUpcomingEventsAsync(EventFilter filter);
        Task<ApiResult<EventModel>> GetEventAsync(int eventId);
        Task<ApiResult<List<OrganiserEventSummary>>> GetMyEventsAsync();
        Task<ApiResult<EventModel>> CreateEventAsync(EventRequest request);
        Task<ApiResult<EventModel>> UpdateEventAsync(int eventId, EventRequest request);
        Task<ApiResult> DeleteEventAsync(int eventId);

        // Categories
        Task<ApiResult<List<CategoryModel>>> GetCategoriesAsync(int eventId);
        Task<ApiResult<CategoryModel>> AddCategoryAsync(int eventId, CategoryRequest request);
        Task<ApiResult<CategoryModel>> UpdateCategoryAsync(int categoryId, CategoryRequest request);
        Task<ApiResult> DeleteCategoryAsync(int categoryId);

        // Enrolments
        Task<ApiResult<EnrolmentModel>> EnrolAsync(int eventId, int categoryId);
        Task<ApiResult<List<EnrolmentModel>>> GetMyEnrolmentsAsync(int userId);
        Task<ApiResult<List<EnrolmentModel>>> GetEventEnrolmentsAsync(int eventId);
        Task<ApiResult<EnrolmentModel>> UpdateEnrolmentStatusAsync(int enrolmentId, string status);

        // Results
        Task<ApiResult<ResultModel>> CaptureResultAsync(int enrolmentId, ResultRequest request);
        Task<ApiResult<List<ResultModel>>> GetMyResultsAsync(int userId);
        Task<ApiResult<List<ResultModel>>> GetEventResultsAsync(int eventId);

        // Files (images stored in Azure Blob Storage, streamed through the API)
        Task<ApiResult<ImageFile>> GetImageAsync(string container, string blobName);
    }
}
