namespace FinancialKnowledge.Application.Chat;

public sealed record ChatCompletionResult(
    string Content,
    int? PromptTokens = null,
    int? CompletionTokens = null);
