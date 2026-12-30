using MediatR;
using Portfolio.Application.Common.Exceptions;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Application.Projects.Dtos;
using Portfolio.Domain.Entities;

namespace Portfolio.Application.Projects.Queries.GetProjectBySlug;

public sealed class GetProjectBySlugQueryHandler : IRequestHandler<GetProjectBySlugQuery, ProjectResponse>
{
    private readonly IProjectRepository _projectRepository;

    public GetProjectBySlugQueryHandler(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<ProjectResponse> Handle(GetProjectBySlugQuery request, CancellationToken cancellationToken)
    {
        var project = await _projectRepository.GetBySlugAsync(request.Slug, cancellationToken);

        if (project is null)
        {
            throw new NotFoundException(nameof(Project), request.Slug);
        }

        return project.ToResponse();
    }
}
