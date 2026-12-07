---
title: "Provider SDKs: advanced"
lang: en
track: llm
kind: library
doc: advanced
slug: provider-sdks
part: 1
tags: [llm-api, sdk, anthropic, openai, retries]
versions: "anthropic 2.17.0, openai 3.63.0, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Provider SDKs: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Behaviour under load and your own adapter.

## Retries and timeouts

```python
import anthropic
import openai

for sdk in (anthropic, openai):
    print(sdk.__name__, "retries:", sdk.DEFAULT_MAX_RETRIES, "read timeout:", sdk.DEFAULT_TIMEOUT.read)
```

```text
anthropic retries: 2 read timeout: 600
openai retries: 2 read timeout: 600
```

```python
import anthropic
from fakes import LOG, claude, claude_reply, error

client = claude(error(429), error(529, "overloaded_error"), claude_reply("third time"))
print(client.messages.create(model="claude-sonnet-5-5", max_tokens=100,
                             messages=[{"role": "user", "content": "Hi"}]).content[0].text, len(LOG), "requests")

LOG.clear()
try:
    claude(error(400, "invalid_request_error"), max_retries=5).messages.create(
        model="claude-sonnet-5-5", max_tokens=100, messages=[{"role": "user", "content": "Hi"}])
except anthropic.BadRequestError as e:
    print(type(e).__name__, e.status_code, len(LOG), "request")
```

```text
third time 3 requests
BadRequestError 400 1 request
```

The SDK retried the transient errors (429, 529) itself but not the 400, even with `max_retries=5`. The default timeout is long: set your own (`timeout=`) for interactive requests.

## A thin adapter

```python
# adapter.py
from dataclasses import dataclass


@dataclass
class Answer:
    text: str
    truncated: bool
    input_tokens: int
    output_tokens: int


class Claude:
    def __init__(self, client, model):
        self.client, self.model = client, model

    def ask(self, system, prompt):
        r = self.client.messages.create(model=self.model, max_tokens=1024, system=system,
                                        messages=[{"role": "user", "content": prompt}])
        text = "".join(b.text for b in r.content if b.type == "text")
        return Answer(text, r.stop_reason == "max_tokens", r.usage.input_tokens, r.usage.output_tokens)


class OpenAIResponses:
    def __init__(self, client, model):
        self.client, self.model = client, model

    def ask(self, system, prompt):
        r = self.client.responses.create(model=self.model, instructions=system, input=prompt)
        return Answer(r.output_text, r.status == "incomplete", r.usage.input_tokens, r.usage.output_tokens)
```

```python
from adapter import Claude, OpenAIResponses
from fakes import claude, claude_reply, gpt, gpt_reply

for llm in (Claude(claude(claude_reply("Paris", "max_tokens")), "claude-sonnet-5-5"),
            OpenAIResponses(gpt(gpt_reply("Paris")), "MODEL")):
    print(llm.ask("Answer in one word.", "Capital of France?"))
```

```text
Answer(text='Paris', truncated=True, input_tokens=12, output_tokens=5)
Answer(text='Paris', truncated=False, input_tokens=12, output_tokens=5)
```

The adapter evens out only what the application uses. Keep provider-specific features (caching, citations, reasoning) reachable in that provider's adapter.

## Concurrent requests

For asyncio there are `AsyncAnthropic` and `AsyncOpenAI`. Cap the concurrency:

```python
import asyncio


async def call(i, limit, state):
    async with limit:                      # cap concurrent requests to stay under the rate limit
        state["now"] += 1
        state["peak"] = max(state["peak"], state["now"])
        await asyncio.sleep(0.01)          # stands for `await client.messages.create(...)`
        state["now"] -= 1
        return i


async def main():
    limit, state = asyncio.Semaphore(3), {"now": 0, "peak": 0}
    results = await asyncio.gather(*(call(i, limit, state) for i in range(10)))
    print(len(results), "done, peak concurrency", state["peak"])


asyncio.run(main())
```

```text
10 done, peak concurrency 3
```

## Related materials

- [Expert theory](expert.en.md)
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
