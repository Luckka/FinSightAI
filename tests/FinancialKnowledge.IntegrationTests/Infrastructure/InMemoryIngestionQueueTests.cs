using FinancialKnowledge.Application.Documents;
using FinancialKnowledge.Infrastructure.Queueing;

namespace FinancialKnowledge.IntegrationTests.Infrastructure;

public sealed class InMemoryIngestionQueueTests
{
    [Fact]
    public async Task PublishAsync_MakesMessageAvailableToReader()
    {
        var queue = new InMemoryIngestionQueue();
        var message = new IngestionMessage(Guid.NewGuid(), "corr-123", DateTimeOffset.UtcNow);

        await queue.PublishAsync(message, CancellationToken.None);

        await foreach (var received in queue.ReadAllAsync(CancellationToken.None))
        {
            Assert.Equal(message, received);
            break;
        }
    }
}
