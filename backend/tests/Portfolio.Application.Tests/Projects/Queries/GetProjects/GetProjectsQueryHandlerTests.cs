using FluentAssertions;
using Moq;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Application.Projects.Queries.GetProjects;
using Portfolio.Domain.Entities;
using Xunit;

namespace Portfolio.Application.Tests.Projects.Queries.GetProjects;

public class GetProjectsQueryHandlerTests
{
    private readonly Mock<IProjectRepository> _repositoryMock = new();

    private GetProjectsQueryHandler CreateHandler() => new(_repositoryMock.Object);

    [Fact]
    public async Task Handle_WhenNoProjectsExist_ReturnsEmptyList()
    {
        _repositoryMock
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Project>());

        var handler = CreateHandler();

        var result = await handler.Handle(new GetProjectsQuery(), CancellationToken.None);

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_WhenProjectsExist_ReturnsCorrectlyMappedResponses()
    {
        var first = Project.Create("first-project", "First Project", tagline: null, description: null);
        var second = Project.Create("second-project", "Second Project", "A tagline", "A description");

        _repositoryMock
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Project> { first, second });

        var handler = CreateHandler();

        var result = await handler.Handle(new GetProjectsQuery(), CancellationToken.None);

        result.Should().HaveCount(2);
        result.Should().Contain(r => r.Slug == "first-project" && r.Title == "First Project");
        result.Should().Contain(r =>
            r.Slug == "second-project" &&
            r.Tagline == "A tagline" &&
            r.Description == "A description");
    }
}
