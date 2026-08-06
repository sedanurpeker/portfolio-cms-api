using Microsoft.EntityFrameworkCore;
using Portfolio.Domain.Entities;

namespace Portfolio.Infrastructure.Persistence;

/// <summary>
/// The single EF Core boundary for this solution. Entity configurations live in
/// separate IEntityTypeConfiguration&lt;T&gt; classes (see Configurations/) and are
/// applied by assembly scan below, rather than configured inline here — keeps this
/// class from growing unbounded as entities are added in later sprints.
/// </summary>
public class ProjectDbContext : DbContext
{
    public ProjectDbContext(DbContextOptions<ProjectDbContext> options) : base(options)
    {
    }

    public DbSet<Project> Projects => Set<Project>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Dedicated schema rather than the default dbo — deliberate organization,
        // and far cheaper to establish now (before any data/migrations exist) than
        // to retrofit later.
        // modelBuilder.HasDefaultSchema("portfolio");

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProjectDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
