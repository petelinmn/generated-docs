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
updated: 2026-12-04
---

# Asyncio: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [07 · Iterators and generators](../07-iterators-and-generators/basics.en.md) and [06 · Exceptions](../06-exceptions-and-context-managers/basics.en.md). The examples were run on Python 3.15.2; times are rounded to tenths.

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

## Common mistakes

- A forgotten `await`: the coroutine does not run (Python warns `RuntimeWarning: coroutine ... was never awaited`).
- Blocking calls inside `async def`.
- `asyncio.run` inside an already running loop (for example, in Jupyter) — `RuntimeError`.
- Expecting asyncio to speed up computation.
- `await` in a loop where `gather` is needed.

## Related materials

- [Advanced theory](advanced.en.md): TaskGroup, timeouts, cancellation, queues
- [C#: async/await](../../../csharp/modules/10-async-await/basics.en.md) — similar syntax, but `Task`s start immediately and there is a thread pool

## Sources

- [asyncio — Asynchronous I/O](https://docs.python.org/3/library/asyncio.html)
- [Coroutines and Tasks](https://docs.python.org/3/library/asyncio-task.html)
- [asyncio.run](https://docs.python.org/3/library/asyncio-runner.html#asyncio.run)
- [asyncio.gather](https://docs.python.org/3/library/asyncio-task.html#asyncio.gather)
- [Developing with asyncio](https://docs.python.org/3/library/asyncio-dev.html)
