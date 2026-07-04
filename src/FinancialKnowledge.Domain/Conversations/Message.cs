using FinancialKnowledge.Domain.Common;

namespace FinancialKnowledge.Domain.Conversations;

public sealed class Message : Entity
{
    private readonly List<ReferencedDocument> _referencedDocuments = [];

    private Message(
        Guid id,
        Guid conversationId,
        MessageRole role,
        string content,
        int? promptTokens,
        int? completionTokens,
        DateTimeOffset createdAtUtc)
        : base(id)
    {
        ConversationId = conversationId;
        Role = role;
        Content = content;
        PromptTokens = promptTokens;
        CompletionTokens = completionTokens;
        CreatedAtUtc = createdAtUtc;
    }

    public Guid ConversationId { get; private set; }

    public MessageRole Role { get; private set; }

    public string Content { get; private set; }

    public int? PromptTokens { get; private set; }

    public int? CompletionTokens { get; private set; }

    public int? TotalTokens => PromptTokens + CompletionTokens;

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public IReadOnlyCollection<ReferencedDocument> ReferencedDocuments => _referencedDocuments.AsReadOnly();

    public static Result<Message> Create(
        Guid conversationId,
        MessageRole role,
        string content,
        int? promptTokens = null,
        int? completionTokens = null,
        IEnumerable<ReferencedDocument>? referencedDocuments = null,
        DateTimeOffset? createdAtUtc = null)
    {
        if (conversationId == Guid.Empty)
        {
            return Result.Failure<Message>(
                Error.Validation("Message.ConversationIdRequired", "Conversation id is required."));
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            return Result.Failure<Message>(
                Error.Validation("Message.ContentRequired", "Message content is required."));
        }

        if (promptTokens is < 0 || completionTokens is < 0)
        {
            return Result.Failure<Message>(
                Error.Validation("Message.InvalidTokenUsage", "Token usage cannot be negative."));
        }

        var message = new Message(
            Guid.NewGuid(),
            conversationId,
            role,
            content.Trim(),
            promptTokens,
            completionTokens,
            createdAtUtc ?? DateTimeOffset.UtcNow);

        if (referencedDocuments is not null)
        {
            foreach (var reference in referencedDocuments)
            {
                message._referencedDocuments.Add(reference);
            }
        }

        return Result.Success(message);
    }
}
