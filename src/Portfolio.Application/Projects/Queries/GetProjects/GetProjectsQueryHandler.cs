using MediatR;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Application.Projects.Dtos;

namespace Portfolio.Application.Projects.Queries.GetProjects;

public sealed class GetProjectsQueryHandler : IRequestHandler<GetProjectsQuery, IReadOnlyList<ProjectResponse>>
{
    private readonly IProjectRepository _projectRepository;

    public GetProjectsQueryHandler(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<IReadOnlyList<ProjectResponse>> Handle(
        GetProjectsQuery request,
        CancellationToken cancellationToken)
    {
        var projects = await _projectRepository.GetAllAsync(cancellationToken);

        // Ordering (CreatedAt descending) is the repository's decision (Phase 3),
        // not re-decided here — this handler just maps what it's given, in order.
        return projects.Select(p => p.ToResponse()).ToList();
    }
}
