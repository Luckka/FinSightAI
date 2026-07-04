using FinancialKnowledge.Application.Chat.Abstractions;

namespace FinancialKnowledge.Application.Chat.Agents;

public sealed class FinalAnswerAgent
{
    private readonly IChatCompletionService _chatCompletionService;

    public FinalAnswerAgent(IChatCompletionService chatCompletionService)
    {
        _chatCompletionService = chatCompletionService;
    }

    public async Task<DraftAnswerResult> DraftAsync(
        QueryUnderstandingResult query,
        SummaryResult summary,
        RiskAnalysisResult risks,
        CancellationToken cancellationToken)
    {
        const string systemPrompt = """
            You are a cautious financial knowledge assistant.
            Answer only from the provided context.
            If the context is insufficient, say so.
            Separate retrieved facts from interpretation.
            Do not provide investment advice as certainty.
            """;

        var userPrompt = $"""
            Question:
            {query.NormalizedQuestion}

            Retrieved context:
            {summary.ContextSummary}

            Risk notes:
            {string.Join(Environment.NewLine, risks.Risks)}
            """;

        var completion = await _chatCompletionService.CompleteAsync(
            systemPrompt,
            userPrompt,
            cancellationToken);

        return new DraftAnswerResult(
            completion.Content,
            completion.PromptTokens,
            completion.CompletionTokens);
    }
}
