namespace FinancialKnowledge.Application.Chat.Agents;

public sealed class QueryUnderstandingAgent
{
    public QueryUnderstandingResult Analyze(string question)
    {
        var normalized = question.Trim();
        var lower = normalized.ToLowerInvariant();
        var requiresRiskAnalysis = lower.Contains("risk", StringComparison.Ordinal)
            || lower.Contains("compliance", StringComparison.Ordinal)
            || lower.Contains("exposure", StringComparison.Ordinal)
            || lower.Contains("liability", StringComparison.Ordinal);

        var intent = requiresRiskAnalysis ? "risk-analysis" : "financial-question-answering";

        return new QueryUnderstandingResult(normalized, intent, requiresRiskAnalysis);
    }
}
