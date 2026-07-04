using FinancialKnowledge.Application.Common.Abstractions;
using FinancialKnowledge.Application.Documents;
using FinancialKnowledge.Application.Documents.Abstractions;
using FinancialKnowledge.Application.Documents.Reprocess;
using FinancialKnowledge.Domain.Documents;

namespace FinancialKnowledge.UnitTests.Documents;

public sealed class ReprocessDocumentUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_WhenDocumentExists_PublishesIngestionMessage()
    {
        var document = Document.Create(
            "report.pdf",
            "application/pdf",
            100,
            "documents/report.pdf").Value;

        var queue = new FakeIngestionQueue();
        var useCase = new ReprocessDocumentUseCase(
            new FakeDocumentRepository([document]),
            queue,
            new FakeClock(new DateTimeOffset(2026, 7, 4, 12, 0, 0, TimeSpan.Zero)));

        var result = await useCase.ExecuteAsync(document.Id, "corr-123");

        Assert.True(result.IsSuccess);
        Assert.Single(queue.Messages);
        Assert.Equal(document.Id, queue.Messages.Single().DocumentId);
        Assert.Equal("corr-123", queue.Messages.Single().CorrelationId);
    }

    [Fact]
    public async Task ExecuteAsync_WhenDocumentIsMissing_ReturnsNotFoundWithoutPublishing()
    {
        var queue = new FakeIngestionQueue();
        var useCase = new ReprocessDocumentUseCase(
            new FakeDocumentRepository([]),
            queue,
            new FakeClock(DateTimeOffset.UtcNow));

        var result = await useCase.ExecuteAsync(Guid.NewGuid(), "corr-123");

        Assert.True(result.IsFailure);
        Assert.Equal("Document.NotFound", result.Error.Code);
        Assert.Empty(queue.Messages);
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
        private readonly List<Document> _documents;

        public FakeDocumentRepository(IEnumerable<Document> documents)
        {
            _documents = documents.ToList();
        }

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
            return Task.CompletedTask;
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
