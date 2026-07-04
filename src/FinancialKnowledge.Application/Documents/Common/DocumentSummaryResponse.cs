using FinancialKnowledge.Domain.Documents;

namespace FinancialKnowledge.Application.Documents.Common;

public sealed record DocumentSummaryResponse(
    Guid DocumentId,
    string FileName,
    string ContentType,
    long SizeInBytes,
    DocumentStatus Status,
    DateTimeOffset UploadedAtUtc,
    DateTimeOffset? IndexedAtUtc,
    DateTimeOffset? FailedAtUtc);
