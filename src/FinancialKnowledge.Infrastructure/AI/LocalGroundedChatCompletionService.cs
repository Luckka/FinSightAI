using FinancialKnowledge.Application.Chat;
using FinancialKnowledge.Application.Chat.Abstractions;

namespace FinancialKnowledge.Infrastructure.AI;

public sealed class LocalGroundedChatCompletionService : IChatCompletionService
{
    public Task<ChatCompletionResult> CompleteAsync(
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken)
    {
        var contextMarker = "Retrieved context:";
        var riskMarker = "Risk notes:";
        var contextStart = userPrompt.IndexOf(contextMarker, StringComparison.OrdinalIgnoreCase);
        var riskStart = userPrompt.IndexOf(riskMarker, StringComparison.OrdinalIgnoreCase);

        var context = contextStart >= 0 && riskStart > contextStart
            ? userPrompt[(contextStart + contextMarker.Length)..riskStart].Trim()
            : string.Empty;

        if (string.IsNullOrWhiteSpace(context))
        {
            return Task.FromResult(new ChatCompletionResult(
                "I do not have enough information in the uploaded documents to answer this question."));
        }

        var answer = $"""
            Retrieved facts:
            {context}

            AI interpretation:
            Based on the retrieved document context, the answer should be treated as source-grounded analysis rather than financial advice. Review the cited source excerpts before making any decision.
            """;

        return Task.FromResult(new ChatCompletionResult(answer));
    }
}
