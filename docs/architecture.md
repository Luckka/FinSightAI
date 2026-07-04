# AI Financial Knowledge Platform Architecture

## Overview

The platform is a Clean Architecture .NET 8 system for uploading financial documents, indexing extracted text, and answering natural-language questions using a grounded RAG workflow.

The default runtime is free and local-first. It does not require paid AI APIs or paid cloud services.

## Runtime Components

- API: document upload, document query, reprocess, chat, and conversation endpoints.
- Worker: consumes ingestion messages and indexes documents asynchronously.
- PostgreSQL: relational persistence for documents, chunks, conversations, and messages.
- pgvector: enabled for future vector indexing and ANN search.
- Redis: included for future caching and rate limiting.
- Local storage and local file queue: development-friendly replacements for S3 and SQS.
- Local deterministic embeddings: free embedding generation for development and portfolio demos.
- Local grounded answer generation: free answer fallback without external LLM calls.
- Optional Ollama provider: free local LLM answer generation through `POST /api/chat`.

## Layering

- Domain: entities, lifecycle rules, result/error primitives.
- Application: use cases, interfaces, validation, RAG orchestration, agents.
- Infrastructure: EF Core, PostgreSQL, local storage, queueing, text extraction, local AI fallback.
- API: controllers and HTTP mapping only.
- Worker: background ingestion loop.

## Multi-Agent Flow

1. Query Understanding Agent normalizes the question and detects risk-analysis intent.
2. Research Agent embeds the question and retrieves relevant chunks.
3. Summarization Agent compresses retrieved context into a prompt-ready form.
4. Financial Risk Agent flags risk terms when relevant.
5. Final Answer Agent drafts a cautious grounded answer.
6. Validation Agent checks whether the answer is supportable by retrieved context.

## Current Trade-Offs

- Deterministic local embeddings are useful for a free runnable demo, but they are not equivalent to production semantic embeddings.
- Cosine search over persisted arrays is simple and free; native pgvector indexing should be used for larger datasets.
- Local deterministic chat completion allows running without OpenAI credentials.
- Ollama can be enabled for stronger local generation, but it requires local CPU/GPU/RAM resources.
- Local file queue is suitable for development and Docker Compose, while production should use SQS.
