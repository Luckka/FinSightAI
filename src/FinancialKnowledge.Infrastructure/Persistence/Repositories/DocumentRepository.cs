using FinancialKnowledge.Application.Documents.Abstractions;
using FinancialKnowledge.Domain.Documents;
using Microsoft.EntityFrameworkCore;

namespace FinancialKnowledge.Infrastructure.Persistence.Repositories;

public sealed class DocumentRepository : IDocumentRepository
{
    private readonly FinancialKnowledgeDbContext _dbContext;

    public DocumentRepository(FinancialKnowledgeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Document document, CancellationToken cancellationToken)
    {
        await _dbContext.Documents.AddAsync(document, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<Document>> ListAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Documents
            .AsNoTracking()
            .OrderByDescending(document => document.UploadedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<Document?> GetByIdAsync(Guid documentId, CancellationToken cancellationToken)
    {
        return await _dbContext.Documents
            .Include(document => document.Chunks)
            .SingleOrDefaultAsync(document => document.Id == documentId, cancellationToken);
    }

    public async Task UpdateAsync(Document document, CancellationToken cancellationToken)
    {
        _dbContext.Documents.Update(document);

        foreach (var chunk in document.Chunks)
        {
            var exists = await _dbContext.DocumentChunks
                .AnyAsync(existing => existing.Id == chunk.Id, cancellationToken);

            if (!exists)
            {
                _dbContext.Entry(chunk).State = EntityState.Added;
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
