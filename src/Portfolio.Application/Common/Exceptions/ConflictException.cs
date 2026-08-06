namespace Portfolio.Application.Common.Exceptions;

/// <summary>
/// Thrown when a use case cannot complete because of a conflict with existing
/// data — e.g. exhausting every reasonable slug variant for a title. The entity
/// that would have been created is perfectly valid on its own; it simply conflicts
/// with what already exists. Distinct from:
/// - DomainException (Domain) — an entity's own invariant is violated
/// - NotFoundException (Application) — a lookup found nothing
/// Mapped to HTTP 409 Conflict by the API's exception-handling middleware (Phase 5).
/// </summary>
public class ConflictException : Exception
{
    public ConflictException(string message) : base(message)
    {
    }
}
