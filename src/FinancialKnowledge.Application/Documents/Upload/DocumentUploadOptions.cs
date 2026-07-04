namespace FinancialKnowledge.Application.Documents.Upload;

public sealed class DocumentUploadOptions
{
    public const string SectionName = "DocumentUpload";

    public long MaximumFileSizeBytes { get; init; } = 25 * 1024 * 1024;

    public IReadOnlyCollection<string> AllowedContentTypes { get; init; } =
    [
        "application/pdf",
        "text/plain",
        "text/csv",
        "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
    ];
}
