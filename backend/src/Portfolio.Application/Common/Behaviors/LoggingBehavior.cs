using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Portfolio.Application.Common.Behaviors;

/// <summary>
/// Logs handler execution, wrapping only the handler itself (runs after
/// ValidationBehavior in the pipeline, per the TDD's request flow) — a request
/// that fails validation never reaches this behavior, so it never logs a
/// duration for work that didn't happen.
/// </summary>
public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    /// <summary>
    /// Requests slower than this log at Warning instead of Information — a cheap,
    /// early performance signal without a full APM tool at this project's stage.
    /// </summary>
    private const int SlowRequestThresholdMilliseconds = 500;

    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var stopwatch = Stopwatch.StartNew();

        _logger.LogInformation("Handling {RequestName}", requestName);

        var response = await next();

        stopwatch.Stop();

        if (stopwatch.ElapsedMilliseconds > SlowRequestThresholdMilliseconds)
        {
            _logger.LogWarning(
                "Handled {RequestName} in {ElapsedMilliseconds}ms (exceeded {ThresholdMilliseconds}ms threshold)",
                requestName,
                stopwatch.ElapsedMilliseconds,
                SlowRequestThresholdMilliseconds);
        }
        else
        {
            _logger.LogInformation(
                "Handled {RequestName} in {ElapsedMilliseconds}ms",
                requestName,
                stopwatch.ElapsedMilliseconds);
        }

        return response;
    }
}
