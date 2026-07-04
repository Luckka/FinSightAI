using FinancialKnowledge.Domain.Documents;

namespace FinancialKnowledge.Application.Documents.Abstractions;

public interface IDocumentRepository
{
    Task AddAsync(Document document, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<Document>> ListAsync(CancellationToken cancellationToken);

    Task<Document?> GetByIdAsync(Guid documentId, CancellationToken cancellationToken);

    Task UpdateAsync(Document document, CancellationToken cancellationToken);
}
