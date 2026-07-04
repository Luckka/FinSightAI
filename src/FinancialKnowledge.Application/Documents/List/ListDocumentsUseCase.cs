using FinancialKnowledge.Application.Documents.Abstractions;
using FinancialKnowledge.Application.Documents.Common;

namespace FinancialKnowledge.Application.Documents.List;

public sealed class ListDocumentsUseCase
{
    private readonly IDocumentRepository _documentRepository;

    public ListDocumentsUseCase(IDocumentRepository documentRepository)
    {
        _documentRepository = documentRepository;
    }

    public async Task<IReadOnlyCollection<DocumentSummaryResponse>> ExecuteAsync(
        CancellationToken cancellationToken = default)
    {
        var documents = await _documentRepository.ListAsync(cancellationToken);

        return documents
            .OrderByDescending(document => document.UploadedAtUtc)
            .Select(DocumentMapper.ToSummary)
            .ToArray();
    }
}
