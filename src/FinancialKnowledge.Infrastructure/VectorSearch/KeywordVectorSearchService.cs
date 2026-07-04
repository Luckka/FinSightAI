using FinancialKnowledge.Application.Chat;
using FinancialKnowledge.Application.Chat.Abstractions;
using FinancialKnowledge.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FinancialKnowledge.Infrastructure.VectorSearch;

public sealed class KeywordVectorSearchService : IVectorSearchService
{
    private readonly FinancialKnowledgeDbContext _dbContext;

    public KeywordVectorSearchService(FinancialKnowledgeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyCollection<RetrievedChunk>> SearchAsync(
        string question,
        IReadOnlyList<float> questionEmbedding,
        int maxResults,
        CancellationToken cancellationToken)
    {
        var terms = question
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(term => term.Length > 2)
            .Select(term => term.ToLowerInvariant())
            .Distinct()
            .ToArray();

        var documents = await _dbContext.Documents
            .AsNoTracking()
            .Include(document => document.Chunks)
            .ToListAsync(cancellationToken);

        return documents
            .SelectMany(document => document.Chunks.Select(chunk =>
            {
                var keywordScore = terms.Length == 0
                    ? 0
                    : terms.Count(term => chunk.Content.Contains(term, StringComparison.OrdinalIgnoreCase)) / (double)terms.Length;

                var vectorScore = CosineSimilarity(questionEmbedding, chunk.Embedding);
                var score = Math.Max(keywordScore, vectorScore);

                return new RetrievedChunk(
                    document.Id,
                    chunk.Id,
                    document.FileName,
                    chunk.Content,
                    chunk.SourcePage,
                    score);
            }))
            .Where(chunk => chunk.Score > 0)
            .OrderByDescending(chunk => chunk.Score)
            .ThenBy(chunk => chunk.FileName)
            .Take(maxResults)
            .ToArray();
    }

    private static double CosineSimilarity(IReadOnlyList<float> left, IReadOnlyList<float> right)
    {
        if (left.Count == 0 || right.Count == 0)
        {
            return 0;
        }

        var length = Math.Min(left.Count, right.Count);
        double dot = 0;
        double leftMagnitude = 0;
        double rightMagnitude = 0;

        for (var index = 0; index < length; index++)
        {
            dot += left[index] * right[index];
            leftMagnitude += left[index] * left[index];
            rightMagnitude += right[index] * right[index];
        }

        if (leftMagnitude == 0 || rightMagnitude == 0)
        {
            return 0;
        }

        return dot / (Math.Sqrt(leftMagnitude) * Math.Sqrt(rightMagnitude));
    }
}
