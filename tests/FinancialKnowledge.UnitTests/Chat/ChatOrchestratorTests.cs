using FinancialKnowledge.Application.Chat;
using FinancialKnowledge.Application.Chat.Abstractions;
using FinancialKnowledge.Application.Chat.Agents;
using FinancialKnowledge.Application.Conversations.Abstractions;
using FinancialKnowledge.Application.Ingestion.Abstractions;
using FinancialKnowledge.Domain.Conversations;

namespace FinancialKnowledge.UnitTests.Chat;

public sealed class ChatOrchestratorTests
{
    [Fact]
    public async Task ExecuteAsync_WhenNoChunksFound_ReturnsInsufficientContext()
    {
        var orchestrator = CreateOrchestrator(
            new FakeVectorSearchService([]),
            new FakeConversationRepository());

        var result = await orchestrator.ExecuteAsync(new ChatRequest("What is revenue?"));

        Assert.True(result.IsSuccess);
        Assert.False(result.Value.IsGrounded);
        Assert.Contains("not have enough information", result.Value.Answer);
    }

    [Fact]
    public async Task ExecuteAsync_WithRetrievedChunks_ReturnsGroundedAnswerWithSources()
    {
        var chunk = new RetrievedChunk(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "report.txt",
            "Revenue increased by 10 percent.",
            "p. 1",
            0.9);

        var orchestrator = CreateOrchestrator(
            new FakeVectorSearchService([chunk]),
            new FakeConversationRepository());

        var result = await orchestrator.ExecuteAsync(new ChatRequest("What happened to revenue?"));

        Assert.True(result.IsSuccess);
        Assert.True(result.Value.IsGrounded);
        Assert.Single(result.Value.Sources);
        Assert.Contains("Revenue increased", result.Value.Answer);
    }

    private static ChatOrchestrator CreateOrchestrator(
        IVectorSearchService vectorSearchService,
        IConversationRepository conversationRepository)
    {
        return new ChatOrchestrator(
            new QueryUnderstandingAgent(),
            new ResearchAgent(new FakeEmbeddingService(), vectorSearchService),
            new SummarizationAgent(),
            new FinancialRiskAgent(),
            new FinalAnswerAgent(new FakeChatCompletionService()),
            new ValidationAgent(),
            conversationRepository);
    }

    private sealed class FakeEmbeddingService : IEmbeddingService
    {
        public Task<IReadOnlyList<float>> GenerateEmbeddingAsync(string input, CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<float>>([0.1f, 0.2f]);
        }
    }

    private sealed class FakeVectorSearchService : IVectorSearchService
    {
        private readonly IReadOnlyCollection<RetrievedChunk> _chunks;

        public FakeVectorSearchService(IReadOnlyCollection<RetrievedChunk> chunks)
        {
            _chunks = chunks;
        }

        public Task<IReadOnlyCollection<RetrievedChunk>> SearchAsync(
            string question,
            IReadOnlyList<float> questionEmbedding,
            int maxResults,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(_chunks);
        }
    }

    private sealed class FakeChatCompletionService : IChatCompletionService
    {
        public Task<ChatCompletionResult> CompleteAsync(
            string systemPrompt,
            string userPrompt,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(new ChatCompletionResult("Revenue increased by 10 percent according to the retrieved context."));
        }
    }

    private sealed class FakeConversationRepository : IConversationRepository
    {
        public List<Conversation> Conversations { get; } = [];

        public Task AddAsync(Conversation conversation, CancellationToken cancellationToken)
        {
            Conversations.Add(conversation);
            return Task.CompletedTask;
        }

        public Task<Conversation?> GetByIdAsync(Guid conversationId, CancellationToken cancellationToken)
        {
            return Task.FromResult(Conversations.SingleOrDefault(conversation => conversation.Id == conversationId));
        }

        public Task UpdateAsync(Conversation conversation, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
