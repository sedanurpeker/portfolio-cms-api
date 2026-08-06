namespace Portfolio.Domain.Exceptions;

/// <summary>
/// Thrown when a domain invariant is violated — e.g. an entity would be constructed
/// into an invalid state. Distinct from Application-layer input validation
/// (FluentValidation, which catches malformed requests before they reach the domain)
/// and from infrastructure failures (database, network). Mapped to HTTP 422 by the
/// API's exception-handling middleware.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }
}
