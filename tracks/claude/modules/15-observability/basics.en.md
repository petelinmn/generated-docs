---
title: "Observability: fundamentals"
lang: en
track: claude
kind: module
doc: basics
slug: 15-observability
part: 3
tags: [claude, observability, opentelemetry, usage, cost]
versions: "Claude Code 2.1.332; anthropic 2.14.0; Usage and Cost Analytics API"
status: draft
updated: 2026-12-24
---

# Observability: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Messages API](../02-messages-api/overview.en.md), [14 · Evals](../14-evals/overview.en.md)

## What this module is about

An application on the API costs money and sometimes fails and without records it is impossible to answer how much a request cost, how fast it ran and how it ended. The module explains what is worth watching, how to write one JSON line per request taking the cache into account and how not to write too much into the log; the through scenario in Python runs the function `logged_create` from the module on a fake client and counts the cost. It builds on [module 02](../02-messages-api/basics.en.md) (the response fields: `usage`, `stop_reason`) and [module 05](../05-prompt-caching/basics.en.md) (reading and writing the cache are priced differently). General principles of logs and metrics are in the [observability](../../../observability/overview.en.md) track.

By the end of the module the reader can:

- name what to watch in API calls;
- write a structured log line for every request;
- compute cost taking cached tokens into account;
- not record request texts and keys.

## How this was checked

The logging function ran with the `anthropic` 2.14.0 SDK against a local stand-in. Claude Code 2.1.332 telemetry was checked for real: it was sent to a local OTLP receiver. The Analytics API needs an admin key and was not called.

## What to watch

| Question | Where from |
|---|---|
| what does it cost | `usage` |
| how fast | request time and time to first token |
| how did it end | `stop_reason`, error status |
| which request was it | `request-id` |

## Log every request

```python
# usage_log.py
import json
import time

# USD per million tokens: (input, output, cache read). Check the pricing page before relying on it.
PRICES = {"claude-opus-5-5": (4.00, 20.00, 0.20), "claude-sonnet-5-5": (2.00, 10.00, 0.10)}


def cost_usd(model, input_tokens, output_tokens, cache_read=0, cache_write_5m=0):
    price_in, price_out, price_read = PRICES[model]
    return (input_tokens * price_in + output_tokens * price_out
            + cache_read * price_read + cache_write_5m * price_in * 1.25) / 1_000_000


def logged_create(client, log=print, **params):
    started = time.perf_counter()
    response = client.messages.create(**params)
    u = response.usage
    log(json.dumps({
        "model": response.model, "request_id": response._request_id, "stop_reason": response.stop_reason,
        "latency_ms": round((time.perf_counter() - started) * 1000),
        "input_tokens": u.input_tokens, "output_tokens": u.output_tokens,
        "cache_read": u.cache_read_input_tokens or 0, "cache_write": u.cache_creation_input_tokens or 0,
        "cost_usd": round(cost_usd(response.model, u.input_tokens, u.output_tokens,
                                   u.cache_read_input_tokens or 0, u.cache_creation_input_tokens or 0), 6),
    }))
    return response
```

Each line is one JSON object: easy to search and aggregate. Prompt and reply texts are deliberately not logged: they may hold personal data.

Total input is three fields: `input_tokens` (after the last cache breakpoint), `cache_creation_input_tokens` and `cache_read_input_tokens`. They are priced differently.

The prices in the code are a snapshot (USD per million tokens); they change, and some models price long prompts differently.

## Console

Organisation usage and cost are visible in the Claude Console with no code of your own.

## Common beginner mistakes

- Counting `input_tokens` only and losing the cached part.
- Not keeping the `request-id`.
- Logging prompts and keys.

## An analogy: a meter and a receipt

Every request is a taxi ride: the receipt shows the route, time and cost. If the receipt is lost a dispute with the driver cannot be settled. The `request-id` is the receipt number by which support finds a specific ride and the receipt has no address of the passenger: personal data is not copied there.

```mermaid
flowchart TD
  A[application] --> L[logged_create]
  L --> API[messages.create]
  API --> L
  L --> J[one JSON line: model, request_id, stop_reason, tokens, cost]
  J --> S[log storage]
  S --> Q[search and aggregation]
```

## A scenario: one log line per request

`cost_usd` and `logged_create` are taken from the module unchanged. The class `FakeMessages` replaces the client: it returns a response with the given `usage` and a request number so the scenario needs no key and no network. The first request writes 5000 tokens into the cache and the second reads them. The prices in `PRICES` are a snapshot from the module; check them against the pricing page before use. The script `usage_log.py` uses only the standard library (Python 3.13):

```python
"""logged_create from the module, run against a fake client (no network, no key)."""
import json
import time
from types import SimpleNamespace as NS

# USD per million tokens: (input, output, cache read). Snapshot from the module; check the pricing page.
PRICES = {"claude-opus-5-5": (4.00, 20.00, 0.20), "claude-sonnet-5-5": (2.00, 10.00, 0.10)}

def cost_usd(model, input_tokens, output_tokens, cache_read=0, cache_write_5m=0):
    price_in, price_out, price_read = PRICES[model]
    return (input_tokens * price_in + output_tokens * price_out
            + cache_read * price_read + cache_write_5m * price_in * 1.25) / 1_000_000

def logged_create(client, log=print, **params):
    started = time.perf_counter()
    response = client.messages.create(**params)
    u = response.usage
    log(json.dumps({
        "model": response.model, "request_id": response._request_id, "stop_reason": response.stop_reason,
        "latency_ms": round((time.perf_counter() - started) * 1000),
        "input_tokens": u.input_tokens, "output_tokens": u.output_tokens,
        "cache_read": u.cache_read_input_tokens or 0, "cache_write": u.cache_creation_input_tokens or 0,
        "cost_usd": round(cost_usd(response.model, u.input_tokens, u.output_tokens,
                                   u.cache_read_input_tokens or 0, u.cache_creation_input_tokens or 0), 6),
    }))
    return response

class FakeMessages:
    def __init__(self, usages):
        self.usages = list(usages)
        self.n = 0
    def create(self, **params):
        u = self.usages.pop(0)
        self.n += 1
        return NS(model=params["model"], _request_id=f"req_demo_{self.n}",
                  stop_reason="end_turn", usage=NS(**u))

usages = [
    dict(input_tokens=200, output_tokens=300, cache_read_input_tokens=None, cache_creation_input_tokens=5000),
    dict(input_tokens=200, output_tokens=300, cache_read_input_tokens=5000, cache_creation_input_tokens=None),
]
client = NS(messages=FakeMessages(usages))
lines = []
for _ in usages:
    logged_create(client, log=lines.append, model="claude-sonnet-5-5", max_tokens=1024, messages=[])
for line in lines:
    print(line)
total = sum(json.loads(l)["cost_usd"] for l in lines)
print("total:", round(total, 6))
print("naive, input_tokens only:", cost_usd("claude-sonnet-5-5", 200, 300) * 2)
print("prompt and key in log:", any("messages" in l or "sk-" in l for l in lines))
```

```text
{"model": "claude-sonnet-5-5", "request_id": "req_demo_1", "stop_reason": "end_turn", "latency_ms": 0, "input_tokens": 200, "output_tokens": 300, "cache_read": 0, "cache_write": 5000, "cost_usd": 0.0159}
{"model": "claude-sonnet-5-5", "request_id": "req_demo_2", "stop_reason": "end_turn", "latency_ms": 0, "input_tokens": 200, "output_tokens": 300, "cache_read": 5000, "cache_write": 0, "cost_usd": 0.0039}
total: 0.0198
naive, input_tokens only: 0.0068
prompt and key in log: False
```

### Walkthrough

- In the first line `cache_write: 5000` and the cost is 0.0159 dollars; in the second `cache_read: 5000` and the cost is 0.0039. Reading the cache costs ten times less than input so the second request is noticeably cheaper.
- The naive calculation by `input_tokens` only gives 0.0068 instead of 0.0198: the cached part is lost. `latency_ms` is 0 because the fake client answers instantly. The last line confirms that there are no message texts and keys in the log.

## When to use what

| Method | Suits | Does not suit, better |
|---|---|---|
| your own log line per request | detail by requests, own metrics | a quick overview of spending: Console |
| Claude Console | spending and usage of the organization without code | analysing a single request: `request-id` in the log |
| logging request texts | debugging in an isolated environment | production with personal data |

Comparison: an ordinary web server log records the path and time while here tokens and cost are added because the price of a request depends on its content. In big systems such lines are collected by a common stack ([observability](../../../observability/overview.en.md)).

## Try it yourself

1. Make the second request without the cache: `cache_read_input_tokens=None`, `input_tokens=5200`. What is the cost?
2. Pass a model absent from `PRICES`. What happens?
3. Why is `request_id` in the log if there are time and model?

<details>
<summary>Answers</summary>

1. 5200·2 + 300·10 = 13400 microdollars: 0.0134. More than the line with a cache read (0.0039): that is the saving.
2. `KeyError`: the scenario does not know the price. In real code an unknown model is better logged with an empty cost than failing the request.
3. By the request number support finds exactly that request; time and model coincide for many requests.

</details>

## Summary

- One watches cost (`usage`), speed, outcome (`stop_reason`, status) and `request-id`.
- One request is one JSON line: convenient to search and aggregate.
- Input consists of three fields priced differently; counting only `input_tokens` is wrong.
- Request texts, replies and keys are not written into the log.

**Next:** how to protect the application itself and the keys when foreign text gets into a request — in the module [Security](../16-security/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [05 · Prompt caching](../05-prompt-caching/overview.en.md)

## Sources

- [Prompt caching](https://platform.claude.com/docs/en/build-with-claude/prompt-caching)
- [Errors: request id](https://platform.claude.com/docs/en/api/errors)
