using FinancialKnowledge.Application.Documents.Abstractions;
using FinancialKnowledge.Application.Documents.Common;
using FinancialKnowledge.Domain.Common;

namespace FinancialKnowledge.Application.Documents.Get;

public sealed class GetDocumentByIdUseCase
{
    private readonly IDocumentRepository _documentRepository;

    public GetDocumentByIdUseCase(IDocumentRepository documentRepository)
    {
        _documentRepository = documentRepository;
    }

    public async Task<Result<DocumentDetailsResponse>> ExecuteAsync(
        Guid documentId,
        CancellationToken cancellationToken = default)
    {
        if (documentId == Guid.Empty)
        {
            return Result.Failure<DocumentDetailsResponse>(
                Error.Validation("Document.IdRequired", "Document id is required."));
        }

        var document = await _documentRepository.GetByIdAsync(documentId, cancellationToken);
        if (document is null)
        {
            return Result.Failure<DocumentDetailsResponse>(
                Error.NotFound("Document.NotFound", "Document was not found."));
        }

        return Result.Success(DocumentMapper.ToDetails(document));
    }
}
