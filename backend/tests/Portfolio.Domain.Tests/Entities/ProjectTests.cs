using FluentAssertions;
using Portfolio.Domain.Entities;
using Portfolio.Domain.Exceptions;
using Xunit;

namespace Portfolio.Domain.Tests.Entities;

public class ProjectTests
{
    [Fact]
    public void Create_WithEmptySlug_ThrowsDomainException()
    {
        var act = () => Project.Create(slug: "", title: "My Project", tagline: null, description: null);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Create_WithEmptyTitle_ThrowsDomainException()
    {
        var act = () => Project.Create(slug: "my-project", title: "   ", tagline: null, description: null);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Create_WithTitleExceedingMaxLength_ThrowsDomainException()
    {
        var overlongTitle = new string('a', Project.TitleMaxLength + 1);

        var act = () => Project.Create("my-project", overlongTitle, tagline: null, description: null);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Create_WithSlugExceedingMaxLength_ThrowsDomainException()
    {
        // Long enough to exceed SlugMaxLength while still matching the valid slug format
        // (repeated "a-" segments), isolating the length check from the format check.
        var overlongSlug = string.Concat(Enumerable.Repeat("a-", (Project.SlugMaxLength / 2) + 1)).TrimEnd('-');

        var act = () => Project.Create(overlongSlug, "My Project", tagline: null, description: null);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Create_WithTaglineExceedingMaxLength_ThrowsDomainException()
    {
        var overlongTagline = new string('a', Project.TaglineMaxLength + 1);

        var act = () => Project.Create("my-project", "My Project", overlongTagline, description: null);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Create_WithDescriptionExceedingMaxLength_ThrowsDomainException()
    {
        var overlongDescription = new string('a', Project.DescriptionMaxLength + 1);

        var act = () => Project.Create("my-project", "My Project", tagline: null, overlongDescription);

        act.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData("My-Project")]   // uppercase not allowed
    [InlineData("-my-project")]  // leading hyphen
    [InlineData("my-project-")]  // trailing hyphen
    [InlineData("my--project")]  // consecutive hyphens
    [InlineData("my_project")]   // underscore not allowed
    [InlineData("my project")]   // space not allowed
    public void Create_WithInvalidSlugFormat_ThrowsDomainException(string invalidSlug)
    {
        var act = () => Project.Create(invalidSlug, "My Project", tagline: null, description: null);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Create_WithValidInputs_CreatesProjectSuccessfully()
    {
        var project = Project.Create(
            slug: "my-project",
            title: "My Project",
            tagline: "A short tagline",
            description: "A longer description of the project.");

        project.Id.Should().NotBeEmpty();
        project.Slug.Should().Be("my-project");
        project.Title.Should().Be("My Project");
        project.Tagline.Should().Be("A short tagline");
        project.Description.Should().Be("A longer description of the project.");
        project.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Create_TrimsWhitespace_FromSlugAndTitle()
    {
        var project = Project.Create("  my-project  ", "  My Project  ", tagline: null, description: null);

        project.Slug.Should().Be("my-project");
        project.Title.Should().Be("My Project");
    }

    [Fact]
    public void Create_WithWhitespaceOnlyTagline_NormalizesToNull()
    {
        var project = Project.Create("my-project", "My Project", tagline: "   ", description: null);

        project.Tagline.Should().BeNull();
    }

    [Fact]
    public void Create_WithWhitespaceOnlyDescription_NormalizesToNull()
    {
        var project = Project.Create("my-project", "My Project", tagline: null, description: "   ");

        project.Description.Should().BeNull();
    }
}
