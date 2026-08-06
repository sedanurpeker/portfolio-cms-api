using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Infrastructure.Persistence;
using Portfolio.Infrastructure.Repositories;

namespace Portfolio.Infrastructure;

/// <summary>
/// Composition-root helper, called from Portfolio.Api's Program.cs (Phase 5).
/// Keeps Program.cs from needing to know Infrastructure's internal types directly.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' was not found in configuration.");

        services.AddDbContext<ProjectDbContext>(options => options.UseSqlServer(connectionString));

        services.AddScoped<IProjectRepository, EfProjectRepository>();

        return services;
    }
}
