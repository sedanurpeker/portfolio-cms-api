using Microsoft.AspNetCore.Mvc;
using Portfolio.Application.Common.Exceptions;
using Portfolio.Domain.Exceptions;
using ApplicationValidationException = Portfolio.Application.Common.Exceptions.ValidationException;

namespace Portfolio.Api.Middleware;

/// <summary>
/// Catches every exception at the top of the pipeline and maps it to a consistent
/// application/problem+json response, per ADR 0007's exception hierarchy:
/// ValidationException -> 400, ConflictException -> 409, NotFoundException -> 404,
/// DomainException -> 422, anything unrecognized -> 500 (full detail logged
/// server-side, generic message to the client). Also the single place that decides
/// log level per exception type — see Phase 4's LoggingBehavior for why that
/// responsibility lives here rather than being split across the pipeline.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title) = exception switch
        {
            ApplicationValidationException => (StatusCodes.Status400BadRequest, "Validation Failed"),
            ConflictException => (StatusCodes.Status409Conflict, "Conflict"),
            NotFoundException => (StatusCodes.Status404NotFound, "Not Found"),
            DomainException => (StatusCodes.Status422UnprocessableEntity, "Unprocessable Entity"),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred"),
        };

        LogException(exception, statusCode);

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
        };

        if (exception is ApplicationValidationException validationException)
        {
            problemDetails.Extensions["errors"] = validationException.Errors;
        }
        else if (statusCode == StatusCodes.Status500InternalServerError)
        {
            // Never leak internal exception details for unhandled failures.
            problemDetails.Detail = "An unexpected error occurred. Please try again later.";
        }
        else
        {
            problemDetails.Detail = exception.Message;
        }

        context.Response.StatusCode = statusCode;

        // options: null falls back to the app's DI-configured JsonOptions (camelCase,
        // matching every controller response) rather than JsonSerializerOptions.Default
        // — this is documented WriteAsJsonAsync behavior, not a loss of the original
        // intent. No overload accepts just (value, contentType); every overload with a
        // contentType parameter also requires options positioned before it, with no
        // default value to skip via a named argument.
        await context.Response.WriteAsJsonAsync(problemDetails, options: null, contentType: "application/problem+json");
    }

    private void LogException(Exception exception, int statusCode)
    {
        switch (statusCode)
        {
            case StatusCodes.Status400BadRequest:
            case StatusCodes.Status404NotFound:
            case StatusCodes.Status409Conflict:
            case StatusCodes.Status422UnprocessableEntity:
                // Expected-but-notable conditions, not bugs — see the Sprint 1 TDD's
                // Logging Strategy.
                _logger.LogWarning(
                    exception,
                    "Handled {ExceptionType} as HTTP {StatusCode}",
                    exception.GetType().Name,
                    statusCode);
                break;
            default:
                _logger.LogError(exception, "Unhandled exception: {ExceptionType}", exception.GetType().Name);
                break;
        }
    }
}

/// <summary>
/// Registration helper for Program.cs — registered via app.UseExceptionHandling()
/// after Serilog's request logging, before controller routing.
/// </summary>
public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionHandling(this IApplicationBuilder app) =>
        app.UseMiddleware<ExceptionHandlingMiddleware>();
}
