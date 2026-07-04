using FinancialKnowledge.Domain.Documents;

namespace FinancialKnowledge.Application.Documents.Upload;

public sealed record UploadDocumentResponse(
    Guid DocumentId,
    string FileName,
    string ContentType,
    long SizeInBytes,
    string StoragePath,
    DocumentStatus Status,
    DateTimeOffset UploadedAtUtc);
