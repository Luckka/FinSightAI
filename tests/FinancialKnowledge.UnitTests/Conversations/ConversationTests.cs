using FinancialKnowledge.Domain.Conversations;

namespace FinancialKnowledge.UnitTests.Conversations;

public sealed class ConversationTests
{
    [Fact]
    public void AddMessage_WithMatchingConversation_AddsMessage()
    {
        var conversation = Conversation.Create();
        var message = Message.Create(
            conversation.Id,
            MessageRole.User,
            "What risks are disclosed in this report?").Value;

        var result = conversation.AddMessage(message);

        Assert.True(result.IsSuccess);
        Assert.Single(conversation.Messages);
    }

    [Fact]
    public void AddMessage_WithDifferentConversation_ReturnsFailure()
    {
        var conversation = Conversation.Create();
        var message = Message.Create(
            Guid.NewGuid(),
            MessageRole.User,
            "What risks are disclosed in this report?").Value;

        var result = conversation.AddMessage(message);

        Assert.True(result.IsFailure);
        Assert.Empty(conversation.Messages);
    }
}
