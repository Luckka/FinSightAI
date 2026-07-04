using FinancialKnowledge.Domain.Conversations;

namespace FinancialKnowledge.Application.Conversations.Abstractions;

public interface IConversationRepository
{
    Task AddAsync(Conversation conversation, CancellationToken cancellationToken);

    Task<Conversation?> GetByIdAsync(Guid conversationId, CancellationToken cancellationToken);

    Task UpdateAsync(Conversation conversation, CancellationToken cancellationToken);
}
