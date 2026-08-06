using FluentValidation.Results;

namespace Portfolio.Application.Common.Exceptions;

/// <summary>
/// Thrown by ValidationBehavior when one or more registered validators fail.
/// A dedicated Application-level type — not FluentValidation's own exception —
/// so the API's future exception-handling middleware never needs to reference
/// FluentValidation directly. Same reasoning as ConflictException.
/// </summary>
public class ValidationException : Exception
{
    public IDictionary<string, string[]> Errors { get; }

    public ValidationException()
        : base("One or more validation failures occurred.")
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(IEnumerable<ValidationFailure> failures)
        : this()
    {
        Errors = failures
            .GroupBy(f => f.PropertyName, f => f.ErrorMessage)
            .ToDictionary(group => group.Key, group => group.ToArray());
    }
}
