namespace FinancialKnowledge.Application.Chat.Abstractions;

public interface IVectorSearchService
{
    Task<IReadOnlyCollection<RetrievedChunk>> SearchAsync(
        string question,
        IReadOnlyList<float> questionEmbedding,
        int maxResults,
        CancellationToken cancellationToken);
}
