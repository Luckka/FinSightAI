using FinancialKnowledge.Domain.Documents;

namespace FinancialKnowledge.Application.Documents.Common;

public sealed record DocumentDetailsResponse(
    Guid DocumentId,
    string FileName,
    string ContentType,
    long SizeInBytes,
    string StoragePath,
    DocumentStatus Status,
    DateTimeOffset UploadedAtUtc,
    DateTimeOffset? ProcessingStartedAtUtc,
    DateTimeOffset? IndexedAtUtc,
    DateTimeOffset? FailedAtUtc,
    string? FailureReason,
    IReadOnlyCollection<DocumentChunkReferenceResponse> Chunks);
