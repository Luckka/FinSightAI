using FinancialKnowledge.Application.Ingestion;
using FinancialKnowledge.Infrastructure.TextExtraction;
using Microsoft.Extensions.Options;

namespace FinancialKnowledge.IntegrationTests.Infrastructure;

public sealed class TokenTextChunkerTests
{
    [Fact]
    public void Split_WithOverlap_CreatesStableChunks()
    {
        var chunker = new TokenTextChunker(Options.Create(new ChunkingOptions
        {
            ChunkSizeTokens = 3,
            ChunkOverlapTokens = 1
        }));

        var chunks = chunker.Split("one two three four five").ToArray();

        Assert.Equal(2, chunks.Length);
        Assert.Equal("one two three", chunks[0].Content);
        Assert.Equal("three four five", chunks[1].Content);
    }
}
