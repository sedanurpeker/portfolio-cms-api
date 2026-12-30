using FluentAssertions;
using Moq;
using Portfolio.Application.Common.Exceptions;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Application.Projects.Queries.GetProjectBySlug;
using Portfolio.Domain.Entities;
using Xunit;

namespace Portfolio.Application.Tests.Projects.Queries.GetProjectBySlug;

public class GetProjectBySlugQueryHandlerTests
{
    private readonly Mock<IProjectRepository> _repositoryMock = new();

    private GetProjectBySlugQueryHandler CreateHandler() => new(_repositoryMock.Object);

    [Fact]
    public async Task Handle_WhenProjectExists_ReturnsMappedResponse()
    {
        var project = Project.Create("my-project", "My Project", "A tagline", "A description");

        _repositoryMock
            .Setup(r => r.GetBySlugAsync("my-project", It.IsAny<CancellationToken>()))
            .ReturnsAsync(project);

        var handler = CreateHandler();

        var response = await handler.Handle(new GetProjectBySlugQuery("my-project"), CancellationToken.None);

        response.Slug.Should().Be("my-project");
        response.Title.Should().Be("My Project");
    }

    [Fact]
    public async Task Handle_WhenProjectDoesNotExist_ThrowsNotFoundException()
    {
        _repositoryMock
            .Setup(r => r.GetBySlugAsync("missing-project", It.IsAny<CancellationToken>()))
            .ReturnsAsync((Project?)null);

        var handler = CreateHandler();

        var act = async () => await handler.Handle(new GetProjectBySlugQuery("missing-project"), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
