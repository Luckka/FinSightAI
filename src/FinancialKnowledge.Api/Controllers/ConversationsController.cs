using FinancialKnowledge.Application.Conversations.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace FinancialKnowledge.Api.Controllers;

[ApiController]
[Route("api/conversations")]
public sealed class ConversationsController : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        [FromServices] IConversationRepository repository,
        CancellationToken cancellationToken)
    {
        var conversation = await repository.GetByIdAsync(id, cancellationToken);
        return conversation is null ? NotFound() : Ok(conversation);
    }
}
