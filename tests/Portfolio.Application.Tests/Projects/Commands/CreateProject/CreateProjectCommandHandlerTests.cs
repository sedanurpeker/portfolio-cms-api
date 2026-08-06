using FluentAssertions;
using Moq;
using Portfolio.Application.Common.Exceptions;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Application.Projects.Commands.CreateProject;
using Portfolio.Domain.Entities;
using Xunit;

namespace Portfolio.Application.Tests.Projects.Commands.CreateProject;

public class CreateProjectCommandHandlerTests
{
    private readonly Mock<IProjectRepository> _repositoryMock = new();

    private CreateProjectCommandHandler CreateHandler() => new(_repositoryMock.Object);

    [Fact]
    public async Task Handle_WithValidCommand_CreatesProjectAndReturnsMatchingResponse()
    {
        _repositoryMock
            .Setup(r => r.SlugExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var handler = CreateHandler();
        var command = new CreateProjectCommand("My First Project", "A tagline", "A description");

        var response = await handler.Handle(command, CancellationToken.None);

        response.Title.Should().Be("My First Project");
        response.Slug.Should().Be("my-first-project");
        response.Tagline.Should().Be("A tagline");
        response.Description.Should().Be("A description");

        _repositoryMock.Verify(
            r => r.AddAsync(It.Is<Project>(p => p.Slug == "my-first-project"), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenBaseSlugAlreadyExists_AppendsNumericSuffixAndSucceeds()
    {
        _repositoryMock
            .SetupSequence(r => r.SlugExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true)   // "my-project" is taken
            .ReturnsAsync(false); // "my-project-2" is free

        var handler = CreateHandler();
        var command = new CreateProjectCommand("My Project", Tagline: null, Description: null);

        var response = await handler.Handle(command, CancellationToken.None);

        response.Slug.Should().Be("my-project-2");
    }

    [Fact]
    public async Task Handle_WhenEverySlugVariantIsTaken_ThrowsConflictExceptionAndNeverPersists()
    {
        _repositoryMock
            .Setup(r => r.SlugExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var handler = CreateHandler();
        var command = new CreateProjectCommand("My Project", Tagline: null, Description: null);

        var act = async () => await handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ConflictException>();

        _repositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
