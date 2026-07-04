namespace FinancialKnowledge.Infrastructure.Options;

public sealed class LocalQueueOptions
{
    public const string SectionName = "LocalQueue";

    public string RootPath { get; init; } = "queue";

    public int PollingIntervalMilliseconds { get; init; } = 1000;
}
