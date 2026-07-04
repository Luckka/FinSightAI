using FinancialKnowledge.Domain.Documents;

namespace FinancialKnowledge.UnitTests.Documents;

public sealed class DocumentTests
{
    [Fact]
    public void Create_WithValidMetadata_ReturnsUploadedDocument()
    {
        var result = Document.Create(
            "annual-report.pdf",
            "application/pdf",
            1024,
            "documents/annual-report.pdf");

        Assert.True(result.IsSuccess);
        Assert.Equal(DocumentStatus.Uploaded, result.Value.Status);
        Assert.Equal("annual-report.pdf", result.Value.FileName);
    }

    [Fact]
    public void MarkIndexed_WithoutChunks_ReturnsFailure()
    {
        var document = Document.Create(
            "annual-report.pdf",
            "application/pdf",
            1024,
            "documents/annual-report.pdf").Value;

        document.MarkProcessing();

        var result = document.MarkIndexed();

        Assert.True(result.IsFailure);
        Assert.Equal(DocumentStatus.Processing, document.Status);
    }

    [Fact]
    public void MarkIndexed_WithChunks_UpdatesStatus()
    {
        var document = Document.Create(
            "annual-report.pdf",
            "application/pdf",
            1024,
            "documents/annual-report.pdf").Value;

        var chunk = DocumentChunk.Create(
            document.Id,
            0,
            "Revenue increased year over year.",
            6).Value;

        document.MarkProcessing();
        document.AddChunk(chunk);

        var result = document.MarkIndexed();

        Assert.True(result.IsSuccess);
        Assert.Equal(DocumentStatus.Indexed, document.Status);
        Assert.NotNull(document.IndexedAtUtc);
    }

    [Fact]
    public void AddChunk_ForDifferentDocument_ReturnsFailure()
    {
        var document = Document.Create(
            "annual-report.pdf",
            "application/pdf",
            1024,
            "documents/annual-report.pdf").Value;

        var chunk = DocumentChunk.Create(
            Guid.NewGuid(),
            0,
            "Revenue increased year over year.",
            6).Value;

        var result = document.AddChunk(chunk);

        Assert.True(result.IsFailure);
        Assert.Empty(document.Chunks);
    }

    [Fact]
    public void MarkProcessing_FromIndexedDocument_AllowsReprocessing()
    {
        var document = Document.Create(
            "annual-report.pdf",
            "application/pdf",
            1024,
            "documents/annual-report.pdf").Value;

        var chunk = DocumentChunk.Create(
            document.Id,
            0,
            "Revenue increased year over year.",
            6).Value;

        document.MarkProcessing();
        document.AddChunk(chunk);
        document.MarkIndexed();

        var result = document.MarkProcessing();

        Assert.True(result.IsSuccess);
        Assert.Equal(DocumentStatus.Processing, document.Status);
        Assert.Null(document.IndexedAtUtc);
    }
}
