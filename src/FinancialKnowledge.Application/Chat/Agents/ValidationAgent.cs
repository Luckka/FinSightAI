namespace FinancialKnowledge.Application.Chat.Agents;

public sealed class ValidationAgent
{
    public GroundingValidationResult Validate(
        string answer,
        IReadOnlyCollection<RetrievedChunk> chunks)
    {
        if (chunks.Count == 0)
        {
            return new GroundingValidationResult(false, ["Answer cannot be grounded because no context was retrieved."]);
        }

        if (answer.Contains("not have enough information", StringComparison.OrdinalIgnoreCase) ||
            answer.Contains("insufficient", StringComparison.OrdinalIgnoreCase))
        {
            return new GroundingValidationResult(true, ["The answer reports insufficient context."]);
        }

        var answerTerms = answer
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(term => term.Length > 4)
            .Take(80)
            .ToArray();

        var context = string.Join(' ', chunks.Select(chunk => chunk.Content));
        var matchedTerms = answerTerms.Count(term => context.Contains(term, StringComparison.OrdinalIgnoreCase));
        var isGrounded = matchedTerms > 0;

        return isGrounded
            ? new GroundingValidationResult(true, [])
            : new GroundingValidationResult(false, ["The draft answer has weak lexical overlap with retrieved context."]);
    }
}
