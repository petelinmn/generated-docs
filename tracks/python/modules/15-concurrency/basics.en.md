---
title: "Threads and processes: basics"
lang: en
track: python
kind: module
doc: basics
slug: 15-concurrency
part: 2
tags: [threads,multiprocessing,gil,concurrency,parallelism,thread-safety]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Threads and processes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [14 · Asyncio](../14-asyncio/basics.en.md#concurrency-without-threads). The examples were run on Python 3.15.2 (the regular build with the GIL, Windows, 12 logical cores); times are rounded.

## The GIL

CPython executes bytecode under the **global interpreter lock** (GIL): in the regular build only one thread runs Python code at any moment. A thread releases the GIL while it waits for I/O (`sleep`, sockets, files) or runs C code that releases it (NumPy, `hashlib` on large data, compression).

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

Five "downloads" of 0.3 s each took about 0.3 s: while the threads wait, the GIL is free. Computation is different:

```python
import time
from concurrent.futures import ProcessPoolExecutor, ThreadPoolExecutor


def count_primes(limit: int) -> int:
    return sum(all(n % d for d in range(2, int(n ** 0.5) + 1)) for n in range(2, limit))


def timed(executor_cls) -> float:
    start = time.perf_counter()
    with executor_cls(max_workers=4) as pool:
        results = list(pool.map(count_primes, [300_000] * 4))
    assert len(set(results)) == 1
    return time.perf_counter() - start


if __name__ == "__main__":                       # required for processes on Windows/macOS
    start = time.perf_counter()
    for _ in range(4):
        count_primes(300_000)
    sequential = time.perf_counter() - start
    threads, processes = timed(ThreadPoolExecutor), timed(ProcessPoolExecutor)
    print("threads faster than sequential:", threads < sequential * 0.7)
    print("processes faster than sequential:", processes < sequential * 0.7)
```

```text
threads faster than sequential: False
processes faster than sequential: True
```

Threads did not speed up counting primes, processes did: each process has its own interpreter and its own GIL.

## Threads

```python
import threading
import time


def worker(name: str, delay: float) -> None:
    time.sleep(delay)
    print(f"{name} finished in thread {threading.current_thread().name}")


threads = [threading.Thread(target=worker, args=(f"job{i}", 0.1 * (3 - i)), name=f"T{i}") for i in range(3)]
for t in threads:
    t.start()
for t in threads:
    t.join()                        # wait for all
print("all done, active threads:", threading.active_count())
```

```text
job2 finished in thread T2
job1 finished in thread T1
job0 finished in thread T0
all done, active threads: 1
```

`Thread(target=f, args=...)`, `start()` — start it, `join()` — wait for it. Usually a pool is used instead of manual management.

## concurrent.futures

```python
import time
from concurrent.futures import ThreadPoolExecutor, as_completed


DELAYS = {"a.com": 0.2, "bad.org": 0.1, "xyz.io": 0.0}


def fetch(url: str) -> str:
    time.sleep(DELAYS[url])
    if "bad" in url:
        raise ConnectionError(url)
    return url.upper()


urls = ["a.com", "bad.org", "xyz.io"]
with ThreadPoolExecutor() as pool:
    futures = {pool.submit(fetch, u): u for u in urls}     # submit returns a Future
    for fut in as_completed(futures):                        # in completion order
        url = futures[fut]
        try:
            print(url, "->", fut.result())
        except ConnectionError as e:
            print(url, "-> failed:", e)
```

```text
xyz.io -> XYZ.IO
bad.org -> failed: bad.org
a.com -> A.COM
```

| Method | What it does |
|---|---|
| `pool.submit(f, *args)` | schedule a call, return a `Future` |
| `pool.map(f, iterable)` | results in input order |
| `future.result(timeout=)` | wait for the result or the exception |
| `as_completed(futures)` | `Future`s in completion order |
| `with Executor() as pool` | wait for all tasks on exit |

An exception from a task is raised when `result()` is called.

## Processes

```python
from concurrent.futures import ProcessPoolExecutor


def square(x: int) -> int:
    return x * x


if __name__ == "__main__":
    with ProcessPoolExecutor() as pool:
        print(list(pool.map(square, range(6))))
```

```text
[0, 1, 4, 9, 16, 25]
```

`ProcessPoolExecutor` starts separate processes. On Windows and macOS they start with the `spawn` method: a new interpreter imports your module again. That is why the code that starts the pool must be under `if __name__ == "__main__":`, and the functions must be at module level.

## What to choose

| | Threads | Processes | asyncio |
|---|---|---|---|
| Speed up | I/O | computation | I/O |
| Memory | shared | separate | shared (one thread) |
| Cost | medium | high (startup, serialization) | low |
| Synchronization | `Lock`, `Queue` | `Queue`, `Manager`, shared memory | `asyncio.Lock` |
| Suited for | blocking libraries | CPU tasks in pure Python | thousands of connections |

## Common mistakes

- Threads for computation in pure Python — no speedup.
- `ProcessPoolExecutor` without `if __name__ == "__main__":`.
- A `lambda` or a local function in a process pool — it is not serializable.
- Shared mutable data between threads without a lock.
- Processes for tiny tasks — the overhead exceeds the gain.

## Related materials

- [Advanced theory](advanced.en.md): locks, queues, sharing data
- [C#: concurrency](../../../csharp/modules/18-concurrency/basics.en.md)

## Sources

- [threading](https://docs.python.org/3/library/threading.html)
- [concurrent.futures](https://docs.python.org/3/library/concurrent.futures.html)
- [multiprocessing](https://docs.python.org/3/library/multiprocessing.html)
- [Glossary: global interpreter lock](https://docs.python.org/3/glossary.html#term-global-interpreter-lock)
- [multiprocessing: The spawn and forkserver start methods](https://docs.python.org/3/library/multiprocessing.html#the-spawn-and-forkserver-start-methods)
