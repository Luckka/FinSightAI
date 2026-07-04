namespace FinancialKnowledge.Application.Ingestion.Abstractions;

public interface ITextExtractor
{
    Task<string> ExtractAsync(
        Stream content,
        string fileName,
        string contentType,
        CancellationToken cancellationToken);
}
