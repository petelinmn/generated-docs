---
title: "Working with LLM APIs: advanced"
lang: en
track: llm
kind: module
doc: advanced
slug: 03-llm-apis
part: 1
tags: [llm,api,rest,streaming,sse,rate-limit,retry,backoff,token-cost]
versions: "Python 3.12+ (checked on 3.15); provider-neutral, no network calls"
status: draft
updated: 2026-12-03
---

# Working with LLM APIs: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md).

## Streaming

The server can return the answer in parts as **Server-Sent Events** (SSE): `data: ...` lines separated by blank lines. The client parses them and shows the text as it arrives. Below is a **simplified** format: real providers' events are typed and more complex, so check the documentation.

```python
import json

RAW = [
    'event: content_block_delta',
    'data: {"delta": {"text": "Hel"}}',
    '',
    'data: {"delta": {"text": "lo"}}',
    '',
    ': keep-alive comment',
    'data: {"delta": {"text": "!"}}',
    '',
    'data: [DONE]',
]

def parse_sse(lines):
    for line in lines:
        if line.startswith("data: "):
            payload = line[6:]
            if payload == "[DONE]":
                return
            yield json.loads(payload)

text = ""
for event in parse_sse(RAW):
    text += event["delta"]["text"]
    print("partial:", text)
print("final:", text)
```

```text
partial: Hel
partial: Hello
partial: Hello!
final: Hello!
```

Comment lines (`: ...`) and service events are skipped, `[DONE]` ends the stream.

## Retries and limits

`429` (limit) and `5xx` (server failure) errors are temporary. Retry with **exponential backoff and jitter** and respect the server's wait hint if there is one (the `retry-after` header). The delay and the "sleep" are passed as a parameter, so the code is easy to test:

```python
import random

class RateLimited(Exception):
    def __init__(self, retry_after=None):
        self.retry_after = retry_after

def call_with_retry(fn, attempts=4, base=1.0, cap=30.0, sleep=lambda s: None, rng=random.Random(0)):
    for n in range(attempts):
        try:
            return fn()
        except RateLimited as e:
            if n == attempts - 1:
                raise
            # honour the server hint, else exponential backoff with full jitter
            delay = e.retry_after if e.retry_after is not None else rng.uniform(0, min(cap, base * 2 ** n))
            print(f"attempt {n + 1} limited, sleeping {delay:.2f}s")
            sleep(delay)

state = {"calls": 0}
def flaky():
    state["calls"] += 1
    if state["calls"] < 3:
        raise RateLimited(retry_after=2.0 if state["calls"] == 1 else None)
    return "ok"

print(call_with_retry(flaky), "after", state["calls"], "calls")
```

```text
attempt 1 limited, sleeping 2.00s
attempt 2 limited, sleeping 1.69s
ok after 3 calls
```

The first time the server's hint worked (2.00 s), the second time a random delay. Do not retry client errors (`400`, `401`): a retry will not help. Requests that change state need idempotency.

## Cost

The price is counted separately for input and output tokens. The prices in the example are **illustrative**:

```python
# illustrative prices, NOT real: dollars per million tokens
PRICE_IN, PRICE_OUT = 3.0, 15.0

def cost(tokens_in, tokens_out):
    return tokens_in / 1e6 * PRICE_IN + tokens_out / 1e6 * PRICE_OUT

def chat_cost(turns, user_tokens=100, answer_tokens=200):
    total, history = 0.0, 0
    for _ in range(turns):
        total += cost(history + user_tokens, answer_tokens)  # whole history is resent
        history += user_tokens + answer_tokens
    return total

for t in (1, 10, 20):
    print(f"{t:2} turns: ${chat_cost(t):.4f}")
print("20 turns vs 20 x one turn:", round(chat_cost(20) / (20 * chat_cost(1)), 2))
```

```text
 1 turns: $0.0033
10 turns: $0.0735
20 turns: $0.2370
20 turns vs 20 x one turn: 3.59
```

Over 20 turns a dialogue costs 3.59 times more than 20 independent single-turn requests because the history is sent again. Costs are lowered by trimming the history, short summaries and caching ([caching in Claude](../../../claude/modules/05-prompt-caching/overview.en.md)).

## Timeouts

Set a timeout for the connection and for the response; for a stream, for the pause between events. Without a timeout a hung call blocks a thread.

## Best practices

- Replace the client with a stub in tests.
- Log the request identifier and token counts, not secrets.
- Limit the number of retries and the total time.
- Count the cost before scaling.

## Common mistakes

- ❌ A retry without delay → ✅ exponential with jitter.
- ❌ Retrying any error → ✅ only temporary ones.
- ❌ Endless retries → ✅ a limit.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)
- In Python: [Control flow and functions](../../../python/modules/03-control-flow-and-functions/overview.en.md)

## Sources

- [Server-sent events — MDN](https://developer.mozilla.org/en-US/docs/Web/API/Server-sent_events/Using_server-sent_events)
- [Exponential Backoff And Jitter — AWS Architecture Blog](https://aws.amazon.com/blogs/architecture/exponential-backoff-and-jitter/)
- [Rate limits — Anthropic](https://docs.anthropic.com/en/api/rate-limits)
