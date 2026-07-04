namespace FinancialKnowledge.Application.Chat;

public sealed record ChatSource(
    Guid DocumentId,
    Guid ChunkId,
    string FileName,
    string? SourcePage,
    double Score,
    string Excerpt);
