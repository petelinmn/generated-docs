---
title: "Working with LLM APIs"
lang: en
track: llm
kind: module
doc: overview
slug: 03-llm-apis
part: 1
levels: [1, 2, 3, 4]
tags: [llm,api,rest,streaming,sse,rate-limit,retry,backoff,token-cost]
versions: "Python 3.12+ (checked on 3.15); provider-neutral, no network calls"
status: draft
updated: 2026-12-07
---

# Working with LLM APIs

🌐 [Русский](overview.ru.md) · **English**

> An LLM over an API is an ordinary HTTP request with a message history; streaming, retries with backoff and token accounting make it reliable.

## In short

Providers offer an HTTP API: you send a model, messages and parameters and get the answer whole or as a stream. Provider formats are similar but differ in details (where the system message lives, whether `max_tokens` is mandatory). Network calls are unreliable, so you need retries with exponential backoff, timeouts and cost accounting.

## Key ideas

- **A request is stateless:** the whole history is sent every time.
- **The system message** is passed differently by different providers.
- **Streaming** (SSE) shows the answer as it is generated.
- **Limits and 429/5xx errors** are handled with retries, backoff and jitter.
- **Cost = input and output tokens × price**, and history makes a dialogue more expensive.
- **API keys are secrets:** only through environment variables.
- **Tests do not touch the network:** the client is replaced by a stub.

## Minimal example

```python
import json

def anthropic_style(model, system, user, max_tokens):
    # system is a top-level field; max_tokens is required
    return {"model": model, "max_tokens": max_tokens, "system": system,
            "messages": [{"role": "user", "content": user}]}

def openai_style(model, system, user):
    # system is just the first message
    return {"model": model,
            "messages": [{"role": "system", "content": system},
                         {"role": "user", "content": user}]}

a = anthropic_style("<model>", "Be brief.", "Hi", 256)
o = openai_style("<model>", "Be brief.", "Hi")
print(json.dumps(a))
print(json.dumps(o))
print("same messages count:", len(a["messages"]), len(o["messages"]))
```

```text
{"model": "<model>", "max_tokens": 256, "system": "Be brief.", "messages": [{"role": "user", "content": "Hi"}]}
{"model": "<model>", "messages": [{"role": "system", "content": "Be brief."}, {"role": "user", "content": "Hi"}]}
same messages count: 1 2
```

These requests are only data; no network is called. Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to do |
|---|---|
| Calling a model from your code | the provider API or an SDK |
| You just need a chat for yourself | a ready-made chat client |
| Independence from a provider is needed | a thin layer of your own over the API |

- ❌ Do not keep a key in code or in the repository.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | request shape, roles, parameters, keys |
| [2. Advanced theory](advanced.en.md) | streaming, retries, cost |
| [3. Expert theory](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm 03-llm-apis level 5` |
| 6. Tests | not created yet — `/learn llm 03-llm-apis level 6` |

## Related materials

- [Multimodality](../06a-multimodality/overview.en.md)
- Before: [01 · How LLMs work](../01-how-llms-work/overview.en.md), [02 · Prompt engineering](../02-prompt-engineering/overview.en.md)
- In the Claude track: [Messages API](../../../claude/modules/02-messages-api/overview.en.md)
- In Python: [Control flow and functions](../../../python/modules/03-control-flow-and-functions/overview.en.md)
- [Provider SDKs](../../libraries/provider-sdks/overview.en.md)
- [Recipe: a chatbot with history](../../recipes/chat-with-history/overview.en.md)
- [01 · The first chat (.NET AI)](../../../dotnet-ai/modules/01-first-chat/overview.en.md)
