---
title: "Project: a Claude API service"
lang: en
track: claude
kind: project
doc: overview
slug: api-service
part: 2
tags: [claude-api, streaming, structured-output, service]
status: draft
updated: 2026-12-04
---

# Project: a Claude API service

🌐 [Русский](overview.ru.md) · **English**

> We build a small HTTP service that answers requests through Claude: a streamed answer and structured JSON. It reinforces the Messages API, streaming, structured output and prompt caching.

**Uses modules:** [02 · Messages API](../../modules/02-messages-api/overview.en.md), [04 · Structured output](../../modules/04-structured-output/overview.en.md), [05 · Prompt caching](../../modules/05-prompt-caching/overview.en.md), [17 · Production](../../modules/17-production/overview.en.md)  
**Helpful materials:** [Anthropic SDK](../../libraries/anthropic-sdk/overview.en.md)  
**Time:** ~5–7 h

## Requirements

### Mandatory

- Endpoint `POST /summarize`: accepts text and returns the answer as a stream (server-sent events).
- Endpoint `POST /extract`: returns data strictly matching a JSON schema and validates it on the service side.
- The API key comes only from an environment variable; the model and the token limit live in settings.
- API error handling: rate limits, overload, a broken stream — a clear response to the client and a retry with a delay where appropriate.
- Tests without the network: the API client is replaced with a stub.

### Extra

- Prompt caching for a long system prompt.
- Token and cost accounting in the logs of each request.
- A per-client rate limit.

## Architecture

```mermaid
flowchart LR
    C[Client] --> S[HTTP service]
    S --> V[Validation]
    V --> A[Claude Messages API]
    A -->|stream| S
    A -->|JSON by schema| V2[Schema check]
    V2 --> S
```

The Claude client is created in one place and passed to handlers so it is easy to replace in tests.

## Stages

1. The service skeleton and settings from the environment.
2. `/summarize` without streaming, then with streaming.
3. `/extract` with a schema and result validation.
4. Error handling and retries.
5. Tests with a client stub.
6. Extra: caching, token accounting, limits.
7. A README with request examples.

## Definition of done

- Tests pass without a key and without the network.
- An invalid model response does not reach the client as a success.
- The key does not get into the code or the logs.
- A streamed response closes correctly when the client disconnects.

## Hints

<details><summary>Stuck on streaming</summary>

First make it work without streaming, then switch the call to a streaming one and hand fragments to the client as they arrive ([02 · Messages API](../../modules/02-messages-api/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).
