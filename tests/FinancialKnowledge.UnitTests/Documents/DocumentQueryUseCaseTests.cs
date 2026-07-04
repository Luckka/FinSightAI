using FinancialKnowledge.Application.Documents.Abstractions;
using FinancialKnowledge.Application.Documents.Get;
using FinancialKnowledge.Application.Documents.List;
using FinancialKnowledge.Domain.Documents;

namespace FinancialKnowledge.UnitTests.Documents;

public sealed class DocumentQueryUseCaseTests
{
    [Fact]
    public async Task ListDocuments_ReturnsDocumentsNewestFirst()
    {
        var older = Document.Create(
            "older.pdf",
            "application/pdf",
            100,
            "documents/older.pdf",
            new DateTimeOffset(2026, 7, 1, 0, 0, 0, TimeSpan.Zero)).Value;

        var newer = Document.Create(
            "newer.pdf",
            "application/pdf",
            100,
            "documents/newer.pdf",
            new DateTimeOffset(2026, 7, 2, 0, 0, 0, TimeSpan.Zero)).Value;

        var useCase = new ListDocumentsUseCase(new FakeDocumentRepository([older, newer]));

        var result = await useCase.ExecuteAsync();

        Assert.Equal([newer.Id, older.Id], result.Select(document => document.DocumentId));
    }

    [Fact]
    public async Task GetDocumentById_WhenDocumentExists_ReturnsDetails()
    {
        var document = Document.Create(
            "report.pdf",
            "application/pdf",
            100,
            "documents/report.pdf").Value;

        var chunk = DocumentChunk.Create(
            document.Id,
            0,
            "Risk disclosure.",
            2,
            sourcePage: "p. 4").Value;

        document.AddChunk(chunk);

        var useCase = new GetDocumentByIdUseCase(new FakeDocumentRepository([document]));

        var result = await useCase.ExecuteAsync(document.Id);

        Assert.True(result.IsSuccess);
        Assert.Equal(document.Id, result.Value.DocumentId);
        Assert.Single(result.Value.Chunks);
        Assert.Equal("p. 4", result.Value.Chunks.Single().SourcePage);
    }

    [Fact]
    public async Task GetDocumentById_WhenDocumentIsMissing_ReturnsNotFound()
    {
        var useCase = new GetDocumentByIdUseCase(new FakeDocumentRepository([]));

        var result = await useCase.ExecuteAsync(Guid.NewGuid());

        Assert.True(result.IsFailure);
        Assert.Equal("Document.NotFound", result.Error.Code);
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
}
