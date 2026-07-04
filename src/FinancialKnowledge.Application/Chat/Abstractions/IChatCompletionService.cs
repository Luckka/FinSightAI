namespace FinancialKnowledge.Application.Chat.Abstractions;

public interface IChatCompletionService
{
    Task<ChatCompletionResult> CompleteAsync(
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken);
}
