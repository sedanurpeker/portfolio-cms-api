using Portfolio.Domain.Entities;

namespace Portfolio.Application.Projects.Dtos;

/// <summary>
/// Outbound shape for a Project, returned by both CreateProject and GetProjects.
/// A record: DTOs are immutable by nature and compared frequently in tests, both of
/// which a record gives for free (value equality, concise construction).
/// </summary>
public sealed record ProjectResponse(
    Guid Id,
    string Slug,
    string Title,
    string? Tagline,
    string? Description,
    DateTime CreatedAt);

/// <summary>
/// Manual mapping — no AutoMapper, per the Sprint 1 TDD. At this scale (one entity,
/// a flat one-to-one field mapping) a mapping library adds indirection without
/// adding value; revisit only if mapping logic grows non-trivial.
/// </summary>
public static class ProjectMappingExtensions
{
    public static ProjectResponse ToResponse(this Project project) =>
        new(
            Id: project.Id,
            Slug: project.Slug,
            Title: project.Title,
            Tagline: project.Tagline,
            Description: project.Description,
            CreatedAt: project.CreatedAt);
}
