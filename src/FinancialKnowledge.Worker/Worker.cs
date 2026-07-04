using FinancialKnowledge.Application.Documents.Abstractions;
using FinancialKnowledge.Application.Ingestion;

namespace FinancialKnowledge.Worker;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IIngestionQueueReader _queueReader;
    private readonly IServiceScopeFactory _scopeFactory;

    public Worker(
        ILogger<Worker> logger,
        IIngestionQueueReader queueReader,
        IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _queueReader = queueReader;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var message in _queueReader.ReadAllAsync(stoppingToken))
        {
            using var scope = _logger.BeginScope(new Dictionary<string, object>
            {
                ["CorrelationId"] = message.CorrelationId,
                ["DocumentId"] = message.DocumentId
            });

            _logger.LogInformation("Starting document ingestion.");

            try
            {
                using var serviceScope = _scopeFactory.CreateScope();
                var useCase = serviceScope.ServiceProvider.GetRequiredService<IngestDocumentUseCase>();
                var result = await useCase.ExecuteAsync(message, stoppingToken);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Document ingestion completed.");
                }
                else
                {
                    _logger.LogWarning(
                        "Document ingestion failed: {ErrorCode} {ErrorMessage}",
                        result.Error.Code,
                        result.Error.Message);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Unhandled document ingestion error.");
            }
        }
    }
}
