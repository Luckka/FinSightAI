using FinancialKnowledge.Domain.Common;

namespace FinancialKnowledge.Domain.Documents;

public sealed class DocumentChunk : Entity
{
    private DocumentChunk(
        Guid id,
        Guid documentId,
        int chunkIndex,
        string content,
        int tokenCount,
        float[] embedding,
        string? sourcePage,
        DateTimeOffset createdAtUtc)
        : base(id)
    {
        DocumentId = documentId;
        ChunkIndex = chunkIndex;
        Content = content;
        TokenCount = tokenCount;
        Embedding = embedding;
        SourcePage = sourcePage;
        CreatedAtUtc = createdAtUtc;
    }

    public Guid DocumentId { get; private set; }

    public int ChunkIndex { get; private set; }

    public string Content { get; private set; }

    public int TokenCount { get; private set; }

    public float[] Embedding { get; private set; }

    public string? SourcePage { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public static Result<DocumentChunk> Create(
        Guid documentId,
        int chunkIndex,
        string content,
        int tokenCount,
        IReadOnlyList<float>? embedding = null,
        string? sourcePage = null,
        DateTimeOffset? createdAtUtc = null)
    {
        if (documentId == Guid.Empty)
        {
            return Result.Failure<DocumentChunk>(
                Error.Validation("DocumentChunk.DocumentIdRequired", "Document id is required."));
        }

        if (chunkIndex < 0)
        {
            return Result.Failure<DocumentChunk>(
                Error.Validation("DocumentChunk.InvalidIndex", "Chunk index cannot be negative."));
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            return Result.Failure<DocumentChunk>(
                Error.Validation("DocumentChunk.ContentRequired", "Chunk content is required."));
        }

        if (tokenCount <= 0)
        {
            return Result.Failure<DocumentChunk>(
                Error.Validation("DocumentChunk.InvalidTokenCount", "Token count must be greater than zero."));
        }

        if (embedding is { Count: 0 })
        {
            return Result.Failure<DocumentChunk>(
                Error.Validation("DocumentChunk.InvalidEmbedding", "Embedding cannot be empty when provided."));
        }

        var chunk = new DocumentChunk(
            Guid.NewGuid(),
            documentId,
            chunkIndex,
            content.Trim(),
            tokenCount,
            embedding?.ToArray() ?? [],
            string.IsNullOrWhiteSpace(sourcePage) ? null : sourcePage.Trim(),
            createdAtUtc ?? DateTimeOffset.UtcNow);

        return Result.Success(chunk);
    }
}
