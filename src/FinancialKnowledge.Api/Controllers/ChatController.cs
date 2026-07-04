using FinancialKnowledge.Api.Contracts;
using FinancialKnowledge.Api.Infrastructure;
using FinancialKnowledge.Application.Chat;
using Microsoft.AspNetCore.Mvc;

namespace FinancialKnowledge.Api.Controllers;

[ApiController]
[Route("api/chat")]
public sealed class ChatController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Chat(
        [FromBody] ChatApiRequest request,
        [FromServices] ChatOrchestrator orchestrator,
        CancellationToken cancellationToken)
    {
        var result = await orchestrator.ExecuteAsync(
            new ChatRequest(
                request.Question,
                request.ConversationId,
                request.MaxSources ?? 5),
            cancellationToken);

        return result.ToActionResult(this);
    }
}
