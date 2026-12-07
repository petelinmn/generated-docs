---
title: "Provider SDKs: basics"
lang: en
track: llm
kind: library
doc: basics
slug: provider-sdks
part: 1
tags: [llm-api, sdk, anthropic, openai, retries]
versions: "anthropic 2.17.0, openai 3.63.0, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Provider SDKs: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The `fakes.py` transport feeds prepared HTTP replies to the real clients. `MODEL` stands for an OpenAI model name: take a current one from the documentation.

## Installation and keys

```bash
uv add anthropic openai
export ANTHROPIC_API_KEY=...      # never commit keys
export OPENAI_API_KEY=...
```

## One request in two SDKs

```python
from fakes import LOG, claude, claude_reply, gpt, gpt_reply

a = claude(claude_reply("Hello from Claude"))
r = a.messages.create(model="claude-sonnet-5-5", max_tokens=100, system="Be brief.",
                      messages=[{"role": "user", "content": "Hi"}])
print(r.content[0].text, r.stop_reason, r.usage.input_tokens, r.usage.output_tokens)

o = gpt(gpt_reply("Hello from GPT"))
r = o.responses.create(model="MODEL", instructions="Be brief.", input="Hi")
print(r.output_text, r.status, r.usage.input_tokens, r.usage.output_tokens)

for path, body in LOG:
    print(path, sorted(body))
```

```text
Hello from Claude end_turn 12 5
Hello from GPT completed 12 5
/v1/messages ['max_tokens', 'messages', 'model', 'system']
/v1/responses ['input', 'instructions', 'model']
```

| Meaning | Anthropic Messages | OpenAI Responses |
|---|---|---|
| Instructions | `system` | `instructions` |
| Input | `messages` | `input` |
| Reply limit | `max_tokens`, required | `max_output_tokens`, optional |
| Reply text | `content` blocks | `output_text` |
| End of generation | `stop_reason` | `status` |

## Chat Completions

Many providers and local servers mimic the earlier OpenAI format:

```python
from fakes import gpt

reply = (200, {"id": "c1", "object": "chat.completion", "created": 0, "model": "MODEL",
               "choices": [{"index": 0, "finish_reason": "stop", "message": {"role": "assistant", "content": "hi"}}],
               "usage": {"prompt_tokens": 3, "completion_tokens": 1, "total_tokens": 4}})
r = gpt(reply).chat.completions.create(model="MODEL", messages=[
    {"role": "system", "content": "Be brief."}, {"role": "user", "content": "Hi"}])
print(r.choices[0].message.content, r.choices[0].finish_reason, r.usage.prompt_tokens)
```

```text
hi stop 3
```

Compatibility is usually partial: check parameters, tools and structured output on the particular server.

## Related materials

- [Advanced theory](advanced.en.md)
- [03 · Working with APIs](../../modules/03-llm-apis/overview.en.md)
- [15 · LLMs in production](../../modules/15-production/overview.en.md)
- [Anthropic SDK](../../../claude/libraries/anthropic-sdk/overview.en.md)
- [05 · Tool use](../../modules/05-tool-use/overview.en.md)

## Sources

- [Anthropic Python SDK](https://github.com/anthropics/anthropic-sdk-python)
- [OpenAI Python SDK](https://github.com/openai/openai-python)
- [Anthropic API errors](https://platform.claude.com/docs/en/api/errors)
- [OpenAI error codes](https://platform.openai.com/docs/guides/error-codes)
- [OpenAI Responses API](https://platform.openai.com/docs/api-reference/responses)
