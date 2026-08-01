using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OrderService.Domain.Shared;

namespace OrderService.Api.Middleware;

internal sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(
            exception,
            "An unhandled exception occurred. TraceId: {TraceId}",
            httpContext.TraceIdentifier);

        ProblemDetails problemDetails =
            exception switch
            {
                ValidationException validationException =>
                    CreateValidationProblemDetails(
                        httpContext,
                        validationException),

                DomainException domainException =>
                    new ProblemDetails
                    {
                        Status = StatusCodes.Status400BadRequest,
                        Title = "Domain rule violation",
                        Detail = domainException.Message,
                        Instance = httpContext.Request.Path
                    },

                _ =>
                    new ProblemDetails
                    {
                        Status =
                            StatusCodes.Status500InternalServerError,
                        Title = "Internal server error",
                        Detail =
                            "An unexpected error occurred.",
                        Instance = httpContext.Request.Path
                    }
            };

        problemDetails.Extensions["traceId"] =
            httpContext.TraceIdentifier;

        httpContext.Response.StatusCode =
            problemDetails.Status
            ?? StatusCodes.Status500InternalServerError;

        await httpContext.Response.WriteAsJsonAsync(
            problemDetails,
            cancellationToken);

        return true;
    }

    private static ProblemDetails CreateValidationProblemDetails(
        HttpContext httpContext,
        ValidationException exception)
    {
        Dictionary<string, string[]> errors = exception.Errors
            .GroupBy(error => error.PropertyName)
            .ToDictionary(
                group => group.Key,
                group => group
                    .Select(error => error.ErrorMessage)
                    .Distinct()
                    .ToArray());

        return new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Validation failed",
            Detail =
                "One or more validation errors occurred.",
            Instance = httpContext.Request.Path
        };
    }
}