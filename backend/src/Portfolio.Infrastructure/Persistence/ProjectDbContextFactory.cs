using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Portfolio.Infrastructure.Persistence;

/// <summary>
/// Used exclusively by the `dotnet ef` CLI to construct a ProjectDbContext for
/// generating/applying migrations, independent of the running application's DI
/// container. EF Core tooling prioritizes a design-time factory over building the
/// startup project's host when one is present — this factory keeps migration
/// generation independent of however Program.cs happens to be wired, rather than
/// depending on the API host's own composition root.
///
/// Never referenced by application runtime code — only by the EF Core tooling.
/// Reads the connection string from an environment variable so the same command
/// works against either development profile without editing this file; falls back
/// to the Profile 1 (native/Windows Auth) default for local convenience.
/// </summary>
public class ProjectDbContextFactory : IDesignTimeDbContextFactory<ProjectDbContext>
{
    public ProjectDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Server=MISS_SEDANUR\\SQLEXPRESS;Database=PortfolioDb;Trusted_Connection=True;TrustServerCertificate=True;";

        var optionsBuilder = new DbContextOptionsBuilder<ProjectDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new ProjectDbContext(optionsBuilder.Options);
    }
}
