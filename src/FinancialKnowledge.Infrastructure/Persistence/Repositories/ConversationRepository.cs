using FinancialKnowledge.Application.Conversations.Abstractions;
using FinancialKnowledge.Domain.Conversations;
using Microsoft.EntityFrameworkCore;

namespace FinancialKnowledge.Infrastructure.Persistence.Repositories;

public sealed class ConversationRepository : IConversationRepository
{
    private readonly FinancialKnowledgeDbContext _dbContext;

    public ConversationRepository(FinancialKnowledgeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Conversation conversation, CancellationToken cancellationToken)
    {
        await _dbContext.Conversations.AddAsync(conversation, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<Conversation?> GetByIdAsync(Guid conversationId, CancellationToken cancellationToken)
    {
        return await _dbContext.Conversations
            .Include(conversation => conversation.Messages)
            .SingleOrDefaultAsync(conversation => conversation.Id == conversationId, cancellationToken);
    }

    public async Task UpdateAsync(Conversation conversation, CancellationToken cancellationToken)
    {
        _dbContext.Conversations.Update(conversation);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
