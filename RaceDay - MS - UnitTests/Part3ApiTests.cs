using RaceDay___MS.DTOs;
using RaceDay___MS___UnitTests.TestHelpers;
using System.Net;
using System.Net.Http.Json;

namespace RaceDay___MS___UnitTests
{
    // References
    // https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests

    // Tests for the endpoints added to the API for the Part 3 MVC front end
    public class Part3ApiTests : TestBase
    {
        [Fact]
        public async Task Organizer_GetMine_ReturnsOnlyOwnEvents_WithEnrolmentCounts()
        {
            var organizer = await CreateOrganiserAsync();
            var otherOrganizer = await CreateOrganiserAsync();
            var participant = await CreateParticipantAsync();

            var ev = await CreateEventAsync(organizer, "My Dashboard Run");
            await CreateEventAsync(otherOrganizer, "Someone Else's Run");
            var category = await CreateCategoryAsync(organizer, ev.EventId);
            await EnrolAsync(participant, ev.EventId, category.CategoryId);

            var events = (await organizer.GetFromJsonAsync<List<OrganiserEventSummaryDto>>("/api/events/mine"))!;

            var summary = Assert.Single(events);
            Assert.Equal("My Dashboard Run", summary.Name);
            Assert.Equal(1, summary.TotalEnrolments);
            Assert.Equal(1, summary.RegisteredCount);
            Assert.Equal(1, summary.CategoryCount);
            Assert.True(summary.IsUpcoming);
        }

        [Fact]
        public async Task Participant_GetMine_Returns403()
        {
            var participant = await CreateParticipantAsync();

            var response = await participant.GetAsync("/api/events/mine");

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task GetEvents_SearchFilter_ReturnsMatchingEventsOnly()
        {
            var organizer = await CreateOrganiserAsync();
            await CreateEventAsync(organizer, "Soweto Marathon");
            await CreateEventAsync(organizer, "Durban Fun Walk");

            var events = (await organizer.GetFromJsonAsync<List<EventResponseDto>>("/api/events?search=Soweto"))!;

            var ev = Assert.Single(events);
            Assert.Equal("Soweto Marathon", ev.Name);
        }

        [Fact]
        public async Task CaptureResult_BeforeEventHasTakenPlace_Returns400()
        {
            var organizer = await CreateOrganiserAsync();
            var participant = await CreateParticipantAsync();
            var ev = await CreateEventAsync(organizer);
            var category = await CreateCategoryAsync(organizer, ev.EventId);
            var enrollment = await EnrolAsync(participant, ev.EventId, category.CategoryId);

            var response = await organizer.PostAsJsonAsync(
                $"/api/enrollments/{enrollment.EnrollmentId}/results", new { finishingTime = "00:50:00", position = 1 });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task MyResults_IncludeTotalFinishers_AndEventResultsListsAllFinishers()
        {
            var organizer = await CreateOrganiserAsync();
            var first = await CreateParticipantAsync();
            var second = await CreateParticipantAsync();
            var ev = await CreateEventAsync(organizer);
            var category = await CreateCategoryAsync(organizer, ev.EventId);
            var e1 = await EnrolAsync(first, ev.EventId, category.CategoryId);
            var e2 = await EnrolAsync(second, ev.EventId, category.CategoryId);
            MoveEventIntoPast(ev.EventId);

            (await organizer.PostAsJsonAsync($"/api/enrollments/{e1.EnrollmentId}/results",
                new { finishingTime = "00:41:10", position = 1 })).EnsureSuccessStatusCode();
            (await organizer.PostAsJsonAsync($"/api/enrollments/{e2.EnrollmentId}/results",
                new { finishingTime = "00:44:05", position = 2 })).EnsureSuccessStatusCode();

            var mine = (await second.GetFromJsonAsync<List<ResultResponseDto>>(
                $"/api/users/{UserIdOf(second)}/results"))!;
            var eventResults = (await organizer.GetFromJsonAsync<List<ResultResponseDto>>(
                $"/api/events/{ev.EventId}/results"))!;

            var result = Assert.Single(mine);
            Assert.Equal(2, result.Position);
            Assert.Equal(2, result.TotalFinishers);
            Assert.Equal(2, eventResults.Count);
            Assert.Equal(1, eventResults[0].Position);
        }

        [Fact]
        public async Task UpdateProfile_WithoutPassword_KeepsExistingPassword()
        {
            var client = CreateClient();
            var email = UniqueEmail("keep");
            (await RegisterAsync(client, "Participant", email)).EnsureSuccessStatusCode();
            var login = (await (await LoginAsync(client, email)).Content.ReadFromJsonAsync<LoginResponseDto>())!;
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", login.Token);

            var update = await client.PutAsync($"/api/users/{login.UserId}", Form(new()
            {
                ["FullName"] = "Kept Password",
                ["DateOfBirth"] = "1998-03-14",
                ["Email"] = email,
                ["CellNumber"] = "0820001111"
            }));
            var loginAgain = await LoginAsync(CreateClient(), email);

            Assert.Equal(HttpStatusCode.OK, update.StatusCode);
            Assert.Equal(HttpStatusCode.OK, loginAgain.StatusCode);
        }

        [Fact]
        public async Task Files_UnknownContainer_Returns404()
        {
            var participant = await CreateParticipantAsync();

            var response = await participant.GetAsync("/api/files/secret-container/file.png");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
