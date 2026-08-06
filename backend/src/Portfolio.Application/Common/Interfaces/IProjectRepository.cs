using Portfolio.Domain.Entities;

namespace Portfolio.Application.Common.Interfaces;

/// <summary>
/// Persistence contract for Project, defined here (Application) and implemented in
/// Infrastructure — Application never references EF Core or MSSQL directly.
///
/// Deliberately minimal: only the three operations Sprint 1 actually needs
/// (create, list-all, slug-uniqueness check). See the Sprint 1 TDD's
/// Backend/MediatR Design sections.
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
}
