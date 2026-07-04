namespace FinancialKnowledge.Application.Chat;

public sealed record RetrievedChunk(
    Guid DocumentId,
    Guid ChunkId,
    string FileName,
    string Content,
    string? SourcePage,
    double Score);
