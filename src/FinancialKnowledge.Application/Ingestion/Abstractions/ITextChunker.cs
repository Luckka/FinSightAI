namespace FinancialKnowledge.Application.Ingestion.Abstractions;

public interface ITextChunker
{
    IReadOnlyCollection<TextChunk> Split(string text);
}
