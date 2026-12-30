---
title: "Tenacity"
lang: en
track: python
kind: library
doc: overview
slug: tenacity
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [tenacity,retry,backoff,resilience]
versions: "tenacity 9.2.1, Python 3.15"
status: draft
updated: 2026-12-11
---

# Tenacity

🌐 [Русский](overview.ru.md) · **English**

> Tenacity is a retry library: the `@retry` decorator and a set of stop, wait and retry-condition strategies.

## In short

Networks, databases and external APIs now and then answer with an error that goes away a second later. Tenacity wraps the call: it retries on chosen errors or results, pauses between attempts and gives up by the rules. It works with ordinary and `async` functions.

## Key ideas

- `@retry(stop=..., wait=..., retry=...)`: **when to give up**, **how long to wait**, **what to retry**.
- Without `stop` retries are endless, and without `retry=` any error is retried.
- The final error is `RetryError`; `reraise=True` gives back the original exception.
- Exponential backoff with jitter protects the server from a storm of retries.
- `Retrying`/`AsyncRetrying` — the same rules for a block of code.
- Only idempotent operations can be retried.

## Minimal example

```python
from tenacity import retry, stop_after_attempt, wait_fixed

calls = {"n": 0}


@retry(stop=stop_after_attempt(3), wait=wait_fixed(0))
def flaky() -> str:
    calls["n"] += 1
    if calls["n"] < 3:
        raise ConnectionError("down")
    return "ok"


print(flaky(), calls)
```

```text
ok {'n': 3}
```

## When to use and when not

| Task | Choice |
|---|---|
| Temporary failures of the network and external APIs | tenacity |
| One retry in a simple script | a `for`/`while` loop |
| Protection from long and cascading failures | tenacity + a circuit breaker |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | `@retry`, stop and wait conditions, which errors to retry, `reraise`, retrying on a result |
| [2. Advanced theory](advanced.en.md) | exponential backoff with jitter, `Retrying` as a block, async, logging, statistics, tests without real sleeps |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | runnable examples; exercise solutions are in the [exercises](exercises.en.md) |
| [6. Tests](code/tests/) | `uv run pytest` checks |

## Related materials

- [httpx](../httpx/overview.en.md) — requests worth retrying
- [14 · Asyncio](../../modules/14-asyncio/overview.en.md)
- Recipe: an async scraper
- Analogues: [C#: Polly](../../../csharp/libraries/polly/overview.en.md)
- [Recipe: an async scraper](../../recipes/async-scraper/overview.en.md)
- [JavaScript: fetch with retries](../../../javascript/recipes/fetch-with-retry/overview.en.md)
