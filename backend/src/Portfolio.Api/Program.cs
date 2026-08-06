using Portfolio.Api.Middleware;
using Portfolio.Application;
using Portfolio.Infrastructure;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Serilog replaces the default logging provider; console sink for all environments
// (container log aggregation reads stdout), rolling file for local dev convenience.
builder.Host.UseSerilog((context, configuration) =>
{
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console();

    if (context.HostingEnvironment.IsDevelopment())
    {
        configuration.WriteTo.File(
            path: "logs/portfolio-api-.log",
            rollingInterval: RollingInterval.Day);
    }
});

const string FrontendCorsPolicy = "FrontendPolicy";

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontendCorsPolicy, policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();

app.UseExceptionHandling();

app.UseCors(FrontendCorsPolicy);

app.MapControllers();

app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestampUtc = DateTime.UtcNow }))
   .WithName("HealthCheck");

app.Run();

// Exposed so WebApplicationFactory<Program> (Portfolio.Api.Tests) can host this app
// in-memory for testing — the officially documented way to make the implicit
// top-level-statement Program class accessible to a test project, not a workaround.
public partial class Program
{
}

