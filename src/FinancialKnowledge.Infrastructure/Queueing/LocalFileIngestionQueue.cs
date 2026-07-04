using System.Runtime.CompilerServices;
using System.Text.Json;
using FinancialKnowledge.Application.Documents;
using FinancialKnowledge.Application.Documents.Abstractions;
using FinancialKnowledge.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace FinancialKnowledge.Infrastructure.Queueing;

public sealed class LocalFileIngestionQueue : IIngestionQueue, IIngestionQueueReader
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);
    private readonly LocalQueueOptions _options;

    public LocalFileIngestionQueue(IOptions<LocalQueueOptions> options)
    {
        _options = options.Value;
    }

    public async Task PublishAsync(IngestionMessage message, CancellationToken cancellationToken)
    {
        var pendingDirectory = GetPendingDirectory();
        Directory.CreateDirectory(pendingDirectory);

        var fileName = $"{DateTimeOffset.UtcNow:yyyyMMddHHmmssfff}-{message.DocumentId:N}-{Guid.NewGuid():N}.json";
        var path = Path.Combine(pendingDirectory, fileName);
        var json = JsonSerializer.Serialize(message, SerializerOptions);

        await File.WriteAllTextAsync(path, json, cancellationToken);
    }

    public async IAsyncEnumerable<IngestionMessage> ReadAllAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            var message = TryReadNextMessage();
            if (message is not null)
            {
                yield return message;
                continue;
            }

            await Task.Delay(
                Math.Max(100, _options.PollingIntervalMilliseconds),
                cancellationToken);
        }
    }

    private IngestionMessage? TryReadNextMessage()
    {
        var pendingDirectory = GetPendingDirectory();
        Directory.CreateDirectory(pendingDirectory);

        var file = Directory.EnumerateFiles(pendingDirectory, "*.json")
            .OrderBy(path => path, StringComparer.Ordinal)
            .FirstOrDefault();

        if (file is null)
        {
            return null;
        }

        try
        {
            var json = File.ReadAllText(file);
            var message = JsonSerializer.Deserialize<IngestionMessage>(json, SerializerOptions);
            File.Delete(file);
            return message;
        }
        catch
        {
            MovePoisonMessage(file);
            return null;
        }
    }

    private string GetPendingDirectory()
    {
        return Path.Combine(Path.GetFullPath(_options.RootPath), "pending");
    }

    private string GetFailedDirectory()
    {
        return Path.Combine(Path.GetFullPath(_options.RootPath), "failed");
    }

    private void MovePoisonMessage(string file)
    {
        var failedDirectory = GetFailedDirectory();
        Directory.CreateDirectory(failedDirectory);

        var destination = Path.Combine(
            failedDirectory,
            $"{Path.GetFileNameWithoutExtension(file)}-failed{Path.GetExtension(file)}");

        File.Move(file, destination, overwrite: true);
    }
}
