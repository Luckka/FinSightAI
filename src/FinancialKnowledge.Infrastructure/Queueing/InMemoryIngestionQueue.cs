using System.Threading.Channels;
using FinancialKnowledge.Application.Documents;
using FinancialKnowledge.Application.Documents.Abstractions;

namespace FinancialKnowledge.Infrastructure.Queueing;

public sealed class InMemoryIngestionQueue : IIngestionQueue
{
    private readonly Channel<IngestionMessage> _channel =
        Channel.CreateUnbounded<IngestionMessage>(new UnboundedChannelOptions
        {
            SingleReader = false,
            SingleWriter = false
        });

    public Task PublishAsync(IngestionMessage message, CancellationToken cancellationToken)
    {
        return _channel.Writer.WriteAsync(message, cancellationToken).AsTask();
    }

    public IAsyncEnumerable<IngestionMessage> ReadAllAsync(CancellationToken cancellationToken)
    {
        return _channel.Reader.ReadAllAsync(cancellationToken);
    }
}
