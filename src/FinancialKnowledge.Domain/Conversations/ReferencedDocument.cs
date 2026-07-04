namespace FinancialKnowledge.Domain.Conversations;

public sealed record ReferencedDocument(
    Guid DocumentId,
    Guid? ChunkId,
    string FileName,
    string? SourcePage,
    double? RelevanceScore);
