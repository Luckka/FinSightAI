using System.Net;
using System.Text.Json;
using FinancialKnowledge.Infrastructure.AI;
using FinancialKnowledge.Infrastructure.Options;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace FinancialKnowledge.IntegrationTests.Infrastructure;

public sealed class OllamaChatCompletionServiceTests
{
    [Fact]
    public async Task CompleteAsync_WhenEnabled_SendsChatRequestToOllamaApi()
    {
        var handler = new FakeHttpMessageHandler("""
            {
              "message": {
                "role": "assistant",
                "content": "Grounded answer from Ollama."
              }
            }
            """);

        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("http://localhost:11434")
        };

        var service = new OllamaChatCompletionService(
            httpClient,
            Options.Create(new OllamaOptions
            {
                Enabled = true,
                ChatModel = "llama3.1"
            }),
            new LocalGroundedChatCompletionService(),
            NullLogger<OllamaChatCompletionService>.Instance);

        var result = await service.CompleteAsync("system", "user", CancellationToken.None);

        Assert.Equal("Grounded answer from Ollama.", result.Content);
        Assert.Equal(HttpMethod.Post, handler.Request!.Method);
        Assert.Equal("/api/chat", handler.Request.RequestUri!.AbsolutePath);

        using var payload = JsonDocument.Parse(handler.RequestBody!);
        Assert.Equal("llama3.1", payload.RootElement.GetProperty("model").GetString());
        Assert.False(payload.RootElement.GetProperty("stream").GetBoolean());
    }

    [Fact]
    public async Task CompleteAsync_WhenOllamaFails_FallsBackToLocalResponse()
    {
        var handler = new FakeHttpMessageHandler("{}", HttpStatusCode.InternalServerError);
        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("http://localhost:11434")
        };

        var service = new OllamaChatCompletionService(
            httpClient,
            Options.Create(new OllamaOptions
            {
                Enabled = true,
                FallbackToLocalOnError = true
            }),
            new LocalGroundedChatCompletionService(),
            NullLogger<OllamaChatCompletionService>.Instance);

        var result = await service.CompleteAsync(
            "system",
            """
            Retrieved context:
            [1] report.txt: Revenue increased.
            Risk notes:
            """,
            CancellationToken.None);

        Assert.Contains("Retrieved facts", result.Content);
    }

    private sealed class FakeHttpMessageHandler : HttpMessageHandler
    {
        private readonly string _responseContent;
        private readonly HttpStatusCode _statusCode;

        public FakeHttpMessageHandler(
            string responseContent,
            HttpStatusCode statusCode = HttpStatusCode.OK)
        {
            _responseContent = responseContent;
            _statusCode = statusCode;
        }

        public HttpRequestMessage? Request { get; private set; }

        public string? RequestBody { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Request = request;
            RequestBody = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);

            return new HttpResponseMessage(_statusCode)
            {
                Content = new StringContent(_responseContent)
            };
        }
    }
}
