using FinancialKnowledge.Domain.Conversations;
using FinancialKnowledge.Domain.Documents;
using Microsoft.EntityFrameworkCore;

namespace FinancialKnowledge.Infrastructure.Persistence;

public sealed class FinancialKnowledgeDbContext : DbContext
{
    public FinancialKnowledgeDbContext(DbContextOptions<FinancialKnowledgeDbContext> options)
        : base(options)
    {
    }

    public DbSet<Document> Documents => Set<Document>();

    public DbSet<DocumentChunk> DocumentChunks => Set<DocumentChunk>();

    public DbSet<Conversation> Conversations => Set<Conversation>();

    public DbSet<Message> Messages => Set<Message>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FinancialKnowledgeDbContext).Assembly);
    }
}
