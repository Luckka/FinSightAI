using FinancialKnowledge.Domain.Documents;

namespace FinancialKnowledge.Application.Documents.Reprocess;

public sealed record ReprocessDocumentResponse(
    Guid DocumentId,
    DocumentStatus Status,
    string CorrelationId,
    DateTimeOffset EnqueuedAtUtc);
