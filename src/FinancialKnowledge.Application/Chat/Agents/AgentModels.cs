namespace FinancialKnowledge.Application.Chat.Agents;

public sealed record QueryUnderstandingResult(
    string NormalizedQuestion,
    string Intent,
    bool RequiresRiskAnalysis);

public sealed record ResearchResult(
    IReadOnlyCollection<RetrievedChunk> Chunks,
    IReadOnlyCollection<string> Warnings);

public sealed record SummaryResult(string ContextSummary);

public sealed record RiskAnalysisResult(IReadOnlyCollection<string> Risks);

public sealed record DraftAnswerResult(
    string Answer,
    int? PromptTokens,
    int? CompletionTokens);

public sealed record GroundingValidationResult(
    bool IsGrounded,
    IReadOnlyCollection<string> Warnings);
