---
title: "Asyncio"
lang: en
track: python
kind: module
doc: overview
slug: 14-asyncio
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [asyncio,async-await,event-loop,coroutine,concurrency,structured-concurrency]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-09
---

# Asyncio

🌐 [Русский](overview.ru.md) · **English**

> asyncio is the built-in asynchronous programming library: `async def` coroutines, `await`, the event loop and tasks for concurrent I/O in a single thread.

## In short

When a program waits for the network or disk, the CPU sits idle. asyncio lets other tasks run meanwhile: a coroutine reaches the `await` of a slow operation, hands control to the **event loop**, and the loop switches to a ready task. Hundreds of network requests run concurrently in one thread. asyncio does not speed up computation — that needs processes ([15 · Threads and processes](../15-concurrency/overview.en.md)).

## Key ideas

- `async def` creates a coroutine, `await` waits for it, `asyncio.run` starts the event loop.
- `gather` and `TaskGroup` run coroutines concurrently.
- Blocking calls (`time.sleep`, `requests`) stop everything — use async libraries or `to_thread`.
- Timeouts — `asyncio.timeout`, limiting concurrency — `Semaphore`, pipelines — `Queue`.
- Cancellation arrives as `CancelledError` at an `await`; it must be re-raised.
- Switches happen only at `await` — but races between `await`s are still possible.

## Minimal example

```python
import asyncio
import time


async def fetch(name: str, delay: float) -> str:
    await asyncio.sleep(delay)          # a non-blocking wait: the loop runs others
    return f"{name} done"


async def main() -> None:
    start = time.perf_counter()
    results = await asyncio.gather(fetch("a", 0.3), fetch("b", 0.3), fetch("c", 0.3))
    print(results)
    print(f"elapsed ≈ {time.perf_counter() - start:.1f}s")   # ~0.3, not 0.9


asyncio.run(main())
```

```text
['a done', 'b done', 'c done']
elapsed ≈ 0.3s
```

## When to use and when not

| Task | Approach |
|---|---|
| Many network requests, a web server, bots, WebSocket | asyncio |
| CPU computations | `ProcessPoolExecutor`, NumPy |
| A couple of blocking calls in async code | `asyncio.to_thread` |
| A simple script with one request | synchronous code |
| Only a synchronous library exists | threads or `to_thread` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | coroutines, async/await, asyncio.run, concurrency vs parallelism, gather, create_task, blocking calls |
| [2. Advanced theory](advanced.en.md) | TaskGroup, timeouts, cancellation, Semaphore, Queue, to_thread, async iterators and context managers, as_completed |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | examples and [exercise solutions](code/solutions/) |
| [6. Tests](code/tests/) | `uv run pytest` checks |

## Related materials

- Before: [13 · Advanced testing](../13-testing-advanced/overview.en.md), [07 · Iterators and generators](../07-iterators-and-generators/overview.en.md)
- Next: [15 · Threads and processes](../15-concurrency/overview.en.md), [19 · Web with FastAPI](../19-web-fastapi/overview.en.md)
- Recipe: an async scraper
- Analogues: [C#: async/await](../../../csharp/modules/10-async-await/overview.en.md), [JavaScript: promises and async/await](../../../javascript/modules/12-promises-and-async-await/overview.en.md), [JavaScript: the event loop](../../../javascript/modules/13-event-loop-and-concurrency/overview.en.md)
- [Recipe: an async scraper](../../recipes/async-scraper/overview.en.md)
- [Go goroutines and channels](../../../golang/modules/09-goroutines-and-channels/overview.en.md)
- [Rust async and Tokio](../../../rust/modules/13-async-and-tokio/overview.en.md)
- what the event loop does at OS level: [I/O and asynchrony](../../../operating-systems/modules/09-io-and-async/overview.en.md)
The asynchronous Redis client: [redis-py](../../../redis/libraries/redis-py/overview.en.md) (`redis.asyncio`).
- C# counterpart: [.NET async catalog](../../../csharp/modules/10a-async-catalog/overview.en.md)
- [06 · Asynchrony (FastAPI)](../../../fastapi/modules/06-async-and-concurrency/overview.en.md)
- [01 · Futures and the executor (Rust async)](../../../rust-async/modules/01-futures-and-executor/overview.en.md)
- [06 · Streams (Rust async)](../../../rust-async/modules/06-streams/overview.en.md)
- [12 · Asynchrony and background tasks (Django)](../../../django/modules/12-async-and-tasks/overview.en.md)
- [09 · Asynchronous access (SQLAlchemy)](../../../sqlalchemy/modules/09-asyncio/overview.en.md)
