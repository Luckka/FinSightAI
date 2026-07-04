using FinancialKnowledge.Api.Contracts;
using FinancialKnowledge.Api.Infrastructure;
using FinancialKnowledge.Application.Documents.Get;
using FinancialKnowledge.Application.Documents.List;
using FinancialKnowledge.Application.Documents.Reprocess;
using FinancialKnowledge.Application.Documents.Upload;
using Microsoft.AspNetCore.Mvc;

namespace FinancialKnowledge.Api.Controllers;

[ApiController]
[Route("api/documents")]
public sealed class DocumentsController : ControllerBase
{
    [HttpPost("upload")]
    [RequestSizeLimit(100_000_000)]
    public async Task<IActionResult> Upload(
        [FromForm] UploadDocumentRequest request,
        [FromServices] UploadDocumentUseCase useCase,
        CancellationToken cancellationToken)
    {
        if (request.File is null)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Document.FileRequired",
                Detail = "A document file is required."
            });
        }

        await using var stream = request.File.OpenReadStream();
        var command = new UploadDocumentCommand(
            request.File.FileName,
            request.File.ContentType,
            request.File.Length,
            stream,
            GetCorrelationId());

        var result = await useCase.ExecuteAsync(command, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpGet]
    public async Task<IActionResult> List(
        [FromServices] ListDocumentsUseCase useCase,
        CancellationToken cancellationToken)
    {
        var documents = await useCase.ExecuteAsync(cancellationToken);
        return Ok(documents);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        [FromServices] GetDocumentByIdUseCase useCase,
        CancellationToken cancellationToken)
    {
        var result = await useCase.ExecuteAsync(id, cancellationToken);
        return result.ToActionResult(this);
    }

    [HttpPost("{id:guid}/reprocess")]
    public async Task<IActionResult> Reprocess(
        Guid id,
        [FromBody] ReprocessDocumentRequest? request,
        [FromServices] ReprocessDocumentUseCase useCase,
        CancellationToken cancellationToken)
    {
        var correlationId = string.IsNullOrWhiteSpace(request?.CorrelationId)
            ? GetCorrelationId()
            : request.CorrelationId!;

        var result = await useCase.ExecuteAsync(id, correlationId, cancellationToken);
        return result.ToActionResult(this);
    }

    private string GetCorrelationId()
    {
        if (HttpContext.Request.Headers.TryGetValue("X-Correlation-Id", out var correlationId) &&
            !string.IsNullOrWhiteSpace(correlationId))
        {
            return correlationId.ToString();
        }

        return HttpContext.TraceIdentifier;
    }
}
