---
title: "06 · Asynchrony: expert"
lang: en
track: fastapi
kind: module
doc: expert
slug: 06-async-and-concurrency
part: 2
tags: [fastapi, asyncio, event-loop, thread-pool, concurrency]
versions: "FastAPI 0.170; Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 06 · Asynchrony: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## Processes, loop, threads

```mermaid
flowchart TD
  S[server] --> W1[worker process 1]
  S --> W2[worker process 2]
  W1 --> L1[event loop] --> T1["thread pool (40)"]
  W2 --> L2[event loop] --> T2["thread pool (40)"]
```

`fastapi run --workers 4` or `uvicorn --workers 4` starts several processes: their memory is separate, so counters and caches in variables are not shared. A connection pool is created in each, and its size is multiplied by the number of processes.

## What runs where

| Declaration | Where |
|---|---|
| `async def` handler and dependency | event loop |
| `def` handler and dependency | thread pool |
| `async def` background task | event loop |
| `def` background task | thread pool |

## Gotchas

- One `async def` with a blocking call is noticeable only under load. The asyncio debug mode (`PYTHONASYNCIODEBUG=1`) reports slow loop steps.
- A thread cannot be cancelled: a timeout around `run_in_threadpool` does not interrupt a blocking call already started.
- A task started with `create_task` and not referenced may be garbage collected: keep the reference.
- An `asyncio` `Lock` works only within one process and loop.
- Under the GIL threads do not speed up Python computations; free-threaded builds are a separate case.

## Interview questions

<details>
<summary>How do `def` and `async def` differ in FastAPI?</summary>


A pool thread or the event loop.


</details>

<details>
<summary>What does `time.sleep` in `async def` cause?</summary>


All requests of the process stall.


</details>

<details>
<summary>How many threads are in the pool by default?</summary>


40.


</details>

<details>
<summary>How to call a blocking function from a coroutine?</summary>


`run_in_threadpool` or `asyncio.to_thread`.


</details>

<details>
<summary>How to run two calls at once?</summary>


`TaskGroup` or `gather`.


</details>

<details>
<summary>`gather` and `TaskGroup` on an error?</summary>


`TaskGroup` cancels the other tasks; `gather` does not.


</details>

<details>
<summary>Are `BackgroundTasks` reliable?</summary>


No: they live in process memory.


</details>

<details>
<summary>What to do with a heavy computation?</summary>


A separate process or a queue.


</details>

<details>
<summary>Is a cache in a variable shared between workers?</summary>


No.


</details>

<details>
<summary>Does a timeout interrupt a blocking call in a thread?</summary>


No.


</details>

## Code review checklist

- No blocking calls in `async def`.
- External calls have timeouts.
- Long and important work is not in `BackgroundTasks`.
- The database pool size accounts for the number of processes.
- State between requests is not kept in variables.

## Related materials

- [Errors and middleware](../05-errors-and-middleware/overview.en.md)
- [asyncio in Python](../../../python/modules/14-asyncio/overview.en.md)
- [async/await in C#](../../../csharp/modules/10-async-await/overview.en.md)

## Sources

- [Server workers](https://fastapi.tiangolo.com/deployment/server-workers/)
- [Developing with asyncio](https://docs.python.org/3/library/asyncio-dev.html)
- [AnyIO: working with threads](https://anyio.readthedocs.io/en/stable/threads.html)
