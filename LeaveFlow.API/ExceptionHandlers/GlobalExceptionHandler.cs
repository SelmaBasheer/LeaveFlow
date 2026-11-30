using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LeaveFlow.API.ExceptionHandlers;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken
    )
    {
        var (status, code, message) = exception switch
        {
            DbUpdateConcurrencyException => (
                StatusCodes.Status409Conflict,
                "Db.Concurrency",
                "The record was modified. Please try again."
            ),

            SqlException { Number: 1205 } => (
                StatusCodes.Status409Conflict,
                "Db.Deadlock",
                "Please try again."
            ),

            DbUpdateException { InnerException: SqlException { Number: 1205 } } => (
                StatusCodes.Status409Conflict,
                "Db.Deadlock",
                "Please try again."
            ),

            _ => (
                StatusCodes.Status500InternalServerError,
                "Server.Error",
                "An unexpected error occurred."
            ),
        };

        if (status >= 500)
        {
            logger.LogError(exception, "Unhandled: {Code}", code);
        }
        else
        {
            logger.LogWarning(exception, "Handled: {Code}", code);
        }

        var problemDetails = new ProblemDetails
        {
            Status = status,
            Title = code,
            Detail = message,
        };

        problemDetails.Extensions["code"] = code;

        httpContext.Response.StatusCode = status;

        await httpContext.Response.WriteAsJsonAsync(
            problemDetails,
            options: null,
            contentType: "application/problem+json",
            cancellationToken: cancellationToken
        );

        return true;
    }
}
