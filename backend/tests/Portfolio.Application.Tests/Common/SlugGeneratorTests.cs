using FluentAssertions;
using Portfolio.Application.Common;
using Portfolio.Domain.Entities;
using Portfolio.Domain.Exceptions;
using Xunit;

namespace Portfolio.Application.Tests.Common;

public class SlugGeneratorTests
{
    [Fact]
    public void GenerateFrom_WithSimpleTitle_ProducesLowercaseHyphenatedSlug()
    {
        var result = SlugGenerator.GenerateFrom("My First Project");

        result.Should().Be("my-first-project");
    }

    [Fact]
    public void GenerateFrom_WithMixedCase_LowercasesEverything()
    {
        var result = SlugGenerator.GenerateFrom("HELLO World");

        result.Should().Be("hello-world");
    }

    [Fact]
    public void GenerateFrom_WithPunctuation_ReplacesWithHyphens()
    {
        var result = SlugGenerator.GenerateFrom("C# & .NET: A Guide!");

        result.Should().Be("c-net-a-guide");
    }

    [Fact]
    public void GenerateFrom_WithConsecutiveSpecialCharacters_CollapsesToSingleHyphen()
    {
        var result = SlugGenerator.GenerateFrom("Hello   ---   World");

        result.Should().Be("hello-world");
    }

    [Fact]
    public void GenerateFrom_WithLeadingAndTrailingWhitespace_TrimsBeforeProcessing()
    {
        var result = SlugGenerator.GenerateFrom("   Padded Title   ");

        result.Should().Be("padded-title");
    }

    [Fact]
    public void GenerateFrom_WithNumbers_PreservesDigits()
    {
        var result = SlugGenerator.GenerateFrom("Top 10 Projects 2026");

        result.Should().Be("top-10-projects-2026");
    }

    [Fact]
    public void GenerateFrom_WithOnlySpecialCharacters_ProducesEmptyString()
    {
        var result = SlugGenerator.GenerateFrom("!!!???");

        result.Should().BeEmpty();
    }

    /// <summary>
    /// Regression test for the implicit coupling flagged in the pre-Phase-6 review:
    /// SlugGenerator's output format is assumed to always satisfy Project's own
    /// slug validation, but that assumption was previously only comment-enforced.
    /// This exercises a wide range of adversarial titles through both layers
    /// together, so a future change to either regex that breaks the other is
    /// caught here rather than surfacing as a confusing runtime DomainException.
    /// </summary>
    [Theory]
    [InlineData("My First Project")]
    [InlineData("HELLO World")]
    [InlineData("C# & .NET: A Guide!")]
    [InlineData("Hello   ---   World")]
    [InlineData("Café résumé")]
    [InlineData("Top 10 Projects 2026")]
    [InlineData("a")]
    public void GenerateFrom_Output_IsAlwaysAcceptedByProjectCreate(string title)
    {
        var slug = SlugGenerator.GenerateFrom(title);

        var act = () => Project.Create(slug, title, tagline: null, description: null);

        act.Should().NotThrow();
    }

    /// <summary>
    /// The one case where SlugGenerator's output (an empty string) is correctly
    /// rejected by Project.Create — confirming this interaction fails loudly and
    /// intentionally rather than silently producing an invalid Project.
    /// </summary>
    [Fact]
    public void GenerateFrom_Output_WhenTitleIsAllSpecialCharacters_CorrectlyFailsProjectCreate()
    {
        const string title = "!!!???";
        var slug = SlugGenerator.GenerateFrom(title);

        var act = () => Project.Create(slug, title, tagline: null, description: null);

        act.Should().Throw<DomainException>();
    }
}
