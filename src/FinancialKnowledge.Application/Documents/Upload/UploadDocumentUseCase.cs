using FinancialKnowledge.Application.Common.Abstractions;
using FinancialKnowledge.Application.Common.Validation;
using FinancialKnowledge.Application.Documents.Abstractions;
using FinancialKnowledge.Domain.Common;
using FinancialKnowledge.Domain.Documents;

namespace FinancialKnowledge.Application.Documents.Upload;

public sealed class UploadDocumentUseCase
{
    private readonly IDocumentRepository _documentRepository;
    private readonly IFileStorage _fileStorage;
    private readonly IIngestionQueue _ingestionQueue;
    private readonly IClock _clock;
    private readonly UploadDocumentCommandValidator _validator;

    public UploadDocumentUseCase(
        IDocumentRepository documentRepository,
        IFileStorage fileStorage,
        IIngestionQueue ingestionQueue,
        IClock clock,
        UploadDocumentCommandValidator validator)
    {
        _documentRepository = documentRepository;
        _fileStorage = fileStorage;
        _ingestionQueue = ingestionQueue;
        _clock = clock;
        _validator = validator;
    }

    public async Task<Result<UploadDocumentResponse>> ExecuteAsync(
        UploadDocumentCommand command,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Result.Failure<UploadDocumentResponse>(ValidationErrorFormatter.ToError(validationResult));
        }

        var storedFile = await _fileStorage.SaveAsync(
            command.Content,
            command.FileName.Trim(),
            command.ContentType.Trim(),
            cancellationToken);

        var documentResult = Document.Create(
            command.FileName,
            command.ContentType,
            command.SizeInBytes,
            storedFile.StoragePath,
            _clock.UtcNow);

        if (documentResult.IsFailure)
        {
            return Result.Failure<UploadDocumentResponse>(documentResult.Error);
        }

        var document = documentResult.Value;
        await _documentRepository.AddAsync(document, cancellationToken);

        var ingestionMessage = new IngestionMessage(
            document.Id,
            command.CorrelationId.Trim(),
            _clock.UtcNow);

        await _ingestionQueue.PublishAsync(ingestionMessage, cancellationToken);

        var response = new UploadDocumentResponse(
            document.Id,
            document.FileName,
            document.ContentType,
            document.SizeInBytes,
            document.StoragePath,
            document.Status,
            document.UploadedAtUtc);

        return Result.Success(response);
    }
}
