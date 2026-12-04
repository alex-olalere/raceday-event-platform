using RaceDay___MS___UnitTests.TestHelpers;
using System.Net;
using System.Net.Http.Json;

namespace RaceDay___MS___UnitTests
{
    // Organizer functionality is rejected for Participants and vice versa
    public class RoleAccessTests : TestBase
    {
        [Fact]
        public async Task Participant_CannotCreateEvent_Returns403()
        {
            var participant = await CreateParticipantAsync();

            var response = await participant.PostAsync("/api/events", EventForm(1));

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task Participant_CannotDeleteEvent_Returns403()
        {
            var organizer = await CreateOrganiserAsync();
            var participant = await CreateParticipantAsync();
            var ev = await CreateEventAsync(organizer);

            var response = await participant.DeleteAsync($"/api/events/{ev.EventId}");

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task Participant_CannotCreateLocation_Returns403()
        {
            var participant = await CreateParticipantAsync();

            var response = await participant.PostAsJsonAsync("/api/locations",
                new { locationName = "Sneaky Venue", address = "1 Road", province = "Gauteng" });

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }



        [Fact]
        public async Task Participant_CanViewLocations_ForEventFiltering_Returns200()
        {
            var participant = await CreateParticipantAsync();

            var response = await participant.GetAsync("/api/locations");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task Participant_CannotAddCategory_Returns403()
        {
            var organizer = await CreateOrganiserAsync();
            var participant = await CreateParticipantAsync();
            var ev = await CreateEventAsync(organizer);

            var response = await participant.PostAsJsonAsync(
                $"/api/events/{ev.EventId}/categories", new { categoryType = "Distance", categoryName = "5km" });

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task Participant_CannotViewEventEnrollments_Returns403()
        {
            var organizer = await CreateOrganiserAsync();
            var participant = await CreateParticipantAsync();
            var ev = await CreateEventAsync(organizer);

            var response = await participant.GetAsync($"/api/events/{ev.EventId}/enrollments");

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task Participant_CannotUpdateEnrollmentStatus_Returns403()
        {
            var organizer = await CreateOrganiserAsync();
            var participant = await CreateParticipantAsync();
            var ev = await CreateEventAsync(organizer);
            var category = await CreateCategoryAsync(organizer, ev.EventId);
            var enrollment = await EnrolAsync(participant, ev.EventId, category.CategoryId);

            var response = await participant.PutAsJsonAsync(
                $"/api/enrollments/{enrollment.EnrollmentId}/status", new { status = "Cancelled" });

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task Participant_CannotCaptureResults_Returns403()
        {
            var organizer = await CreateOrganiserAsync();
            var participant = await CreateParticipantAsync();
            var ev = await CreateEventAsync(organizer);
            var category = await CreateCategoryAsync(organizer, ev.EventId);
            var enrollment = await EnrolAsync(participant, ev.EventId, category.CategoryId);

            var response = await participant.PostAsJsonAsync(
                $"/api/enrollments/{enrollment.EnrollmentId}/results", new { finishingTime = "00:30:00", position = 1 });

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task Organizer_CannotEnrol_Returns403()
        {
            var organizer = await CreateOrganiserAsync();
            var ev = await CreateEventAsync(organizer);
            var category = await CreateCategoryAsync(organizer, ev.EventId);

            var response = await organizer.PostAsJsonAsync(
                $"/api/events/{ev.EventId}/enrollments", new { categoryId = category.CategoryId });

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task Organizer_CannotViewParticipantEnrollments_Returns403()
        {
            var organizer = await CreateOrganiserAsync();

            var response = await organizer.GetAsync($"/api/users/{UserIdOf(organizer)}/enrollments");

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task Organizer_CannotViewParticipantResults_Returns403()
        {
            var organizer = await CreateOrganiserAsync();

            var response = await organizer.GetAsync($"/api/users/{UserIdOf(organizer)}/results");

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task Anonymous_CannotViewEvents_Returns401()
        {
            var response = await CreateClient().GetAsync("/api/events");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Anonymous_CannotEnrol_Returns401()
        {
            var response = await CreateClient().PostAsJsonAsync("/api/events/1/enrollments", new { categoryId = 1 });

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Anonymous_CannotViewLocations_Returns401()
        {
            var response = await CreateClient().GetAsync("/api/locations");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}