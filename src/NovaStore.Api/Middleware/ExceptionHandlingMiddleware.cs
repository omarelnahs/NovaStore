using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NovaStore.BuildingBlocks.Exceptions;

namespace NovaStore.Api.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            _logger.LogInformation(
                "Request was cancelled by the client. TraceId: {TraceId}",
                context.TraceIdentifier);

            if (!context.Response.HasStarted)
            {
                context.Response.StatusCode = 499;
            }
        }
        catch (Exception exception)
        {
            var (statusCode, message) = exception switch
            {
                UnauthorizedException =>
                    (StatusCodes.Status401Unauthorized, exception.Message),

                ForbiddenException =>
                    (StatusCodes.Status403Forbidden, exception.Message),

                ConflictException =>
                    (StatusCodes.Status409Conflict, exception.Message),

                DomainException =>
                    (StatusCodes.Status409Conflict, exception.Message),

                NotFoundException =>
                    (StatusCodes.Status404NotFound, exception.Message),

                ValidationException =>
                    (StatusCodes.Status400BadRequest, exception.Message),

                ArgumentException =>
                    (StatusCodes.Status400BadRequest, exception.Message),

                DbUpdateConcurrencyException =>
                    (StatusCodes.Status409Conflict,
                     "The resource was modified by another request. Please retry."),

                DbUpdateException dbEx when dbEx.InnerException is SqlException sqlEx &&
                    (sqlEx.Number == 2601 || sqlEx.Number == 2627) =>
                    (StatusCodes.Status409Conflict,
                     "A resource with the same unique value already exists."),

                _ =>
                    (StatusCodes.Status500InternalServerError,
                     "An unexpected error occurred.")
            };

            if (statusCode >= StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(
                    exception,
                    "An unhandled exception occurred. TraceId: {TraceId}",
                    context.TraceIdentifier);
            }
            else
            {
                _logger.LogWarning(
                    exception,
                    "Request failed with status code {StatusCode}: {Message}. TraceId: {TraceId}",
                    statusCode,
                    message,
                    context.TraceIdentifier);
            }

            if (context.Response.HasStarted)
                throw;

            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(new
            {
                statusCode,
                message,
                traceId = context.TraceIdentifier
            });
        }
    }
}
