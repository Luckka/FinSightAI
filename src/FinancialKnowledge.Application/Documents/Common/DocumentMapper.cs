using FinancialKnowledge.Domain.Documents;

namespace FinancialKnowledge.Application.Documents.Common;

internal static class DocumentMapper
{
    public static DocumentSummaryResponse ToSummary(Document document)
    {
        return new DocumentSummaryResponse(
            document.Id,
            document.FileName,
            document.ContentType,
            document.SizeInBytes,
            document.Status,
            document.UploadedAtUtc,
            document.IndexedAtUtc,
            document.FailedAtUtc);
    }

    public static DocumentDetailsResponse ToDetails(Document document)
    {
        var chunks = document.Chunks
            .OrderBy(chunk => chunk.ChunkIndex)
            .Select(chunk => new DocumentChunkReferenceResponse(
                chunk.Id,
                chunk.ChunkIndex,
                chunk.SourcePage,
                chunk.TokenCount,
                chunk.CreatedAtUtc))
            .ToArray();

        return new DocumentDetailsResponse(
            document.Id,
            document.FileName,
            document.ContentType,
            document.SizeInBytes,
            document.StoragePath,
            document.Status,
            document.UploadedAtUtc,
            document.ProcessingStartedAtUtc,
            document.IndexedAtUtc,
            document.FailedAtUtc,
            document.FailureReason,
            chunks);
    }
}
