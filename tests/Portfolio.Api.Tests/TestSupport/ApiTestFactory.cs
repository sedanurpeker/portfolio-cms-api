using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Portfolio.Application.Common.Interfaces;

namespace Portfolio.Api.Tests.TestSupport;

/// <summary>
/// Replaces the real EF Core-backed IProjectRepository registration with the
/// in-memory fake, so these tests exercise the full HTTP -> Controller -> MediatR
/// -> Handler pipeline without a real SQL Server connection. Consistent with the
/// Sprint 1 TDD's deferral of full integration testing against a real database —
/// these are controller/pipeline tests with a faked persistence layer, not true
/// end-to-end tests. Real end-to-end verification happens manually in Batch 5,
/// against your actual SQLEXPRESS instance and the Docker profile.
/// </summary>
public class ApiTestFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IProjectRepository));
            if (descriptor is not null)
            {
                services.Remove(descriptor);
            }

            services.AddSingleton<IProjectRepository, InMemoryProjectRepository>();
        });
    }
}
