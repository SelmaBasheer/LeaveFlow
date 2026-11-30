using LeaveFlow.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace LeaveFlow.API.Extensions;

public static class ResultExtensions
{
    public static IActionResult ToActionResult<T>(this Result<T> result)
    {
        return result.IsSuccess ? new OkObjectResult(result.Value) : ToErrorResult(result.Error);
    }

    public static IActionResult ToActionResult(this Result result)
    {
        return result.IsSuccess ? new NoContentResult() : ToErrorResult(result.Error);
    }

    public static IActionResult ToCreatedResult<T>(this Result<T> result)
    {
        return result.IsSuccess
            ? new ObjectResult(result.Value) { StatusCode = StatusCodes.Status201Created }
            : ToErrorResult(result.Error);
    }

    private static ObjectResult ToErrorResult(Error error)
    {
        var statusCode = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,

            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,

            ErrorType.Forbidden => StatusCodes.Status403Forbidden,

            ErrorType.NotFound => StatusCodes.Status404NotFound,

            ErrorType.Conflict => StatusCodes.Status409Conflict,

            _ => StatusCodes.Status500InternalServerError,
        };

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = error.Type.ToString(),
            Detail =
                statusCode == StatusCodes.Status500InternalServerError
                    ? "An unexpected error occurred."
                    : error.Message,
        };

        problemDetails.Extensions["code"] = error.Code;

        return new ObjectResult(problemDetails)
        {
            StatusCode = statusCode,
            ContentTypes = { "application/problem+json" },
        };
    }
}
