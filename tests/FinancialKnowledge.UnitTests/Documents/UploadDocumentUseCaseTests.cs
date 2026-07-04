using FinancialKnowledge.Application.Common.Abstractions;
using FinancialKnowledge.Application.Documents;
using FinancialKnowledge.Application.Documents.Abstractions;
using FinancialKnowledge.Application.Documents.Upload;
using FinancialKnowledge.Domain.Documents;

namespace FinancialKnowledge.UnitTests.Documents;

public sealed class UploadDocumentUseCaseTests
{
    private static readonly DateTimeOffset FixedNow = new(2026, 7, 4, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task ExecuteAsync_WithValidUpload_StoresDocumentAndPublishesIngestionMessage()
    {
        var repository = new FakeDocumentRepository();
        var storage = new FakeFileStorage("local/documents/annual-report.pdf");
        var queue = new FakeIngestionQueue();
        var useCase = CreateUseCase(repository, storage, queue);

        await using var content = new MemoryStream("financial report"u8.ToArray());
        var command = new UploadDocumentCommand(
            "annual-report.pdf",
            "application/pdf",
            content.Length,
            content,
            "corr-123");

        var result = await useCase.ExecuteAsync(command);

        Assert.True(result.IsSuccess);
        Assert.Equal(DocumentStatus.Uploaded, result.Value.Status);
        Assert.Equal("local/documents/annual-report.pdf", result.Value.StoragePath);
        Assert.Single(repository.Documents);
        Assert.Single(queue.Messages);
        Assert.Equal(result.Value.DocumentId, queue.Messages[0].DocumentId);
        Assert.Equal("corr-123", queue.Messages[0].CorrelationId);
        Assert.True(storage.SaveCalled);
    }

    [Fact]
    public async Task ExecuteAsync_WithDisallowedContentType_ReturnsFailureWithoutSideEffects()
    {
        var repository = new FakeDocumentRepository();
        var storage = new FakeFileStorage("local/documents/report.exe");
        var queue = new FakeIngestionQueue();
        var useCase = CreateUseCase(repository, storage, queue);

        await using var content = new MemoryStream([1, 2, 3]);
        var command = new UploadDocumentCommand(
            "report.exe",
            "application/x-msdownload",
            content.Length,
            content,
            "corr-123");

        var result = await useCase.ExecuteAsync(command);

        Assert.True(result.IsFailure);
        Assert.Empty(repository.Documents);
        Assert.Empty(queue.Messages);
        Assert.False(storage.SaveCalled);
    }

    [Fact]
    public async Task ExecuteAsync_WithOversizedFile_ReturnsFailure()
    {
        var repository = new FakeDocumentRepository();
        var storage = new FakeFileStorage("local/documents/report.pdf");
        var queue = new FakeIngestionQueue();
        var useCase = CreateUseCase(repository, storage, queue, maximumFileSizeBytes: 10);

        await using var content = new MemoryStream(new byte[11]);
        var command = new UploadDocumentCommand(
            "report.pdf",
            "application/pdf",
            content.Length,
            content,
            "corr-123");

        var result = await useCase.ExecuteAsync(command);

        Assert.True(result.IsFailure);
        Assert.Empty(repository.Documents);
        Assert.Empty(queue.Messages);
        Assert.False(storage.SaveCalled);
    }

    [Fact]
    public async Task ExecuteAsync_WithPathTraversalFileName_ReturnsFailure()
    {
        var repository = new FakeDocumentRepository();
        var storage = new FakeFileStorage("local/documents/report.pdf");
        var queue = new FakeIngestionQueue();
        var useCase = CreateUseCase(repository, storage, queue);

        await using var content = new MemoryStream("financial report"u8.ToArray());
        var command = new UploadDocumentCommand(
            "../report.pdf",
            "application/pdf",
            content.Length,
            content,
            "corr-123");

        var result = await useCase.ExecuteAsync(command);

        Assert.True(result.IsFailure);
        Assert.Empty(repository.Documents);
        Assert.Empty(queue.Messages);
        Assert.False(storage.SaveCalled);
    }

    private static UploadDocumentUseCase CreateUseCase(
        FakeDocumentRepository repository,
        FakeFileStorage storage,
        FakeIngestionQueue queue,
        long maximumFileSizeBytes = 25 * 1024 * 1024)
    {
        var options = new DocumentUploadOptions
        {
            MaximumFileSizeBytes = maximumFileSizeBytes
        };

        return new UploadDocumentUseCase(
            repository,
            storage,
            queue,
            new FakeClock(FixedNow),
            new UploadDocumentCommandValidator(options));
    }

    private sealed class FakeClock : IClock
    {
        public FakeClock(DateTimeOffset utcNow)
        {
            UtcNow = utcNow;
        }

        public DateTimeOffset UtcNow { get; }
    }

    private sealed class FakeDocumentRepository : IDocumentRepository
    {
        public List<Document> Documents { get; } = [];

        public Task AddAsync(Document document, CancellationToken cancellationToken)
        {
            Documents.Add(document);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyCollection<Document>> ListAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyCollection<Document>>(Documents);
        }

        public Task<Document?> GetByIdAsync(Guid documentId, CancellationToken cancellationToken)
        {
            return Task.FromResult(Documents.SingleOrDefault(document => document.Id == documentId));
        }

        public Task UpdateAsync(Document document, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }

    private sealed class FakeFileStorage : IFileStorage
    {
        private readonly string _storagePath;

        public FakeFileStorage(string storagePath)
        {
            _storagePath = storagePath;
        }

        public bool SaveCalled { get; private set; }

        public Task<StoredFile> SaveAsync(
            Stream content,
            string fileName,
            string contentType,
            CancellationToken cancellationToken)
        {
            SaveCalled = true;
            return Task.FromResult(new StoredFile(_storagePath));
        }

        public Task<Stream> OpenReadAsync(string storagePath, CancellationToken cancellationToken)
        {
            Stream stream = new MemoryStream();
            return Task.FromResult(stream);
        }
    }

    private sealed class FakeIngestionQueue : IIngestionQueue
    {
        public List<IngestionMessage> Messages { get; } = [];

        public Task PublishAsync(IngestionMessage message, CancellationToken cancellationToken)
        {
            Messages.Add(message);
            return Task.CompletedTask;
        }
    }
}
