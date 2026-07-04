using System.Net.Http.Json;
using System.Text.Json.Serialization;
using FinancialKnowledge.Application.Chat;
using FinancialKnowledge.Application.Chat.Abstractions;
using FinancialKnowledge.Infrastructure.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FinancialKnowledge.Infrastructure.AI;

public sealed class OllamaChatCompletionService : IChatCompletionService
{
    private readonly HttpClient _httpClient;
    private readonly OllamaOptions _options;
    private readonly LocalGroundedChatCompletionService _fallback;
    private readonly ILogger<OllamaChatCompletionService> _logger;

    public OllamaChatCompletionService(
        HttpClient httpClient,
        IOptions<OllamaOptions> options,
        LocalGroundedChatCompletionService fallback,
        ILogger<OllamaChatCompletionService> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _fallback = fallback;
        _logger = logger;
    }

    public async Task<ChatCompletionResult> CompleteAsync(
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken)
    {
        if (!_options.Enabled)
        {
            return await _fallback.CompleteAsync(systemPrompt, userPrompt, cancellationToken);
        }

        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(Math.Max(1, _options.TimeoutSeconds)));
            using var linkedToken = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeout.Token);

            var request = new OllamaChatRequest(
                _options.ChatModel,
                [
                    new OllamaMessage("system", systemPrompt),
                    new OllamaMessage("user", userPrompt)
                ],
                Stream: false);

            var response = await _httpClient.PostAsJsonAsync(
                "/api/chat",
                request,
                linkedToken.Token);

            response.EnsureSuccessStatusCode();

            var payload = await response.Content.ReadFromJsonAsync<OllamaChatResponse>(
                cancellationToken: linkedToken.Token);

            var content = payload?.Message?.Content;
            if (string.IsNullOrWhiteSpace(content))
            {
                return await FallbackAsync(
                    systemPrompt,
                    userPrompt,
                    "Ollama returned an empty response.",
                    cancellationToken);
            }

            return new ChatCompletionResult(content);
        }
        catch (Exception exception) when (exception is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            return await FallbackAsync(
                systemPrompt,
                userPrompt,
                exception.Message,
                cancellationToken);
        }
    }

    private async Task<ChatCompletionResult> FallbackAsync(
        string systemPrompt,
        string userPrompt,
        string reason,
        CancellationToken cancellationToken)
    {
        if (!_options.FallbackToLocalOnError)
        {
            throw new InvalidOperationException($"Ollama chat completion failed: {reason}");
        }

        _logger.LogWarning("Ollama chat completion failed. Falling back to local grounded response. Reason: {Reason}", reason);
        return await _fallback.CompleteAsync(systemPrompt, userPrompt, cancellationToken);
    }

    private sealed record OllamaChatRequest(
        string Model,
        IReadOnlyCollection<OllamaMessage> Messages,
        bool Stream);

    private sealed record OllamaMessage(
        string Role,
        string Content);

    private sealed record OllamaChatResponse(
        [property: JsonPropertyName("message")] OllamaResponseMessage? Message);

    private sealed record OllamaResponseMessage(
        [property: JsonPropertyName("role")] string Role,
        [property: JsonPropertyName("content")] string Content);
}
