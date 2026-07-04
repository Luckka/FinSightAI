using FinancialKnowledge.Application.Chat.Abstractions;
using FinancialKnowledge.Application.Ingestion.Abstractions;

namespace FinancialKnowledge.Application.Chat.Agents;

public sealed class ResearchAgent
{
    private readonly IEmbeddingService _embeddingService;
    private readonly IVectorSearchService _vectorSearchService;

    public ResearchAgent(
        IEmbeddingService embeddingService,
        IVectorSearchService vectorSearchService)
    {
        _embeddingService = embeddingService;
        _vectorSearchService = vectorSearchService;
    }

    public async Task<ResearchResult> ResearchAsync(
        string question,
        int maxSources,
        CancellationToken cancellationToken)
    {
        var embedding = await _embeddingService.GenerateEmbeddingAsync(question, cancellationToken);
        var chunks = await _vectorSearchService.SearchAsync(question, embedding, maxSources, cancellationToken);

        if (chunks.Count == 0)
        {
            return new ResearchResult([], ["No relevant document context was found."]);
        }

        return new ResearchResult(chunks, []);
    }
}
