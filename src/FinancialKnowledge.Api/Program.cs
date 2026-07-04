using FinancialKnowledge.Application;
using FinancialKnowledge.Infrastructure;
using FinancialKnowledge.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "AI Financial Knowledge Platform",
        Version = "v1",
        Description = "Free local-first RAG API for financial document ingestion, multi-agent analysis, and grounded Q&A with sources."
    });
});
builder.Services.AddApplication(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHealthChecks()
    .AddDbContextCheck<FinancialKnowledgeDbContext>("postgres");

var app = builder.Build();

await app.Services.ApplyDatabaseMigrationsAsync();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "AI Financial Knowledge Platform v1");
    options.DocumentTitle = "AI Financial Knowledge Platform";
});

app.MapControllers();
app.MapHealthChecks("/health");
app.MapGet("/", () => Results.Ok(new { service = "FinancialKnowledge.Api" }));

app.Run();
