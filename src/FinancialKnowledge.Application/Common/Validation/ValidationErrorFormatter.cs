using FinancialKnowledge.Domain.Common;
using FluentValidation.Results;

namespace FinancialKnowledge.Application.Common.Validation;

internal static class ValidationErrorFormatter
{
    public static Error ToError(ValidationResult validationResult)
    {
        var message = string.Join("; ", validationResult.Errors.Select(error => error.ErrorMessage));
        return Error.Validation("Validation.Failed", message);
    }
}
