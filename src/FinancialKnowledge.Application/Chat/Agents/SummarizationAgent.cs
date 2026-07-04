namespace FinancialKnowledge.Application.Chat.Agents;

public sealed class SummarizationAgent
{
    public SummaryResult Summarize(IReadOnlyCollection<RetrievedChunk> chunks)
    {
        var context = string.Join(
            Environment.NewLine,
            chunks.Select((chunk, index) =>
                $"[{index + 1}] {chunk.FileName} {chunk.SourcePage ?? string.Empty}: {chunk.Content}"));

        return new SummaryResult(context);
    }
}
