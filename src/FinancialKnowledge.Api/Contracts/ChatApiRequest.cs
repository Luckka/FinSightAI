namespace FinancialKnowledge.Api.Contracts;

public sealed record ChatApiRequest(
    string Question,
    Guid? ConversationId,
    int? MaxSources);
