using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using MediatR;
using Portfolio.Application.Common.Behaviors;

namespace Portfolio.Application;

/// <summary>
/// Composition-root helper, called from Portfolio.Api's Program.cs (Phase 5) —
/// mirrors the pattern already established by Infrastructure's own
/// DependencyInjection.AddInfrastructure().
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(configuration => configuration.RegisterServicesFromAssembly(assembly));

        services.AddValidatorsFromAssembly(assembly);

        // Registration order matters: MediatR wraps behaviors in the order they're
        // registered, so ValidationBehavior (registered first) is the outer wrapper,
        // matching the TDD's stated request flow: Validation -> Logging -> Handler.
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));

        return services;
    }
}
