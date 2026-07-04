using System.Security.Cryptography;
using System.Text;
using FinancialKnowledge.Application.Ingestion.Abstractions;

namespace FinancialKnowledge.Infrastructure.AI;

public sealed class DeterministicEmbeddingService : IEmbeddingService
{
    public Task<IReadOnlyList<float>> GenerateEmbeddingAsync(
        string input,
        CancellationToken cancellationToken)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        var vector = hash.Select(value => (value / 255f * 2f) - 1f).ToArray();
        return Task.FromResult<IReadOnlyList<float>>(vector);
    }
}
