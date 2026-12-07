---
title: "Provider SDKs"
lang: en
track: llm
kind: library
doc: overview
slug: provider-sdks
part: 1
levels: [1, 2, 3, 4]
tags: [llm-api, sdk, anthropic, openai, retries]
versions: "anthropic 2.17.0, openai 3.63.0, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Provider SDKs

🌐 [Русский](overview.ru.md) · **English**

> The official language-model API clients: what they do for you and how they differ.

## In short

A provider SDK is a typed HTTP client: authentication, serialisation, retries, timeouts, streaming and exceptions. Request shapes are alike in meaning but differ in detail, so a thin adapter in your application helps. The examples use the real Anthropic and OpenAI SDKs with a fake transport: no key or network, and the model replies are invented.

## Key ideas

- The key comes only from the environment.
- System instructions: `system` in Anthropic, `instructions` in OpenAI Responses.
- The SDK retries transient errors itself.
- Check whether the reply was truncated.
- Count tokens from `usage`.
- The model name is configuration, not a constant in code.

## Minimal example

```python
import anthropic

client = anthropic.Anthropic()          # reads ANTHROPIC_API_KEY
reply = client.messages.create(model="claude-sonnet-5-5", max_tokens=1024,
                               messages=[{"role": "user", "content": "Hi"}])
```

## When to use and when not

| Situation | Choice |
|---|---|
| One provider | its official SDK directly |
| Two providers, simple requests | your own adapter |
| Many providers | an aggregator library or a gateway |
| A language without an SDK | plain HTTP, with your own retries |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | installation, a first request in two SDKs |
| [2. Advanced theory](advanced.en.md) | errors, retries, streaming, your own adapter |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm provider-sdks level 5` |
| 6. Tests | not created yet — `/learn llm provider-sdks level 6` |

## Related materials

- [03 · Working with APIs](../../modules/03-llm-apis/overview.en.md)
- [15 · LLMs in production](../../modules/15-production/overview.en.md)
- [Anthropic SDK](../../../claude/libraries/anthropic-sdk/overview.en.md)
- [05 · Tool use](../../modules/05-tool-use/overview.en.md)
