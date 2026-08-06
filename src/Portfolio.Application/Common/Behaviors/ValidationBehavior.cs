using FluentValidation;
using MediatR;
using ApplicationValidationException = Portfolio.Application.Common.Exceptions.ValidationException;

namespace Portfolio.Application.Common.Behaviors;

/// <summary>
/// Runs every registered IValidator&lt;TRequest&gt; before the handler executes.
/// Deliberately does not log anything itself — see the Phase 4 completion batch's
/// design note on why validation-failure logging is deferred to the API's future
/// exception-handling middleware rather than split across two components here.
/// </summary>
public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
        {
            return await next();
        }

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            _validators.Select(validator => validator.ValidateAsync(context, cancellationToken)));

        var failures = validationResults
            .SelectMany(result => result.Errors)
            .Where(failure => failure is not null)
            .ToList();

        if (failures.Count > 0)
        {
            throw new ApplicationValidationException(failures);
        }

        return await next();
    }
}
