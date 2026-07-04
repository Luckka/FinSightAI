namespace FinancialKnowledge.Infrastructure.Options;

public sealed class OllamaOptions
{
    public const string SectionName = "Ollama";

    public bool Enabled { get; init; }

    public string BaseUrl { get; init; } = "http://localhost:11434";

    public string ChatModel { get; init; } = "llama3.1";

    public int TimeoutSeconds { get; init; } = 120;

    public bool FallbackToLocalOnError { get; init; } = true;
}
