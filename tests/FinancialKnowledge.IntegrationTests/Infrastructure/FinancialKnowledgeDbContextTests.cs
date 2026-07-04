using FinancialKnowledge.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FinancialKnowledge.IntegrationTests.Infrastructure;

public sealed class FinancialKnowledgeDbContextTests
{
    [Fact]
    public void Model_CanBeCreatedWithInfrastructureMappings()
    {
        var options = new DbContextOptionsBuilder<FinancialKnowledgeDbContext>()
            .UseNpgsql("Host=localhost;Database=financial_knowledge;Username=test;Password=test")
            .Options;

        using var dbContext = new FinancialKnowledgeDbContext(options);
        var model = dbContext.Model;

        Assert.NotNull(model.FindEntityType("FinancialKnowledge.Domain.Documents.Document"));
        Assert.NotNull(model.FindEntityType("FinancialKnowledge.Domain.Documents.DocumentChunk"));
        Assert.NotNull(model.FindEntityType("FinancialKnowledge.Domain.Conversations.Conversation"));
        Assert.NotNull(model.FindEntityType("FinancialKnowledge.Domain.Conversations.Message"));
    }
}
