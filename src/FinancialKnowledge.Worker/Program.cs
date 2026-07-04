using FinancialKnowledge.Application;
using FinancialKnowledge.Worker;
using FinancialKnowledge.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddApplication(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
