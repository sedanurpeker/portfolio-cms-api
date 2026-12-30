using MediatR;
using Portfolio.Application.Projects.Dtos;

namespace Portfolio.Application.Projects.Queries.GetProjectBySlug;

public sealed record GetProjectBySlugQuery(string Slug) : IRequest<ProjectResponse>;
