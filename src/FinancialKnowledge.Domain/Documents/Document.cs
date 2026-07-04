using FinancialKnowledge.Domain.Common;

namespace FinancialKnowledge.Domain.Documents;

public sealed class Document : Entity
{
    private readonly List<DocumentChunk> _chunks = [];

    private Document(
        Guid id,
        string fileName,
        string contentType,
        long sizeInBytes,
        string storagePath,
        DateTimeOffset uploadedAtUtc)
        : base(id)
    {
        FileName = fileName;
        ContentType = contentType;
        SizeInBytes = sizeInBytes;
        StoragePath = storagePath;
        UploadedAtUtc = uploadedAtUtc;
        Status = DocumentStatus.Uploaded;
    }

    public string FileName { get; private set; }

    public string ContentType { get; private set; }

    public long SizeInBytes { get; private set; }

    public string StoragePath { get; private set; }

    public DocumentStatus Status { get; private set; }

    public DateTimeOffset UploadedAtUtc { get; private set; }

    public DateTimeOffset? ProcessingStartedAtUtc { get; private set; }

    public DateTimeOffset? IndexedAtUtc { get; private set; }

    public DateTimeOffset? FailedAtUtc { get; private set; }

    public string? FailureReason { get; private set; }

    public IReadOnlyCollection<DocumentChunk> Chunks => _chunks.AsReadOnly();

    public static Result<Document> Create(
        string fileName,
        string contentType,
        long sizeInBytes,
        string storagePath,
        DateTimeOffset? uploadedAtUtc = null)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return Result.Failure<Document>(
                Error.Validation("Document.FileNameRequired", "Document file name is required."));
        }

        if (string.IsNullOrWhiteSpace(contentType))
        {
            return Result.Failure<Document>(
                Error.Validation("Document.ContentTypeRequired", "Document content type is required."));
        }

        if (sizeInBytes <= 0)
        {
            return Result.Failure<Document>(
                Error.Validation("Document.InvalidSize", "Document size must be greater than zero."));
        }

        if (string.IsNullOrWhiteSpace(storagePath))
        {
            return Result.Failure<Document>(
                Error.Validation("Document.StoragePathRequired", "Document storage path is required."));
        }

        var document = new Document(
            Guid.NewGuid(),
            fileName.Trim(),
            contentType.Trim(),
            sizeInBytes,
            storagePath.Trim(),
            uploadedAtUtc ?? DateTimeOffset.UtcNow);

        return Result.Success(document);
    }

    public Result MarkProcessing(DateTimeOffset? startedAtUtc = null)
    {
        if (Status is not DocumentStatus.Uploaded and not DocumentStatus.Failed and not DocumentStatus.Indexed)
        {
            return Result.Failure(
                Error.Conflict("Document.InvalidProcessingTransition", "Only uploaded, indexed, or failed documents can start processing."));
        }

        Status = DocumentStatus.Processing;
        ProcessingStartedAtUtc = startedAtUtc ?? DateTimeOffset.UtcNow;
        IndexedAtUtc = null;
        FailedAtUtc = null;
        FailureReason = null;

        return Result.Success();
    }

    public Result MarkIndexed(DateTimeOffset? indexedAtUtc = null)
    {
        if (Status != DocumentStatus.Processing)
        {
            return Result.Failure(
                Error.Conflict("Document.InvalidIndexedTransition", "Only processing documents can be marked as indexed."));
        }

        if (_chunks.Count == 0)
        {
            return Result.Failure(
                Error.Conflict("Document.NoChunks", "A document cannot be marked as indexed without chunks."));
        }

        Status = DocumentStatus.Indexed;
        IndexedAtUtc = indexedAtUtc ?? DateTimeOffset.UtcNow;
        FailedAtUtc = null;
        FailureReason = null;

        return Result.Success();
    }

    public Result MarkFailed(string failureReason, DateTimeOffset? failedAtUtc = null)
    {
        if (string.IsNullOrWhiteSpace(failureReason))
        {
            return Result.Failure(
                Error.Validation("Document.FailureReasonRequired", "Failure reason is required."));
        }

        Status = DocumentStatus.Failed;
        FailedAtUtc = failedAtUtc ?? DateTimeOffset.UtcNow;
        FailureReason = failureReason.Trim();

        return Result.Success();
    }

    public Result AddChunk(DocumentChunk chunk)
    {
        if (chunk.DocumentId != Id)
        {
            return Result.Failure(
                Error.Validation("Document.ChunkDocumentMismatch", "Chunk belongs to a different document."));
        }

        if (_chunks.Any(existing => existing.ChunkIndex == chunk.ChunkIndex))
        {
            return Result.Failure(
                Error.Conflict("Document.DuplicateChunkIndex", "A chunk with the same index already exists for this document."));
        }

        _chunks.Add(chunk);
        return Result.Success();
    }

    public void ClearChunks() => _chunks.Clear();
}
