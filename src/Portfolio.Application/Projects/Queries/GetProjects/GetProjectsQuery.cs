using MediatR;
using Portfolio.Application.Projects.Dtos;

namespace Portfolio.Application.Projects.Queries.GetProjects;

/// <summary>
/// No parameters, no pagination — deferred until the list is large enough to
/// justify it (see the Sprint 1 TDD's API Design section).
/// </summary>
public sealed record GetProjectsQuery : IRequest<IReadOnlyList<ProjectResponse>>;
