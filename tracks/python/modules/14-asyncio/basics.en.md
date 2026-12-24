---
title: "Asyncio: basics"
lang: en
track: python
kind: module
doc: basics
slug: 14-asyncio
part: 2
tags: [asyncio,async-await,event-loop,coroutine,concurrency,structured-concurrency]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-24
---

# Asyncio: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [06 · Exceptions and context managers](../06-exceptions-and-context-managers/basics.en.md), [07 · Iterators and generators](../07-iterators-and-generators/basics.en.md) · **Time:** ~3 h

## What this module is about

A product page of the shop is assembled from several requests: price, stock, reviews. If they run one after another, the page time equals the sum of the waits; if simultaneously, the slowest answer. Almost all the time such a program does not compute but waits for a network response. The module explains how to write code that while waiting for one operation handles others, and how not to lose errors or overload an external service.

By the end of the module the reader can:

- explain what an event loop, a coroutine and `await` are;
- run operations concurrently through `asyncio.gather` and `TaskGroup`;
- limit the number of simultaneous operations (`Semaphore`) and the waiting time (`timeout`);
- handle errors in a group of tasks and not block the loop with synchronous calls.

## How asyncio works

An analogy: one waiter (a thread) serves several tables. He takes an order at the first and, while the kitchen cooks, does not stand at the kitchen but goes to the second table. When the dish is ready he returns. There is one waiter, but many tables are served: waiting pays off while others are busy.

```mermaid
sequenceDiagram
    participant L as event loop
    participant A as task A
    participant B as task B
    L->>A: run until await
    A-->>L: await sleep (waiting)
    L->>B: run until await
    B-->>L: await sleep (waiting)
    Note over L: waiting finished
    L->>A: continue
    L->>B: continue
```

Definitions:

- **Event loop** — a scheduler that runs coroutines and resumes them when the awaited event has occurred.
- **Coroutine** — an `async def` function; calling it creates an object that is not running yet.
- **`await`** — a point where a coroutine yields control to the loop and waits for a result.
- **Task** — a coroutine started in the loop and executing "in the background".


## Concurrency without threads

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

Three "requests" of 0.3 s each took about 0.3 s: while one waits, the others run. This is **concurrency** — tasks interleave in one thread. **Parallelism** — simultaneous execution on different cores — is provided by [15 · Threads and processes](../15-concurrency/overview.en.md).

| | asyncio | Threads | Processes |
|---|---|---|---|
| Speeds up | I/O | I/O | computation |
| Switching | only at `await` | at any moment | — |
| Cost of a task | very cheap (thousands) | more expensive (tens to hundreds) | expensive |

## Coroutines

```python
import asyncio


async def greet() -> str:
    return "hello"


coro = greet()                  # calling does NOT run the body
print(type(coro).__name__)
print(asyncio.run(coro))        # the event loop runs it
```

```text
coroutine
hello
```

`async def` is a coroutine function; calling it creates a **coroutine** but does not run the body. It can be run with:

- `await coro` — inside another coroutine;
- `asyncio.run(coro)` — the program's entry point: creates an event loop, runs the coroutine and closes the loop;
- `asyncio.create_task(coro)` — schedule it as a task.

`await` can only be written inside `async def`.

## Sequential and concurrent

```python
import asyncio
import time


async def step(n: int) -> int:
    await asyncio.sleep(0.2)
    return n


async def sequential() -> list[int]:
    return [await step(1), await step(2), await step(3)]     # one after another


async def concurrent() -> list[int]:
    return list(await asyncio.gather(step(1), step(2), step(3)))


for fn in (sequential, concurrent):
    start = time.perf_counter()
    print(fn.__name__, asyncio.run(fn()), f"{time.perf_counter() - start:.1f}s")
```

```text
sequential [1, 2, 3] 0.6s
concurrent [1, 2, 3] 0.2s
```

`await`s in a row are sequential: each step waits for the previous one. `gather` starts all coroutines at once and returns the results in the **order of the arguments**.

## Tasks

```python
import asyncio


async def worker(name: str) -> str:
    print(f"  {name} started")
    await asyncio.sleep(0.1)
    print(f"  {name} finished")
    return name


async def main() -> None:
    task = asyncio.create_task(worker("background"))   # scheduled right away
    print("main keeps going")
    await asyncio.sleep(0)                              # give the loop a chance
    print("main does other work")
    print("result:", await task)


asyncio.run(main())
```

```text
main keeps going
  background started
main does other work
  background finished
result: background
```

`create_task` schedules the coroutine right away, but it starts running when the current coroutine gives up control (`await`). `await task` waits for the result.

## Errors in gather

```python
import asyncio


async def ok() -> str:
    await asyncio.sleep(0.1)
    return "ok"


async def boom() -> str:
    raise ValueError("boom")


async def main() -> None:
    print(await asyncio.gather(ok(), boom(), return_exceptions=True))
    try:
        await asyncio.gather(ok(), boom())
    except ValueError as e:
        print("first error propagated:", e)


asyncio.run(main())
```

```text
['ok', ValueError('boom')]
first error propagated: boom
```

By default the first exception propagates out of `gather`, but the other coroutines keep running. `return_exceptions=True` returns exceptions in the list of results. For reliable error handling there is `TaskGroup` ([advanced theory](advanced.en.md#taskgroup)).

## Blocking calls

```python
import asyncio
import time


async def bad(n: int) -> None:
    time.sleep(0.2)             # blocks the whole event loop


async def good(n: int) -> None:
    await asyncio.sleep(0.2)


async def run_three(fn) -> None:
    await asyncio.gather(*(fn(i) for i in range(3)))


for fn in (bad, good):
    start = time.perf_counter()
    asyncio.run(run_three(fn))
    print(f"{fn.__name__}: {time.perf_counter() - start:.1f}s")
```

```text
bad: 0.6s
good: 0.2s
```

`time.sleep` blocks the thread, and the event loop stands still: the three tasks ran one after another. The same problem comes with `requests`, synchronous DB drivers, heavy computation. The fixes: async libraries (`httpx.AsyncClient`, `asyncpg`) or `asyncio.to_thread` ([advanced theory](advanced.en.md#to_thread)).

## A scenario: loading prices for a product page

The prices of four products are needed. Each request takes 0.2 s (a network simulated with `asyncio.sleep`). Let us compare sequential execution and `TaskGroup`.

```python
import asyncio
import time

PRICES = {"mouse": 12.5, "cable": 3.0, "monitor": 150.0, "lamp": 30.0}


async def fetch_price(sku: str, delay: float) -> float:
    await asyncio.sleep(delay)
    if sku not in PRICES:
        raise KeyError(sku)
    return PRICES[sku]


async def sequential() -> float:
    start = time.perf_counter()
    total = 0.0
    for sku in ("mouse", "cable", "monitor", "lamp"):
        total += await fetch_price(sku, 0.2)
    print(f"sequential: {total} in {time.perf_counter() - start:.1f}s")
    return total


async def with_taskgroup() -> float:
    start = time.perf_counter()
    async with asyncio.TaskGroup() as tg:
        tasks = [tg.create_task(fetch_price(s, 0.2)) for s in ("mouse", "cable", "monitor", "lamp")]
    total = sum(t.result() for t in tasks)
    print(f"taskgroup: {total} in {time.perf_counter() - start:.1f}s")
    return total
```

```text
sequential: 195.5 in 0.8s
taskgroup: 195.5 in 0.2s
```

### Walkthrough

- The sequential variant waits for every answer before the next: 4 × 0.2 = 0.8 s. `TaskGroup` starts all four at once, and the total time is about 0.2 s, that is the slowest request.
- `async with asyncio.TaskGroup()` does not leave the block until all tasks created in it finish. After the exit each task already has a result, so `t.result()` is safe.
- The result is the same (`195.5`): concurrency speeds up waiting and does not change the meaning of the program.

## Limits: the number of requests and the waiting time

Starting a thousand requests at once overloads a service. A semaphore lets no more than N tasks in at once, and `timeout` cuts off an overlong wait:

```python
active = 0
peak = 0


async def limited(sem: asyncio.Semaphore, sku: str) -> float:
    global active, peak
    async with sem:
        active += 1
        peak = max(peak, active)
        try:
            return await fetch_price(sku, 0.1)
        finally:
            active -= 1


async def with_limit() -> None:
    sem = asyncio.Semaphore(2)
    results = await asyncio.gather(*(limited(sem, s) for s in PRICES))
    print("limited:", results, "peak concurrency:", peak)


async def with_timeout() -> None:
    try:
        async with asyncio.timeout(0.1):
            await fetch_price("mouse", 1.0)
    except TimeoutError:
        print("timeout: price service too slow")
```

```text
limited: [12.5, 3.0, 150.0, 30.0] peak concurrency: 2
timeout: price service too slow
```

- Four tasks are started at once, but `async with sem` lets only two inside: `peak concurrency: 2`. The rest wait to be released.
- `gather(*(...))` returns results in the order passed, regardless of which finished first.
- `asyncio.timeout(0.1)` cancels the nested operation after 0.1 s and raises `TimeoutError`; a request that would take a second does not block the page.

## Errors in a group of tasks

```python
async def failing() -> None:
    try:
        async with asyncio.TaskGroup() as tg:
            tg.create_task(fetch_price("mouse", 0.3))
            tg.create_task(fetch_price("ghost", 0.1))
    except* KeyError as eg:
        print("failed:", [repr(e) for e in eg.exceptions])


async def gather_errors() -> None:
    res = await asyncio.gather(
        fetch_price("mouse", 0.05), fetch_price("ghost", 0.05), return_exceptions=True
    )
    print("gather:", res)
```

```text
failed: ["KeyError('ghost')"]
gather: [12.5, KeyError('ghost')]
```

- In a `TaskGroup` the error of one task **cancels the others** (the long `mouse` did not finish) and leaves as an exception group; it is caught through `except*`.
- `gather(..., return_exceptions=True)` does not cancel neighbours: errors are returned in the list next to results, and they must be checked by hand.
- The choice: `TaskGroup` if the failure of one part makes everything else pointless; `gather` with `return_exceptions` if results are independent and everything that worked must be collected.

## Blocking calls

A synchronous function that runs for a long time (reading a big file, `time.sleep`, a heavy calculation) stops the **whole** loop: while it works no other task advances. Such calls are moved to a thread:

```python
def blocking_report() -> str:
    time.sleep(0.2)
    return "report ready"


async def offload() -> None:
    start = time.perf_counter()
    r, _ = await asyncio.gather(asyncio.to_thread(blocking_report), asyncio.sleep(0.2))
    print(r, f"{time.perf_counter() - start:.1f}s")
```

```text
report ready 0.2s
```

The blocking report and the wait ran simultaneously (0.2 s, not 0.4): `asyncio.to_thread` ran the function in a separate thread, freeing the loop. For processor computations threads will not help because of the GIL — processes are needed ([module 15](../15-concurrency/basics.en.md)).

## How to reason about asynchronous code

For a beginner the hardest thing in `asyncio` is not the syntax but the model in which code "stops" and "continues". Three rules help.

**Switching happens only at `await`.** Between two `await`s a task runs without interruption, and another task cannot wedge in. So no locks are needed for shared variables inside such a stretch: for example, incrementing a counter without an `await` in the middle is safe. But as soon as an `await` appears between reading and writing, another task may change the value — this is the source of races in asynchronous code.

**`await` is waiting, not calling.** The line `await fetch(...)` means "wait until the operation finishes; while you wait, the loop may run others". The shorter the stretches between `await`s, the more responsive the program. Long work without `await` (a loop over a million elements) keeps the loop busy: everyone else waits.

**A started coroutine is not the same as a created one.** `coro = fetch(...)` does nothing; the result appears only after `await coro` or after `create_task`. A forgotten `await` is a frequent mistake: Python issues a warning `coroutine ... was never awaited`, and the needed work is not done.

With these rules it is easier to decide whether asynchronous code is needed at all. It is justified when a program spends most of its time waiting for I/O and serves many connections. If there is one request or all the work is computation, ordinary synchronous code is simpler and is not slower.

## When to use what

| Situation | Choice | Why |
|---|---|---|
| many network requests, databases, queues | asyncio | waiting does not occupy a thread |
| processor computations | processes | asyncio does not speed them up |
| an existing synchronous library | `asyncio.to_thread` or threads | does not block the loop |
| a group of related tasks | `TaskGroup` | an error cancels the rest |
| independent requests, all results needed | `gather(return_exceptions=True)` | collects errors too |
| do not overload a service | `Semaphore` | limits parallelism |
| do not wait forever | `asyncio.timeout` | cancellation by time |
| a simple script with one request | ordinary synchronous code | async adds complexity |

Comparison with other languages: Python's `async/await` is close in meaning to C# ([async/await](../../../csharp/modules/10-async-await/overview.en.md)) and JavaScript, but a coroutine in Python does not start until it is explicitly run (`await` or a task); in JavaScript a `Promise` starts working at creation. Besides, all calling code must be asynchronous: `await` cannot be written from an ordinary function.

## Try it yourself

1. What does `with_taskgroup()` print if `asyncio.sleep(delay)` is replaced by `time.sleep(delay)` in `fetch_price`? Why?
2. What happens if `finally` is removed from `limited` and `fetch_price` raises an error?
3. How to change `with_limit` so that only one task runs at a time?
4. What does `asyncio.gather` do without `return_exceptions` if one of the tasks failed?

<details>
<summary>Answers</summary>

1. About `0.8s`: `time.sleep` blocks the loop, so tasks run one after another although the code looks concurrent. For waiting in `async` one needs `await asyncio.sleep`.
2. The `active` counter would not decrease after the error, and `peak`/`active` would become wrong; `finally` guarantees rollback in any outcome (like `with`).
3. `asyncio.Semaphore(1)` — lets one task through at a time.
4. The first exception that occurred is raised from `await gather(...)`; the other tasks are not cancelled automatically and keep working, and their results are lost. So for groups `TaskGroup` is better.

</details>

## Common mistakes

- A forgotten `await`: the coroutine does not run (Python warns `RuntimeWarning: coroutine ... was never awaited`).
- Blocking calls inside `async def`.
- `asyncio.run` inside an already running loop (for example, in Jupyter) — `RuntimeError`.
- Expecting asyncio to speed up computation.
- `await` in a loop where `gather` is needed.

## Summary

- asyncio runs I/O operations concurrently in one thread: while one waits, the loop handles others.
- A `async def` coroutine does not run on call; it is started through `await`, `asyncio.run` or a task.
- `TaskGroup` starts a group of tasks and cancels the rest on an error; `gather(return_exceptions=True)` collects everything, errors included.
- `Semaphore` limits parallelism, `asyncio.timeout` the waiting time.
- Blocking calls stop the loop: they are moved out through `asyncio.to_thread`; computations require processes.

**Next:** `asyncio.to_thread` uses threads, and threads do not speed up processor computations. The [next module](../15-concurrency/basics.en.md) explains threads, processes and the GIL and when to apply which.

## Related materials

- [Advanced theory](advanced.en.md): TaskGroup, timeouts, cancellation, queues
- [C#: async/await](../../../csharp/modules/10-async-await/basics.en.md) — similar syntax, but `Task`s start immediately and there is a thread pool

## Sources

- [asyncio — Asynchronous I/O](https://docs.python.org/3/library/asyncio.html)
- [Coroutines and Tasks](https://docs.python.org/3/library/asyncio-task.html)
- [asyncio.run](https://docs.python.org/3/library/asyncio-runner.html#asyncio.run)
- [asyncio.gather](https://docs.python.org/3/library/asyncio-task.html#asyncio.gather)
- [Developing with asyncio](https://docs.python.org/3/library/asyncio-dev.html)
