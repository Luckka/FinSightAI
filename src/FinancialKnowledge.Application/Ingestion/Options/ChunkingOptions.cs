namespace FinancialKnowledge.Application.Ingestion;

public sealed class ChunkingOptions
{
    public const string SectionName = "Chunking";

    public int ChunkSizeTokens { get; init; } = 600;

    public int ChunkOverlapTokens { get; init; } = 80;
}
