using FinancialKnowledge.Application.Ingestion;
using FinancialKnowledge.Application.Ingestion.Abstractions;
using FinancialKnowledge.Infrastructure.AI;
using FinancialKnowledge.Application.Common.Abstractions;
using FinancialKnowledge.Application.Chat.Abstractions;
using FinancialKnowledge.Application.Conversations.Abstractions;
using FinancialKnowledge.Application.Documents.Abstractions;
using FinancialKnowledge.Infrastructure.Options;
using FinancialKnowledge.Infrastructure.Persistence;
using FinancialKnowledge.Infrastructure.Persistence.Repositories;
using FinancialKnowledge.Infrastructure.Queueing;
using FinancialKnowledge.Infrastructure.Storage;
using FinancialKnowledge.Infrastructure.TextExtraction;
using FinancialKnowledge.Infrastructure.Time;
using FinancialKnowledge.Infrastructure.VectorSearch;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FinancialKnowledge.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<DatabaseOptions>(configuration.GetSection(DatabaseOptions.SectionName));
        services.Configure<LocalStorageOptions>(configuration.GetSection(LocalStorageOptions.SectionName));
        services.Configure<LocalQueueOptions>(configuration.GetSection(LocalQueueOptions.SectionName));
        services.Configure<ChunkingOptions>(configuration.GetSection(ChunkingOptions.SectionName));
        services.Configure<OllamaOptions>(configuration.GetSection(OllamaOptions.SectionName));

        var databaseOptions = configuration
            .GetSection(DatabaseOptions.SectionName)
            .Get<DatabaseOptions>() ?? new DatabaseOptions();

        if (!string.IsNullOrWhiteSpace(databaseOptions.ConnectionString))
        {
            services.AddDbContext<FinancialKnowledgeDbContext>(options =>
                options.UseNpgsql(databaseOptions.ConnectionString));
        }

        services.AddSingleton<IClock, SystemClock>();
        services.AddScoped<IDocumentRepository, DocumentRepository>();
        services.AddScoped<IConversationRepository, ConversationRepository>();
        services.AddScoped<IFileStorage, LocalFileStorage>();
        services.AddScoped<ITextExtractor, PlainTextExtractor>();
        services.AddScoped<ITextChunker, TokenTextChunker>();
        services.AddScoped<IEmbeddingService, DeterministicEmbeddingService>();
        services.AddScoped<IVectorSearchService, KeywordVectorSearchService>();
        services.AddScoped<LocalGroundedChatCompletionService>();
        services.AddHttpClient<IChatCompletionService, OllamaChatCompletionService>((serviceProvider, client) =>
        {
            var options = configuration
                .GetSection(OllamaOptions.SectionName)
                .Get<OllamaOptions>() ?? new OllamaOptions();

            client.BaseAddress = new Uri(options.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(Math.Max(1, options.TimeoutSeconds + 5));
        });
        services.AddSingleton<LocalFileIngestionQueue>();
        services.AddSingleton<IIngestionQueue>(provider => provider.GetRequiredService<LocalFileIngestionQueue>());
        services.AddSingleton<IIngestionQueueReader>(provider => provider.GetRequiredService<LocalFileIngestionQueue>());

        return services;
    }
}
