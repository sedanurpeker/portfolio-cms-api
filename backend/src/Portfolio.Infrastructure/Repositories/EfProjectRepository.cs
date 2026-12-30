using Microsoft.EntityFrameworkCore;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Domain.Entities;
using Portfolio.Infrastructure.Persistence;

namespace Portfolio.Infrastructure.Repositories;

/// <summary>
/// EF Core implementation of IProjectRepository.
///
/// Note for future sprints: this repository calls SaveChangesAsync directly, which
/// is fine while there's exactly one repository and every write is a single
/// aggregate. If a use case ever needs to coordinate writes across multiple
/// repositories in one transaction, introduce a Unit of Work abstraction rather
/// than growing ad-hoc transaction handling here — not needed for Sprint 1's scope.
/// </summary>
public sealed class EfProjectRepository : IProjectRepository
{
    private readonly ProjectDbContext _dbContext;

    public EfProjectRepository(ProjectDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Project project, CancellationToken cancellationToken = default)
    {
        await _dbContext.Projects.AddAsync(project, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Project>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        // AsNoTracking: this is a pure read with no intent to mutate and save
        // the results, so change tracking would only add overhead.
        return await _dbContext.Projects
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Projects
            .AsNoTracking()
            .AnyAsync(p => p.Slug == slug, cancellationToken);
    }

    public async Task<Project?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Projects
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Slug == slug, cancellationToken);
    }
}
