using Microsoft.AspNetCore.Mvc;

namespace Shield.Api.Validation;

public static class ApiValidationProblem
{
    public static BadRequestObjectResult BadRequest(
        ControllerBase controller,
        string title,
        IReadOnlyCollection<string> errors)
    {
        return controller.BadRequest(new ProblemDetails
        {
            Title = title,
            Status = StatusCodes.Status400BadRequest,
            Detail = string.Join(" ", errors)
        });
    }
}
