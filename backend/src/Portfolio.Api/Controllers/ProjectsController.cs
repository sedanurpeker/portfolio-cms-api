using MediatR;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Api.Contracts.Projects;
using Portfolio.Application.Projects.Dtos;
using Portfolio.Application.Projects.Queries.GetProjects;

namespace Portfolio.Api.Controllers;

// Route hardcoded rather than using the [controller] token + a global lowercase-URL
// setting — even though Program.cs is now fully wired, this keeps the route
// self-evidently correct without depending on separately-configured global options.
// Extraction trigger: if a second controller is added, consider a shared route
// constant (e.g. "api/v{version}") rather than repeating the literal per controller.
[ApiController]
[Route("api/v1/projects")]
public sealed class ProjectsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProjectsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ProjectResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProjectResponse>> Create(
        [FromBody] CreateProjectRequest request,
        CancellationToken cancellationToken)
    {
        var command = request.ToCommand();

        var response = await _mediator.Send(command, cancellationToken);

        // Created(uri, value) sets Location without requiring a matching route to
        // already exist — there's no GetBySlug endpoint yet, but this anticipates
        // that shape rather than pointing Location at the list endpoint.
        return Created($"api/v1/projects/{response.Slug}", response);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ProjectResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ProjectResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new GetProjectsQuery(), cancellationToken);

        return Ok(response);
    }
}
