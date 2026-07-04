namespace FinancialKnowledge.Application.Chat;

public sealed record ChatResponse(
    Guid ConversationId,
    string Answer,
    IReadOnlyCollection<ChatSource> Sources,
    IReadOnlyCollection<string> Warnings,
    IReadOnlyCollection<string> Risks,
    bool IsGrounded);
