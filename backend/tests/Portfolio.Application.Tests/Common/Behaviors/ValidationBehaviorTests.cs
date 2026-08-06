using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Moq;
using Portfolio.Application.Common.Behaviors;
using Xunit;
using ApplicationValidationException = Portfolio.Application.Common.Exceptions.ValidationException;

namespace Portfolio.Application.Tests.Common.Behaviors;

public class ValidationBehaviorTests
{
    public record TestRequest(string Value);

    [Fact]
    public async Task Handle_WithNoValidatorsRegistered_CallsNextDirectly()
    {
        var behavior = new ValidationBehavior<TestRequest, string>(Enumerable.Empty<IValidator<TestRequest>>());
        var nextCalled = false;

        Task<string> Next()
        {
            nextCalled = true;
            return Task.FromResult("handled");
        }

        var result = await behavior.Handle(new TestRequest("anything"), Next, CancellationToken.None);

        result.Should().Be("handled");
        nextCalled.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_WithPassingValidators_CallsNext()
    {
        var validatorMock = new Mock<IValidator<TestRequest>>();
        validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<TestRequest>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        var behavior = new ValidationBehavior<TestRequest, string>(new[] { validatorMock.Object });

        var result = await behavior.Handle(
            new TestRequest("anything"),
            () => Task.FromResult("handled"),
            CancellationToken.None);

        result.Should().Be("handled");
    }

    [Fact]
    public async Task Handle_WithFailingValidators_ThrowsValidationExceptionAndNeverCallsNext()
    {
        var failure = new ValidationFailure("Value", "Value is required.");
        var validatorMock = new Mock<IValidator<TestRequest>>();
        validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<TestRequest>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(new[] { failure }));

        var behavior = new ValidationBehavior<TestRequest, string>(new[] { validatorMock.Object });
        var nextCalled = false;

        Task<string> Next()
        {
            nextCalled = true;
            return Task.FromResult("handled");
        }

        var act = async () => await behavior.Handle(new TestRequest("anything"), Next, CancellationToken.None);

        var assertion = await act.Should().ThrowAsync<ApplicationValidationException>();
        assertion.Which.Errors.Should().ContainKey("Value");
        nextCalled.Should().BeFalse();
    }
}
