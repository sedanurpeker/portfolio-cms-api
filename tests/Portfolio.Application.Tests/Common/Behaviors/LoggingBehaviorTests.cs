using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Portfolio.Application.Common.Behaviors;
using Xunit;

namespace Portfolio.Application.Tests.Common.Behaviors;

public class LoggingBehaviorTests
{
    public record TestRequest(string Value);

    [Fact]
    public async Task Handle_CallsNextAndReturnsItsResultUnchanged()
    {
        var behavior = new LoggingBehavior<TestRequest, string>(
            NullLogger<LoggingBehavior<TestRequest, string>>.Instance);

        var result = await behavior.Handle(
            new TestRequest("anything"),
            () => Task.FromResult("handled"),
            CancellationToken.None);

        result.Should().Be("handled");
    }
}
