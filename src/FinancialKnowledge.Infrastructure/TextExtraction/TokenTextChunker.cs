using FinancialKnowledge.Application.Ingestion;
using FinancialKnowledge.Application.Ingestion.Abstractions;
using Microsoft.Extensions.Options;

namespace FinancialKnowledge.Infrastructure.TextExtraction;

public sealed class TokenTextChunker : ITextChunker
{
    private readonly ChunkingOptions _options;

    public TokenTextChunker(IOptions<ChunkingOptions> options)
    {
        _options = options.Value;
    }

    public IReadOnlyCollection<TextChunk> Split(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return [];
        }

        var words = text
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (words.Length == 0)
        {
            return [];
        }

        var chunkSize = Math.Max(1, _options.ChunkSizeTokens);
        var overlap = Math.Clamp(_options.ChunkOverlapTokens, 0, chunkSize - 1);
        var step = chunkSize - overlap;
        var chunks = new List<TextChunk>();

        for (var start = 0; start < words.Length; start += step)
        {
            var selectedWords = words
                .Skip(start)
                .Take(chunkSize)
                .ToArray();

            if (selectedWords.Length == 0)
            {
                break;
            }

            chunks.Add(new TextChunk(
                chunks.Count,
                string.Join(' ', selectedWords),
                selectedWords.Length));

            if (start + selectedWords.Length >= words.Length)
            {
                break;
            }
        }

        return chunks;
    }
}
