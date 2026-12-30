using Portfolio.Application.Common.Interfaces;
using Portfolio.Domain.Entities;

namespace Portfolio.Api.Tests.TestSupport;

/// <summary>
/// Test-only stand-in for EfProjectRepository. Each test creates its own
/// ApiTestFactory instance (see ProjectsControllerTests), which creates its own
/// instance of this class — so state never leaks between tests despite this being
/// registered as a singleton within any single factory/test host.
/// </summary>
public class InMemoryProjectRepository : IProjectRepository
{
    private readonly List<Project> _projects = new();

    public Task AddAsync(Project project, CancellationToken cancellationToken = default)
    {
        _projects.Add(project);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<Project>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Project> result = _projects.OrderByDescending(p => p.CreatedAt).ToList();
        return Task.FromResult(result);
    }

    public Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_projects.Any(p => p.Slug == slug));
    }

    public Task<Project?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_projects.FirstOrDefault(p => p.Slug == slug));
    }
}
