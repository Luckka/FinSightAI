using FinancialKnowledge.Application.Documents;

namespace FinancialKnowledge.Application.Documents.Abstractions;

public interface IIngestionQueueReader
{
    IAsyncEnumerable<IngestionMessage> ReadAllAsync(CancellationToken cancellationToken);
}
