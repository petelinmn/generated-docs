---
title: "Working with LLM APIs: basics"
lang: en
track: llm
kind: module
doc: basics
slug: 03-llm-apis
part: 1
tags: [llm,api,rest,streaming,sse,rate-limit,retry,backoff,token-cost]
versions: "Python 3.12+ (checked on 3.15); provider-neutral, no network calls"
status: draft
updated: 2026-12-03
---

# Working with LLM APIs: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 01](../01-how-llms-work/overview.en.md) and [module 02](../02-prompt-engineering/overview.en.md). The code was run on Python 3.15 without a network.

## Request shape

| Field | Meaning |
|---|---|
| `model` | the model identifier |
| `messages` | history: roles `user` and `assistant` |
| system message | permanent rules (differs by provider) |
| `max_tokens` | the limit of the answer length |
| `temperature` etc. | sampling parameters ([module 01](../01-how-llms-work/basics.en.md#sampling-and-temperature)) |

A comparison of two styles (the model identifier is a placeholder):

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

In the Anthropic Messages API style the system instruction is a separate top-level field and `max_tokens` is mandatory; in the OpenAI Chat Completions style the system is the first message. Check the exact fields against the documentation ([Claude](../../../claude/modules/02-messages-api/overview.en.md)).

## Stateless

The server does not remember previous requests: you send the whole history again and add the assistant's answer to it yourself. That is why a long dialogue gets more expensive ([token economics](../01-how-llms-work/advanced.en.md#token-economics)).

## Keys and security

- A key is a secret: an environment variable or a secrets manager, not code and not the repository.
- Do not send a key to the browser: call the API from a server.
- Limit the key's rights and budget.

## An SDK or raw HTTP

A provider's SDK takes care of authentication, retries, types and streaming. Raw HTTP is for understanding and rare cases.

## Common beginner mistakes

- ❌ A key in code → ✅ an environment variable.
- ❌ Expecting the server to remember the dialogue → ✅ send the history.
- ❌ Not setting an answer limit → ✅ set `max_tokens` consciously.
- ❌ Calling a real API in tests → ✅ a stub.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [02 · Prompt engineering](../02-prompt-engineering/overview.en.md)

## Sources

- [Messages API — Anthropic](https://docs.anthropic.com/en/api/messages)
- [Chat Completions — OpenAI API reference](https://platform.openai.com/docs/api-reference/chat)
