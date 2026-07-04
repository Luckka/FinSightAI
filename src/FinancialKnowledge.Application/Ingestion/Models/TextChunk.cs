namespace FinancialKnowledge.Application.Ingestion;

public sealed record TextChunk(
    int Index,
    string Content,
    int TokenCount,
    string? SourcePage = null);
