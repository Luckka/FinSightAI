namespace FinancialKnowledge.Application.Documents.Abstractions;

public interface IIngestionQueue
{
    Task PublishAsync(IngestionMessage message, CancellationToken cancellationToken);
}
