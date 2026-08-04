using MediatR;
using Portfolio.Application.Projects.Dtos;

namespace Portfolio.Application.Projects.Commands.CreateProject;

/// <summary>
/// No Slug property: the slug is server-generated from Title by the handler
/// (Batch 2), never supplied by the caller. No Id/CreatedAt: server-assigned.
/// Doubles as the shape the API controller binds the HTTP body to directly
/// (see the TDD's DTO naming convention) — no separate Request type needed
/// since they're structurally identical.
/// </summary>
public sealed record CreateProjectCommand(string Title, string? Tagline, string? Description)
    : IRequest<ProjectResponse>;
