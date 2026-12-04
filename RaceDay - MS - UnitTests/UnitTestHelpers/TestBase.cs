using Microsoft.Extensions.DependencyInjection;
using RaceDay___MS.Data;
using RaceDay___MS.DTOs;
using RaceDay___MS___UnitTests.UnitTestHelpers;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace RaceDay___MS___UnitTests.TestHelpers
{
    // References
    // https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests
    // https://learn.microsoft.com/en-us/ef/core/testing/
    // https://xunit.net/
   
    public abstract class TestBase : IDisposable
    {
        protected const string Password = "Passw0rd!";

        protected RaceDayFactory Factory { get; } = new();

        // Remembers which user id each logged-in client belongs to (for the /api/users/{userId} routes)
        private readonly Dictionary<HttpClient, int> _userIds = new();

        protected int UserIdOf(HttpClient client) => _userIds[client];

        protected HttpClient CreateClient() => Factory.CreateClient();

        protected static string UniqueEmail(string prefix) =>
            $"{prefix}-{Guid.NewGuid():N}@test.co.za";

        // Builds a multipart/form-data body (register, update profile, create/update event use forms)
        protected static MultipartFormDataContent Form(Dictionary<string, string> fields)
        {
            var form = new MultipartFormDataContent();

            foreach (var field in fields)
            {
                form.Add(new StringContent(field.Value), field.Key);
            }

            return form;
        }

        protected static Task<HttpResponseMessage> RegisterAsync(
            HttpClient client, string role, string email, string password = Password) =>
            client.PostAsync("/api/auth/register", Form(new()
            {
                ["FullName"] = $"Test {role}",
                ["DateOfBirth"] = "1995-05-20",
                ["Role"] = role,
                ["Email"] = email,
                ["Password"] = password,
                ["CellNumber"] = "0821234567"
            }));

        protected static Task<HttpResponseMessage> LoginAsync(
            HttpClient client, string email, string password = Password) =>
            client.PostAsJsonAsync("/api/auth/login", new { email, password });

        // Registers a user, logs in and returns a client that sends the JWT on every request
        protected async Task<HttpClient> CreateLoggedInClientAsync(string role)
        {
            var client = CreateClient();
            var email = UniqueEmail(role.ToLowerInvariant());

            (await RegisterAsync(client, role, email)).EnsureSuccessStatusCode();

            var login = await LoginAsync(client, email);
            login.EnsureSuccessStatusCode();

            var loginData = (await login.Content.ReadFromJsonAsync<LoginResponseDto>())!;
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", loginData.Token);
            _userIds[client] = loginData.UserId;

            return client;
        }

        protected Task<HttpClient> CreateOrganiserAsync() => CreateLoggedInClientAsync("Organizer");

        protected Task<HttpClient> CreateParticipantAsync() => CreateLoggedInClientAsync("Participant");

        protected static async Task<int> CreateLocationAsync(HttpClient organiser)
        {
            var response = await organiser.PostAsJsonAsync("/api/locations", new
            {
                locationName = "Test Park",
                address = "1 Test Road, Johannesburg",
                province = "Gauteng",
                coordinates = "-26.1697,28.0407"
            });
            response.EnsureSuccessStatusCode();
            return (await response.Content.ReadFromJsonAsync<LocationResponseDto>())!.LocationId;
        }

        // Event data as a form (no banner image)
        protected static MultipartFormDataContent EventForm(
            int locationId, string name = "Test 10km Run", int daysFromNow = 30, string eventType = "Run") =>
            Form(new()
            {
                ["LocationId"] = locationId.ToString(),
                ["Name"] = name,
                ["Description"] = "Created by an automated test.",
                ["EventDate"] = DateTime.Now.AddDays(daysFromNow).ToString("s"),
                ["Distance"] = "10",
                ["EventType"] = eventType
            });

        protected static async Task<EventResponseDto> CreateEventAsync(HttpClient organiser, string name = "Test 10km Run")
        {
            var locationId = await CreateLocationAsync(organiser);
            var response = await organiser.PostAsync("/api/events", EventForm(locationId, name));
            response.EnsureSuccessStatusCode();
            return (await response.Content.ReadFromJsonAsync<EventResponseDto>())!;
        }

        protected static async Task<CategoryResponseDto> CreateCategoryAsync(
            HttpClient organiser, int eventId, string type = "Distance", string name = "10km")
        {
            var response = await organiser.PostAsJsonAsync(
                $"/api/events/{eventId}/categories", new { categoryType = type, categoryName = name });
            response.EnsureSuccessStatusCode();
            return (await response.Content.ReadFromJsonAsync<CategoryResponseDto>())!;
        }

        protected static async Task<EnrollmentResponseDto> EnrolAsync(HttpClient participant, int eventId, int categoryId)
        {
            var response = await participant.PostAsJsonAsync($"/api/events/{eventId}/enrollments", new { categoryId });
            response.EnsureSuccessStatusCode();
            return (await response.Content.ReadFromJsonAsync<EnrollmentResponseDto>())!;
        }

        // Reads straight from the test database to check what was actually stored
        protected T QueryDb<T>(Func<RaceDayDbContext, T> query)
        {
            using var scope = Factory.Services.CreateScope();
            return query(scope.ServiceProvider.GetRequiredService<RaceDayDbContext>());
        }
        // Part 3: results can only be captured after an event, so tests move the event date into the past
        protected void MoveEventIntoPast(int eventId)
        {
            using var scope = Factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<RaceDayDbContext>();

            var ev = db.Events.Single(e => e.EventId == eventId);
            ev.EventDate = DateTime.Now.AddDays(-1);

            db.SaveChanges();
        }

        public void Dispose()
        {
            Factory.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}