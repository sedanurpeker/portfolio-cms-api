using Portfolio.Application.Projects.Commands.CreateProject;

namespace Portfolio.Api.Contracts.Projects;

/// <summary>
/// The HTTP-facing shape for project creation. Deliberately a plain data contract —
/// no DataAnnotations validation attributes. CreateProjectCommandValidator
/// (FluentValidation, Phase 4) is the single source of truth for validation rules;
/// duplicating them here would split one concern across two layers for no reason.
/// </summary>
public sealed record CreateProjectRequest(string Title, string? Tagline, string? Description);

/// <summary>
/// Explicit mapping, matching the ToCommand() convention established here for the
/// rest of the API layer — controllers map via a named extension method, never by
/// constructing commands inline.
/// </summary>
public static class CreateProjectRequestExtensions
{
    public static CreateProjectCommand ToCommand(this CreateProjectRequest request) =>
        new(request.Title, request.Tagline, request.Description);
}
