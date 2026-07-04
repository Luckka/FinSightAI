namespace FinancialKnowledge.Application.Chat.Agents;

public sealed class FinancialRiskAgent
{
    private static readonly string[] RiskTerms =
    [
        "risk",
        "debt",
        "liability",
        "default",
        "impairment",
        "compliance",
        "covenant",
        "exposure",
        "loss"
    ];

    public RiskAnalysisResult Analyze(
        QueryUnderstandingResult query,
        IReadOnlyCollection<RetrievedChunk> chunks)
    {
        if (!query.RequiresRiskAnalysis)
        {
            return new RiskAnalysisResult([]);
        }

        var risks = chunks
            .SelectMany(chunk => RiskTerms
                .Where(term => chunk.Content.Contains(term, StringComparison.OrdinalIgnoreCase))
                .Select(term => $"Potential {term} signal found in {chunk.FileName}."))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(5)
            .ToArray();

        return new RiskAnalysisResult(risks.Length == 0
            ? ["No explicit risk indicators were detected in the retrieved context."]
            : risks);
    }
}
