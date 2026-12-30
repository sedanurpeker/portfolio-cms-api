namespace Portfolio.Application.Common.Exceptions;

/// <summary>
/// Thrown when a requested entity doesn't exist — e.g. a lookup by slug finds
/// nothing. Distinct from:
/// - DomainException (Domain) — an entity's own invariant is violated
/// - ConflictException (Application) — a use case can't complete due to a conflict
/// - ValidationException (Application) — a request's input failed validation
/// Mapped to HTTP 404 by the API's exception-handling middleware.
///
/// Anticipated by ADR 0007 (Phase 5) but left unimplemented since no lookup-by-id
/// or lookup-by-slug use case existed yet. First used in Phase 6 Batch 5
/// (GetProjectBySlug).
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Convenience constructor for the common "entity of type X with key Y not
    /// found" case.
    /// </summary>
    public NotFoundException(string entityName, object key)
        : base($"{entityName} with identifier '{key}' was not found.")
    {
    }
}
