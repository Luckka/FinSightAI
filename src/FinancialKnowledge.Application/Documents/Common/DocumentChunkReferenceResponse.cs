namespace FinancialKnowledge.Application.Documents.Common;

public sealed record DocumentChunkReferenceResponse(
    Guid ChunkId,
    int ChunkIndex,
    string? SourcePage,
    int TokenCount,
    DateTimeOffset CreatedAtUtc);
