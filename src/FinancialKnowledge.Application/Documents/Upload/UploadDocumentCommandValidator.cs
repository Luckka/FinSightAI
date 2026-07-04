using FluentValidation;

namespace FinancialKnowledge.Application.Documents.Upload;

public sealed class UploadDocumentCommandValidator : AbstractValidator<UploadDocumentCommand>
{
    public UploadDocumentCommandValidator(DocumentUploadOptions options)
    {
        RuleFor(command => command.FileName)
            .NotEmpty()
            .MaximumLength(255)
            .Must(BeSafeFileName)
            .WithMessage("File name contains invalid path characters.");

        RuleFor(command => command.ContentType)
            .NotEmpty()
            .Must(contentType => options.AllowedContentTypes.Contains(contentType, StringComparer.OrdinalIgnoreCase))
            .WithMessage("File content type is not allowed.");

        RuleFor(command => command.SizeInBytes)
            .GreaterThan(0)
            .LessThanOrEqualTo(options.MaximumFileSizeBytes)
            .WithMessage($"File size must be greater than zero and no larger than {options.MaximumFileSizeBytes} bytes.");

        RuleFor(command => command.Content)
            .NotNull()
            .Must(stream => stream.CanRead)
            .WithMessage("File content stream must be readable.");

        RuleFor(command => command.CorrelationId)
            .NotEmpty()
            .MaximumLength(128);
    }

    private static bool BeSafeFileName(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return false;
        }

        var trimmed = fileName.Trim();
        return trimmed == Path.GetFileName(trimmed)
            && trimmed.IndexOfAny(Path.GetInvalidFileNameChars()) < 0;
    }
}
