namespace FinancialKnowledge.Application.Documents;

public sealed record IngestionMessage(
    Guid DocumentId,
    string CorrelationId,
    DateTimeOffset EnqueuedAtUtc);
