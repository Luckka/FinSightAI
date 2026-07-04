# AI Financial Knowledge Platform

Portfolio-grade .NET 8 backend for financial document ingestion, retrieval-augmented question answering, and explicit multi-agent analysis.

This project is designed to run **100% free and local-first** by default. It does not require OpenAI, AWS, paid vector databases, or paid infrastructure to run.

## Features

- Clean Architecture solution structure.
- Document upload, listing, lookup, and reprocessing APIs.
- Background ingestion worker.
- File validation and upload policy.
- Local storage abstraction, ready for S3 implementation.
- Local file queue abstraction, ready for SQS implementation.
- PostgreSQL persistence with pgvector enabled.
- Free local deterministic embeddings persisted with document chunks.
- Free local grounded answer generation fallback.
- Free PDF, DOCX, TXT, and CSV text extraction.
- Conversation and message history.
- RAG chat workflow with sources.
- Explicit multi-agent orchestration.
- Docker Compose for API, worker, PostgreSQL/pgvector, and Redis.
- Unit and integration tests.

## Solution Structure

```text
src/
  FinancialKnowledge.Api
  FinancialKnowledge.Application
  FinancialKnowledge.Domain
  FinancialKnowledge.Infrastructure
  FinancialKnowledge.Worker
  FinancialKnowledge.Shared
tests/
  FinancialKnowledge.UnitTests
  FinancialKnowledge.IntegrationTests
```

## Run Locally

```bash
dotnet build FinancialKnowledge.sln
dotnet test FinancialKnowledge.sln
docker compose up --build
```

The API and worker apply EF Core migrations on startup in the local Docker/dev setup.

No paid API key is required for the default experience.

API base URL:

```text
http://localhost:8080
```

Swagger UI:

```text
http://localhost:8080/swagger
```

## API Examples

Upload a document:

```bash
curl -X POST http://localhost:8080/api/documents/upload \
  -H "X-Correlation-Id: demo-001" \
  -F "file=@samples/financial-report-demo.txt;type=text/plain"
```

List documents:

```bash
curl http://localhost:8080/api/documents
```

Get document:

```bash
curl http://localhost:8080/api/documents/{documentId}
```

Reprocess document:

```bash
curl -X POST http://localhost:8080/api/documents/{documentId}/reprocess \
  -H "Content-Type: application/json" \
  -d '{"correlationId":"demo-reprocess-001"}'
```

Ask a question:

```bash
curl -X POST http://localhost:8080/api/chat \
  -H "Content-Type: application/json" \
  -d '{"question":"What financial risks are mentioned?","maxSources":5}'
```

Get conversation:

```bash
curl http://localhost:8080/api/conversations/{conversationId}
```

Health check:

```bash
curl http://localhost:8080/health
```

## Configuration

Important sections:

- `Database:ConnectionString`
- `LocalStorage:RootPath`
- `LocalQueue:RootPath`
- `DocumentUpload:MaximumFileSizeBytes`
- `DocumentUpload:AllowedContentTypes`
- `Chunking:ChunkSizeTokens`
- `Chunking:ChunkOverlapTokens`

No secrets are hardcoded. The local Docker password is development-only.

## Free Local AI Strategy

The default implementation uses:

- deterministic local embeddings based on SHA-256-derived vectors;
- persisted chunk embeddings in PostgreSQL;
- cosine similarity plus keyword scoring for retrieval;
- local grounded answer composition;
- no external LLM calls.

This keeps the project fully runnable without paid services. The Application layer already defines `IEmbeddingService`, `IVectorSearchService`, and `IChatCompletionService`, so OpenAI, Ollama, Bedrock, or another provider can be plugged in later without changing controllers or domain logic.

## Optional Ollama Integration

Ollama can be used as a free local LLM provider for better answer generation.

Install Ollama, then pull a model:

```bash
ollama pull llama3.1
```

Run Ollama locally. Its default API is:

```text
http://localhost:11434
```

Enable it with configuration:

```json
{
  "Ollama": {
    "Enabled": true,
    "BaseUrl": "http://localhost:11434",
    "ChatModel": "llama3.1",
    "TimeoutSeconds": 120,
    "FallbackToLocalOnError": true
  }
}
```

When enabled, the RAG `FinalAnswerAgent` calls Ollama through `IChatCompletionService`. If Ollama is unavailable and fallback is enabled, the app returns to the built-in local grounded response.

## Architecture Notes

Controllers call Application use cases only. Application depends on Domain and declares interfaces. Infrastructure implements those interfaces. Worker consumes queue messages and invokes the ingestion use case.

The RAG flow is explicit and testable:

1. Query Understanding
2. Research
3. Summarization
4. Financial Risk Analysis
5. Final Answer
6. Grounding Validation

Answers include sources and warn when retrieved context is insufficient.

## Future Improvements

- Add optional OpenAI chat/embedding implementations.
- Move from `real[]` cosine search to native pgvector ANN indexing for larger datasets.
- Add S3 and SQS implementations.
- Add authentication and tenant authorization.
- Add Serilog, OpenTelemetry traces, metrics, and dashboards.
- Add EF migrations and richer integration tests with Testcontainers.
- Add Redis-backed caching and rate limiting.

## LinkedIn Summary

Built a free, local-first AI Financial Knowledge Platform in .NET 8 using Clean Architecture, PostgreSQL, pgvector-ready persistence, Docker, background workers, RAG, and explicit multi-agent orchestration. The system supports financial document upload, async ingestion, PDF/DOCX/TXT/CSV extraction, persisted local embeddings, grounded Q&A with sources, risk-oriented analysis, conversation history, and extension points for Ollama, OpenAI, AWS S3/SQS, Redis, and observability.
