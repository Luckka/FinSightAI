using FinancialKnowledge.Application.Documents;
using FinancialKnowledge.Application.Documents.Abstractions;
using FinancialKnowledge.Application.Ingestion.Abstractions;
using FinancialKnowledge.Domain.Common;
using FinancialKnowledge.Domain.Documents;

namespace FinancialKnowledge.Application.Ingestion;

public sealed class IngestDocumentUseCase
{
    private readonly IDocumentRepository _documentRepository;
    private readonly IFileStorage _fileStorage;
    private readonly ITextExtractor _textExtractor;
    private readonly ITextChunker _textChunker;
    private readonly IEmbeddingService _embeddingService;

    public IngestDocumentUseCase(
        IDocumentRepository documentRepository,
        IFileStorage fileStorage,
        ITextExtractor textExtractor,
        ITextChunker textChunker,
        IEmbeddingService embeddingService)
    {
        _documentRepository = documentRepository;
        _fileStorage = fileStorage;
        _textExtractor = textExtractor;
        _textChunker = textChunker;
        _embeddingService = embeddingService;
    }

    public async Task<Result> ExecuteAsync(
        IngestionMessage message,
        CancellationToken cancellationToken = default)
    {
        var document = await _documentRepository.GetByIdAsync(message.DocumentId, cancellationToken);
        if (document is null)
        {
            return Result.Failure(Error.NotFound("Document.NotFound", "Document was not found."));
        }

        var processingResult = document.MarkProcessing();
        if (processingResult.IsFailure)
        {
            return processingResult;
        }

        document.ClearChunks();
        await _documentRepository.UpdateAsync(document, cancellationToken);

        try
        {
            await using var stream = await _fileStorage.OpenReadAsync(document.StoragePath, cancellationToken);
            var text = await _textExtractor.ExtractAsync(
                stream,
                document.FileName,
                document.ContentType,
                cancellationToken);

            var chunks = _textChunker.Split(text);
            if (chunks.Count == 0)
            {
                var failed = document.MarkFailed("No indexable text was extracted from the document.");
                await _documentRepository.UpdateAsync(document, cancellationToken);
                return failed.IsFailure ? failed : Result.Failure(Error.Validation("Ingestion.EmptyText", "No indexable text was extracted from the document."));
            }

            foreach (var chunk in chunks)
            {
                var embedding = await _embeddingService.GenerateEmbeddingAsync(chunk.Content, cancellationToken);

                var documentChunk = DocumentChunk.Create(
                    document.Id,
                    chunk.Index,
                    chunk.Content,
                    chunk.TokenCount,
                    embedding,
                    chunk.SourcePage);

                if (documentChunk.IsFailure)
                {
                    document.MarkFailed(documentChunk.Error.Message);
                    await _documentRepository.UpdateAsync(document, cancellationToken);
                    return Result.Failure(documentChunk.Error);
                }

                var addChunkResult = document.AddChunk(documentChunk.Value);
                if (addChunkResult.IsFailure)
                {
                    document.MarkFailed(addChunkResult.Error.Message);
                    await _documentRepository.UpdateAsync(document, cancellationToken);
                    return addChunkResult;
                }
            }

            var indexedResult = document.MarkIndexed();
            await _documentRepository.UpdateAsync(document, cancellationToken);
            return indexedResult;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            document.MarkFailed(exception.Message);
            await _documentRepository.UpdateAsync(document, cancellationToken);
            return Result.Failure(Error.Validation("Ingestion.Failed", exception.Message));
        }
    }
}
