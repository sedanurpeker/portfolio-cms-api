using Portfolio.Domain.Entities;

namespace Portfolio.Application.Common.Interfaces;

/// <summary>
/// Persistence contract for Project, defined here (Application) and implemented in
/// Infrastructure — Application never references EF Core or MSSQL directly.
///
/// Four operations: create, list-all, slug-uniqueness check, and lookup-by-slug
/// (added Phase 6 Batch 5, for GetProjectBySlug). See the Sprint 1 TDD's
/// Backend/MediatR Design sections for the original three.
///
/// SlugExistsAsync lives here rather than in a dedicated ISlugUniquenessChecker
/// because uniqueness is currently a single-entity, persistence-level question.
/// Extraction trigger: if a second entity (e.g. a future BlogPost) ever needs slug
/// uniqueness checked against Project's slugs too — not just its own — that's the
/// point to introduce a dedicated cross-entity abstraction instead.
/// </summary>
public interface IProjectRepository
{
    Task AddAsync(Project project, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Project>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken = default);

    Task<Project?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
}
