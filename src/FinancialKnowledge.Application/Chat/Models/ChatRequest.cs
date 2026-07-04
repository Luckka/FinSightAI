namespace FinancialKnowledge.Application.Chat;

public sealed record ChatRequest(
    string Question,
    Guid? ConversationId = null,
    int MaxSources = 5);
