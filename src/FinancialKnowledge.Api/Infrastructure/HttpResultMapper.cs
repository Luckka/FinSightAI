using FinancialKnowledge.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace FinancialKnowledge.Api.Infrastructure;

internal static class HttpResultMapper
{
    public static IActionResult ToActionResult<TValue>(
        this Result<TValue> result,
        ControllerBase controller)
    {
        if (result.IsSuccess)
        {
            return controller.Ok(result.Value);
        }

        return result.Error.Code switch
        {
            var code when code.Contains("NotFound", StringComparison.OrdinalIgnoreCase) =>
                controller.NotFound(ToProblem(result.Error)),
            var code when code.Contains("Conflict", StringComparison.OrdinalIgnoreCase) ||
                code.Contains("Invalid", StringComparison.OrdinalIgnoreCase) =>
                controller.Conflict(ToProblem(result.Error)),
            _ => controller.BadRequest(ToProblem(result.Error))
        };
    }

    private static ProblemDetails ToProblem(Error error)
    {
        return new ProblemDetails
        {
            Title = error.Code,
            Detail = error.Message
        };
    }
}
