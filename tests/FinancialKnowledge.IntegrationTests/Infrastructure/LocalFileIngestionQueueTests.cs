using FinancialKnowledge.Application.Documents;
using FinancialKnowledge.Infrastructure.Options;
using FinancialKnowledge.Infrastructure.Queueing;
using Microsoft.Extensions.Options;

namespace FinancialKnowledge.IntegrationTests.Infrastructure;

public sealed class LocalFileIngestionQueueTests
{
    [Fact]
    public async Task PublishAsync_MakesMessageAvailableAcrossQueueReader()
    {
        var rootPath = Path.Combine(Path.GetTempPath(), "financial-knowledge-queue-tests", Guid.NewGuid().ToString("N"));
        var queue = new LocalFileIngestionQueue(Options.Create(new LocalQueueOptions
        {
            RootPath = rootPath,
            PollingIntervalMilliseconds = 100
        }));

        var message = new IngestionMessage(Guid.NewGuid(), "corr-123", DateTimeOffset.UtcNow);
        await queue.PublishAsync(message, CancellationToken.None);

        using var cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(5));

        await foreach (var received in queue.ReadAllAsync(cancellationTokenSource.Token))
        {
            Assert.Equal(message.DocumentId, received.DocumentId);
            Assert.Equal(message.CorrelationId, received.CorrelationId);
            break;
        }
    }
}
