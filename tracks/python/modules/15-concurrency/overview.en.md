---
title: "Threads and processes"
lang: en
track: python
kind: module
doc: overview
slug: 15-concurrency
part: 2
levels: [1, 2, 3, 4]
tags: [threads,multiprocessing,gil,concurrency,parallelism,thread-safety]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-07
---

# Threads and processes

🌐 [Русский](overview.ru.md) · **English**

> Threads and processes in Python: the GIL, `threading`, `concurrent.futures`, `multiprocessing`, synchronization and choosing between threads, processes and asyncio.

## In short

A **thread** is an independent flow of execution inside a process with shared memory. A **process** is a separate program with its own memory and its own interpreter. The regular CPython build has the **GIL**: Python code in one process is executed by only one thread at a time. That is why threads speed up waiting for I/O, while computation needs processes. A convenient interface to both is `concurrent.futures`.

## Key ideas

- I/O → threads (or asyncio), CPU → processes.
- `ThreadPoolExecutor`/`ProcessPoolExecutor`: `submit`, `map`, `Future`, `as_completed`.
- Shared data between threads is protected with a `Lock`; exchanging through `queue.Queue` is better.
- Processes do not share memory: data is serialized (`pickle`), `if __name__ == "__main__":` is required.
- The free-threaded build (3.14+) and subinterpreters are new ways to get parallelism.

## Minimal example

```python
import time
from concurrent.futures import ThreadPoolExecutor


def download(n: int) -> int:
    time.sleep(0.3)                 # I/O wait: the GIL is released
    return n * 10


start = time.perf_counter()
with ThreadPoolExecutor(max_workers=5) as pool:
    results = list(pool.map(download, range(5)))
print(results, f"{time.perf_counter() - start:.1f}s")     # ~0.3, not 1.5
```

```text
[0, 10, 20, 30, 40] 0.3s
```

## When to use and when not

| Task | Tool |
|---|---|
| Hundreds of network requests | asyncio ([14](../14-asyncio/overview.en.md)) |
| A few blocking calls, synchronous libraries | `ThreadPoolExecutor` |
| Heavy computation in pure Python | `ProcessPoolExecutor` |
| Vector computation | NumPy (releases the GIL) |
| Background jobs of a web application | a task queue (recipe) |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | the GIL, threads and processes, ThreadPoolExecutor and ProcessPoolExecutor, futures, choosing between them |
| [2. Advanced theory](advanced.en.md) | races and Lock, queues, Event, thread-local, map and chunksize, errors and timeouts in pools, sharing data between processes |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn python 15-concurrency level 5` |
| 6. Tests | not created yet — `/learn python 15-concurrency level 6` |

## Related materials

- Before: [14 · Asyncio](../14-asyncio/overview.en.md)
- Next: [16 · Packaging and publishing](../16-packaging/overview.en.md), [18 · Performance](../18-performance/overview.en.md)
- Analogues: [C#: concurrency](../../../csharp/modules/18-concurrency/overview.en.md), [C#: synchronization primitives](../../../csharp/modules/18a-synchronization-primitives/overview.en.md), [JavaScript: the event loop and concurrency](../../../javascript/modules/13-event-loop-and-concurrency/overview.en.md)
- [Go synchronization and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [Rust concurrency](../../../rust/modules/12-concurrency/overview.en.md)
- what is under threads: coherence and memory models: [Multicore and memory models](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.en.md)
- how the OS implements processes and threads: [Processes and threads](../../../operating-systems/modules/02-processes-and-threads/overview.en.md)
- mutexes, semaphores and condition variables: [Synchronization](../../../operating-systems/modules/04-synchronization/overview.en.md)
