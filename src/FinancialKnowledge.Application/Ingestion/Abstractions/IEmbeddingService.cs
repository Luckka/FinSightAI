namespace FinancialKnowledge.Application.Ingestion.Abstractions;

public interface IEmbeddingService
{
    Task<IReadOnlyList<float>> GenerateEmbeddingAsync(
        string input,
        CancellationToken cancellationToken);
}
