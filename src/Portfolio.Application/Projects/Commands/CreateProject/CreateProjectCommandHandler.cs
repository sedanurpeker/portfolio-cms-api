using MediatR;
using Portfolio.Application.Common;
using Portfolio.Application.Common.Exceptions;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Application.Projects.Dtos;
using Portfolio.Domain.Entities;

namespace Portfolio.Application.Projects.Commands.CreateProject;

public sealed class CreateProjectCommandHandler : IRequestHandler<CreateProjectCommand, ProjectResponse>
{
    /// <summary>
    /// Caps slug-collision retries so a pathological case (many projects sharing a
    /// title) fails loudly instead of looping indefinitely.
    /// </summary>
    private const int MaxSlugCollisionAttempts = 5;

    private readonly IProjectRepository _projectRepository;

    public CreateProjectCommandHandler(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<ProjectResponse> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        var baseSlug = SlugGenerator.GenerateFrom(request.Title);
        var slug = await ResolveUniqueSlugAsync(baseSlug, cancellationToken);

        var project = Project.Create(slug, request.Title, request.Tagline, request.Description);

        await _projectRepository.AddAsync(project, cancellationToken);

        return project.ToResponse();
    }

    /// <summary>
    /// Checks for a slug collision and appends a numeric suffix until a free slug is
    /// found, rather than relying on catching a database unique-constraint exception —
    /// see this batch's design note on keeping Application independent of EF Core.
    /// </summary>
    private async Task<string> ResolveUniqueSlugAsync(string baseSlug, CancellationToken cancellationToken)
    {
        var candidate = baseSlug;
        var attempt = 1;

        while (await _projectRepository.SlugExistsAsync(candidate, cancellationToken))
        {
            attempt++;

            if (attempt > MaxSlugCollisionAttempts)
            {
                throw new ConflictException(
                    $"Unable to generate a unique slug for '{baseSlug}' after {MaxSlugCollisionAttempts} attempts.");
            }

            candidate = $"{baseSlug}-{attempt}";
        }

        return candidate;
    }
}
