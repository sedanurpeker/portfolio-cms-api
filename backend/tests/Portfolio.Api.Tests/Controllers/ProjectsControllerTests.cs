using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Api.Tests.TestSupport;
using Portfolio.Application.Projects.Dtos;
using Xunit;

namespace Portfolio.Api.Tests.Controllers;

public class ProjectsControllerTests : IDisposable
{
    private readonly ApiTestFactory _factory;
    private readonly HttpClient _client;

    public ProjectsControllerTests()
    {
        // A fresh factory (and therefore a fresh InMemoryProjectRepository) per test —
        // xUnit constructs a new test class instance per [Fact], so this gives full
        // isolation between tests without needing a shared fixture.
        _factory = new ApiTestFactory();
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Fact]
    public async Task Create_WithValidRequest_Returns201WithLocationAndBody()
    {
        var request = new { title = "My First Project", tagline = "A tagline", description = "A description" };

        var response = await _client.PostAsJsonAsync("/api/v1/projects", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull();

        var body = await response.Content.ReadFromJsonAsync<ProjectResponse>();
        body.Should().NotBeNull();
        body!.Title.Should().Be("My First Project");
        body.Slug.Should().Be("my-first-project");
    }

    [Fact]
    public async Task Create_WithEmptyTitle_Returns400ProblemDetails()
    {
        var request = new { title = "", tagline = (string?)null, description = (string?)null };

        var response = await _client.PostAsJsonAsync("/api/v1/projects", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Status.Should().Be((int)HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_WithSameTitleSixTimes_ReturnsConflictOnTheSixthAttempt()
    {
        for (var attempt = 0; attempt < 5; attempt++)
        {
            var response = await _client.PostAsJsonAsync(
                "/api/v1/projects",
                new { title = "Duplicate Project", tagline = (string?)null, description = (string?)null });

            response.StatusCode.Should().Be(HttpStatusCode.Created);
        }

        var sixthResponse = await _client.PostAsJsonAsync(
            "/api/v1/projects",
            new { title = "Duplicate Project", tagline = (string?)null, description = (string?)null });

        sixthResponse.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task GetAll_WithNoProjectsCreated_Returns200WithEmptyArray()
    {
        var response = await _client.GetAsync("/api/v1/projects");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<List<ProjectResponse>>();
        body.Should().NotBeNull();
        body!.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAll_AfterCreatingAProject_ReturnsItInTheList()
    {
        await _client.PostAsJsonAsync(
            "/api/v1/projects",
            new { title = "Listed Project", tagline = (string?)null, description = (string?)null });

        var response = await _client.GetAsync("/api/v1/projects");

        var body = await response.Content.ReadFromJsonAsync<List<ProjectResponse>>();
        body.Should().NotBeNull();
        body!.Should().ContainSingle(p => p.Slug == "listed-project");
    }

    [Fact]
    public async Task GetBySlug_WhenProjectExists_Returns200WithMatchingProject()
    {
        await _client.PostAsJsonAsync(
            "/api/v1/projects",
            new { title = "Detail Page Project", tagline = "A tagline", description = (string?)null });

        var response = await _client.GetAsync("/api/v1/projects/detail-page-project");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<ProjectResponse>();
        body.Should().NotBeNull();
        body!.Slug.Should().Be("detail-page-project");
        body.Title.Should().Be("Detail Page Project");
    }

    [Fact]
    public async Task GetBySlug_WhenProjectDoesNotExist_Returns404ProblemDetails()
    {
        var response = await _client.GetAsync("/api/v1/projects/does-not-exist");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Status.Should().Be((int)HttpStatusCode.NotFound);
    }
}
