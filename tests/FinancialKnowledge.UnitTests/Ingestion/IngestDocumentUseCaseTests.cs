using FinancialKnowledge.Application.Documents;
using FinancialKnowledge.Application.Documents.Abstractions;
using FinancialKnowledge.Application.Ingestion;
using FinancialKnowledge.Application.Ingestion.Abstractions;
using FinancialKnowledge.Domain.Documents;

namespace FinancialKnowledge.UnitTests.Ingestion;

public sealed class IngestDocumentUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_WithExtractedText_AddsChunksAndMarksDocumentIndexed()
    {
        var document = Document.Create("report.txt", "text/plain", 10, "documents/report.txt").Value;
        var repository = new FakeDocumentRepository([document]);
        var useCase = new IngestDocumentUseCase(
            repository,
            new FakeFileStorage("Revenue increased. Risk decreased."),
            new FakeTextExtractor("Revenue increased. Risk decreased."),
            new FakeTextChunker([new TextChunk(0, "Revenue increased.", 2)]),
            new FakeEmbeddingService());

        var result = await useCase.ExecuteAsync(new IngestionMessage(document.Id, "corr-123", DateTimeOffset.UtcNow));

        Assert.True(result.IsSuccess);
        Assert.Equal(DocumentStatus.Indexed, document.Status);
        Assert.Single(document.Chunks);
        Assert.True(repository.UpdateCount >= 2);
    }

    [Fact]
    public async Task ExecuteAsync_WithNoChunks_MarksDocumentFailed()
    {
        var document = Document.Create("report.txt", "text/plain", 10, "documents/report.txt").Value;
        var repository = new FakeDocumentRepository([document]);
        var useCase = new IngestDocumentUseCase(
            repository,
            new FakeFileStorage(string.Empty),
            new FakeTextExtractor(string.Empty),
            new FakeTextChunker([]),
            new FakeEmbeddingService());

        var result = await useCase.ExecuteAsync(new IngestionMessage(document.Id, "corr-123", DateTimeOffset.UtcNow));

        Assert.True(result.IsFailure);
        Assert.Equal(DocumentStatus.Failed, document.Status);
        Assert.NotNull(document.FailureReason);
    }

    private sealed class FakeDocumentRepository : IDocumentRepository
    {
        private readonly List<Document> _documents;

        public FakeDocumentRepository(IEnumerable<Document> documents)
        {
            _documents = documents.ToList();
        }

        public int UpdateCount { get; private set; }

        public Task AddAsync(Document document, CancellationToken cancellationToken)
        {
            _documents.Add(document);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyCollection<Document>> ListAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyCollection<Document>>(_documents);
        }

        public Task<Document?> GetByIdAsync(Guid documentId, CancellationToken cancellationToken)
        {
            return Task.FromResult(_documents.SingleOrDefault(document => document.Id == documentId));
        }

        public Task UpdateAsync(Document document, CancellationToken cancellationToken)
        {
            UpdateCount++;
            return Task.CompletedTask;
        }
    }

    private sealed class FakeFileStorage : IFileStorage
    {
        private readonly string _content;

        public FakeFileStorage(string content)
        {
            _content = content;
        }

        public Task<StoredFile> SaveAsync(Stream content, string fileName, string contentType, CancellationToken cancellationToken)
        {
            return Task.FromResult(new StoredFile("documents/report.txt"));
        }

        public Task<Stream> OpenReadAsync(string storagePath, CancellationToken cancellationToken)
        {
            Stream stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(_content));
            return Task.FromResult(stream);
        }
    }

    private sealed class FakeTextExtractor : ITextExtractor
    {
        private readonly string _text;

        public FakeTextExtractor(string text)
        {
            _text = text;
        }

        public Task<string> ExtractAsync(Stream content, string fileName, string contentType, CancellationToken cancellationToken)
        {
            return Task.FromResult(_text);
        }
    }

    private sealed class FakeTextChunker : ITextChunker
    {
        private readonly IReadOnlyCollection<TextChunk> _chunks;

        public FakeTextChunker(IReadOnlyCollection<TextChunk> chunks)
        {
            _chunks = chunks;
        }

        public IReadOnlyCollection<TextChunk> Split(string text) => _chunks;
    }

    private sealed class FakeEmbeddingService : IEmbeddingService
    {
        public Task<IReadOnlyList<float>> GenerateEmbeddingAsync(string input, CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<float>>([0.1f, 0.2f]);
        }
    }
}
