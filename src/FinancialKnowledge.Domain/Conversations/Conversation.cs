using FinancialKnowledge.Domain.Common;

namespace FinancialKnowledge.Domain.Conversations;

public sealed class Conversation : Entity
{
    private readonly List<Message> _messages = [];

    private Conversation(Guid id, DateTimeOffset createdAtUtc)
        : base(id)
    {
        CreatedAtUtc = createdAtUtc;
        UpdatedAtUtc = createdAtUtc;
    }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public IReadOnlyCollection<Message> Messages => _messages.AsReadOnly();

    public static Conversation Create(DateTimeOffset? createdAtUtc = null)
    {
        return new Conversation(Guid.NewGuid(), createdAtUtc ?? DateTimeOffset.UtcNow);
    }

    public Result AddMessage(Message message, DateTimeOffset? updatedAtUtc = null)
    {
        if (message.ConversationId != Id)
        {
            return Result.Failure(
                Error.Validation("Conversation.MessageMismatch", "Message belongs to a different conversation."));
        }

        _messages.Add(message);
        UpdatedAtUtc = updatedAtUtc ?? DateTimeOffset.UtcNow;

        return Result.Success();
    }
}
