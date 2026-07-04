using FinancialKnowledge.Application.Common.Abstractions;
using FinancialKnowledge.Application.Documents.Abstractions;
using FinancialKnowledge.Domain.Common;

namespace FinancialKnowledge.Application.Documents.Reprocess;

public sealed class ReprocessDocumentUseCase
{
    private readonly IDocumentRepository _documentRepository;
    private readonly IIngestionQueue _ingestionQueue;
    private readonly IClock _clock;

    public ReprocessDocumentUseCase(
        IDocumentRepository documentRepository,
        IIngestionQueue ingestionQueue,
        IClock clock)
    {
        _documentRepository = documentRepository;
        _ingestionQueue = ingestionQueue;
        _clock = clock;
    }

    public async Task<Result<ReprocessDocumentResponse>> ExecuteAsync(
        Guid documentId,
        string correlationId,
        CancellationToken cancellationToken = default)
    {
        if (documentId == Guid.Empty)
        {
            return Result.Failure<ReprocessDocumentResponse>(
                Error.Validation("Document.IdRequired", "Document id is required."));
        }

        if (string.IsNullOrWhiteSpace(correlationId))
        {
            return Result.Failure<ReprocessDocumentResponse>(
                Error.Validation("CorrelationId.Required", "Correlation id is required."));
        }

        var document = await _documentRepository.GetByIdAsync(documentId, cancellationToken);
        if (document is null)
        {
            return Result.Failure<ReprocessDocumentResponse>(
                Error.NotFound("Document.NotFound", "Document was not found."));
        }

        var enqueuedAtUtc = _clock.UtcNow;
        var message = new IngestionMessage(document.Id, correlationId.Trim(), enqueuedAtUtc);
        await _ingestionQueue.PublishAsync(message, cancellationToken);

        return Result.Success(new ReprocessDocumentResponse(
            document.Id,
            document.Status,
            message.CorrelationId,
            enqueuedAtUtc));
    }
}
