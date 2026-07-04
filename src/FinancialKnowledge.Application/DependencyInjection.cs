using FinancialKnowledge.Application.Chat;
using FinancialKnowledge.Application.Chat.Agents;
using FinancialKnowledge.Application.Documents.Get;
using FinancialKnowledge.Application.Documents.List;
using FinancialKnowledge.Application.Documents.Reprocess;
using FinancialKnowledge.Application.Documents.Upload;
using FinancialKnowledge.Application.Ingestion;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FinancialKnowledge.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var uploadOptions = configuration
            .GetSection(DocumentUploadOptions.SectionName)
            .Get<DocumentUploadOptions>() ?? new DocumentUploadOptions();

        services.AddSingleton(uploadOptions);
        services.AddSingleton<UploadDocumentCommandValidator>();

        services.AddScoped<UploadDocumentUseCase>();
        services.AddScoped<ListDocumentsUseCase>();
        services.AddScoped<GetDocumentByIdUseCase>();
        services.AddScoped<ReprocessDocumentUseCase>();
        services.AddScoped<IngestDocumentUseCase>();
        services.AddScoped<QueryUnderstandingAgent>();
        services.AddScoped<ResearchAgent>();
        services.AddScoped<SummarizationAgent>();
        services.AddScoped<FinancialRiskAgent>();
        services.AddScoped<FinalAnswerAgent>();
        services.AddScoped<ValidationAgent>();
        services.AddScoped<ChatOrchestrator>();

        return services;
    }
}
