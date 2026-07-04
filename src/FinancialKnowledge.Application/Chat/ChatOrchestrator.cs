using FinancialKnowledge.Application.Chat.Agents;
using FinancialKnowledge.Application.Conversations.Abstractions;
using FinancialKnowledge.Domain.Common;
using FinancialKnowledge.Domain.Conversations;

namespace FinancialKnowledge.Application.Chat;

public sealed class ChatOrchestrator
{
    private readonly QueryUnderstandingAgent _queryUnderstandingAgent;
    private readonly ResearchAgent _researchAgent;
    private readonly SummarizationAgent _summarizationAgent;
    private readonly FinancialRiskAgent _riskAgent;
    private readonly FinalAnswerAgent _finalAnswerAgent;
    private readonly ValidationAgent _validationAgent;
    private readonly IConversationRepository _conversationRepository;

    public ChatOrchestrator(
        QueryUnderstandingAgent queryUnderstandingAgent,
        ResearchAgent researchAgent,
        SummarizationAgent summarizationAgent,
        FinancialRiskAgent riskAgent,
        FinalAnswerAgent finalAnswerAgent,
        ValidationAgent validationAgent,
        IConversationRepository conversationRepository)
    {
        _queryUnderstandingAgent = queryUnderstandingAgent;
        _researchAgent = researchAgent;
        _summarizationAgent = summarizationAgent;
        _riskAgent = riskAgent;
        _finalAnswerAgent = finalAnswerAgent;
        _validationAgent = validationAgent;
        _conversationRepository = conversationRepository;
    }

    public async Task<Result<ChatResponse>> ExecuteAsync(
        ChatRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
        {
            return Result.Failure<ChatResponse>(
                Error.Validation("Chat.QuestionRequired", "Question is required."));
        }

        var conversation = request.ConversationId is { } conversationId
            ? await _conversationRepository.GetByIdAsync(conversationId, cancellationToken)
            : null;

        conversation ??= Conversation.Create();
        var isNewConversation = conversation.Messages.Count == 0;

        var userMessage = Message.Create(
            conversation.Id,
            MessageRole.User,
            request.Question);

        if (userMessage.IsFailure)
        {
            return Result.Failure<ChatResponse>(userMessage.Error);
        }

        conversation.AddMessage(userMessage.Value);

        var query = _queryUnderstandingAgent.Analyze(request.Question);
        var research = await _researchAgent.ResearchAsync(
            query.NormalizedQuestion,
            Math.Clamp(request.MaxSources, 1, 20),
            cancellationToken);

        if (research.Chunks.Count == 0)
        {
            const string insufficientAnswer = "I do not have enough information in the uploaded documents to answer this question.";
            var response = await SaveAssistantResponseAsync(
                conversation,
                isNewConversation,
                insufficientAnswer,
                research.Chunks,
                research.Warnings,
                [],
                false,
                null,
                null,
                cancellationToken);

            return Result.Success(response);
        }

        var summary = _summarizationAgent.Summarize(research.Chunks);
        var risks = _riskAgent.Analyze(query, research.Chunks);
        var draft = await _finalAnswerAgent.DraftAsync(query, summary, risks, cancellationToken);
        var validation = _validationAgent.Validate(draft.Answer, research.Chunks);

        var warnings = research.Warnings.Concat(validation.Warnings).ToArray();
        var finalAnswer = validation.IsGrounded
            ? draft.Answer
            : "The retrieved context is not strong enough to produce a grounded answer. Please upload more relevant source material or ask a narrower question.";

        var chatResponse = await SaveAssistantResponseAsync(
            conversation,
            isNewConversation,
            finalAnswer,
            research.Chunks,
            warnings,
            risks.Risks,
            validation.IsGrounded,
            draft.PromptTokens,
            draft.CompletionTokens,
            cancellationToken);

        return Result.Success(chatResponse);
    }

    private async Task<ChatResponse> SaveAssistantResponseAsync(
        Conversation conversation,
        bool isNewConversation,
        string answer,
        IReadOnlyCollection<RetrievedChunk> chunks,
        IReadOnlyCollection<string> warnings,
        IReadOnlyCollection<string> risks,
        bool isGrounded,
        int? promptTokens,
        int? completionTokens,
        CancellationToken cancellationToken)
    {
        var references = chunks.Select(chunk => new ReferencedDocument(
            chunk.DocumentId,
            chunk.ChunkId,
            chunk.FileName,
            chunk.SourcePage,
            chunk.Score));

        var assistantMessage = Message.Create(
            conversation.Id,
            MessageRole.Assistant,
            answer,
            promptTokens,
            completionTokens,
            references);

        if (assistantMessage.IsSuccess)
        {
            conversation.AddMessage(assistantMessage.Value);
        }

        if (isNewConversation)
        {
            await _conversationRepository.AddAsync(conversation, cancellationToken);
        }
        else
        {
            await _conversationRepository.UpdateAsync(conversation, cancellationToken);
        }

        var sources = chunks.Select(chunk => new ChatSource(
            chunk.DocumentId,
            chunk.ChunkId,
            chunk.FileName,
            chunk.SourcePage,
            chunk.Score,
            chunk.Content.Length <= 400 ? chunk.Content : chunk.Content[..400]))
            .ToArray();

        return new ChatResponse(
            conversation.Id,
            answer,
            sources,
            warnings,
            risks,
            isGrounded);
    }
}
