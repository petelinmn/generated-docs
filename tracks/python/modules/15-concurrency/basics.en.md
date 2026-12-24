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
updated: 2026-12-24
---

# Threads and processes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [14 · Asyncio](../14-asyncio/basics.en.md#concurrency-without-threads), [10 · Decorators and closures](../10-decorators-and-closures/overview.en.md) · **Time:** ~3 h

## What this module is about

[Asyncio](../14-asyncio/basics.en.md) copes with waiting but does not speed up computation: while one coroutine computes, the rest stand still. When several processor cores must be used or a synchronous library must be called without blocking the program, threads and processes are applied. They have a price: shared data becomes a source of hard-to-catch errors. The module explains how threads differ from processes, what the GIL is and how to work safely with shared state.

By the end of the module the reader can:

- explain the GIL and choose between threads, processes and asyncio by the nature of the task;
- run a pool of threads and processes through `concurrent.futures`;
- reproduce and fix a data race with a lock;
- organise passing work between threads through a queue.

## How threads and processes work

An analogy: a restaurant kitchen. **Threads** are several cooks in one kitchen with a shared table: they hand products to each other quickly but may collide at one frying pan. **Processes** are separate kitchens: nobody gets in anyone's way, but products have to be carried between them. The **GIL** is the CPython rule "only one cook works at the stove at any moment": waiting (delivery of products) does not interfere, but cooking at the stove goes in turns.

```mermaid
flowchart TD
    T["task"] --> Q{"what is it busy with?"}
    Q -->|"waits for network, disk"| IO["threads or asyncio"]
    Q -->|"computes on the processor"| CPU["processes"]
    IO --> G["the GIL is released while waiting"]
    CPU --> P["each process has its own interpreter and its own GIL"]
```

Definitions:

- **Thread** — an independent chain of execution inside a process; threads share memory.
- **Process** — a separate program with its own memory; processes exchange data through serialization.
- **GIL** — CPython's global interpreter lock: Python code in one process is executed by one thread at a time.
- **Race condition** — a result depends on the order in which threads run.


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

## A scenario: two buyers at the same time

The stock of a product is a shared variable. Four threads "sell" 20 units each from 100; at the end 20 must remain. Between reading the stock and writing the new value a switch to another thread can happen.

```python
import queue
import threading
import time

stock = {"mouse": 100}


def sell_unsafe(n):
    for _ in range(n):
        current = stock["mouse"]
        time.sleep(0)            # a switch point between read and write
        stock["mouse"] = current - 1


def run(target, args_n, workers=4):
    threads = [threading.Thread(target=target, args=(args_n,)) for _ in range(workers)]
    for t in threads:
        t.start()
    for t in threads:
        t.join()


stock["mouse"] = 100
run(sell_unsafe, 20)
print("unsafe: expected 20, got", stock["mouse"])

lock = threading.Lock()


def sell_safe(n):
    for _ in range(n):
        with lock:
            current = stock["mouse"]
            time.sleep(0)
            stock["mouse"] = current - 1


stock["mouse"] = 100
run(sell_safe, 20)
print("safe: expected 20, got", stock["mouse"])
```

```text
unsafe: expected 20, got 33
safe: expected 20, got 20
```

### Walkthrough

- In the unsafe version several threads read the same stock value, each subtracted one and wrote the result: part of the sales was "lost". The number in the output (`33`) changes from run to run (another run gave `22`) — exactly this instability marks data races: the error does not show every time, and on a test stand it can be missed.
- `time.sleep(0)` only makes a switch likely; without it the race is possible too (just rarer), because the operation "read — subtract — write" is not atomic.
- `threading.Lock` in `with lock:` lets only one thread into the protected block: the rest wait. The result is stable: exactly `20`.
- The price of a lock is waiting: the wider the protected block, the less benefit from threads. The minimal stretch — "read and write" — is protected.
- If locks are needed in several places there is a risk of **deadlock**: two threads each hold one lock and wait for the other's. Protection: always take locks in the same order and hold them briefly.

## Passing work through a queue

More reliable than sharing data is passing it. One thread puts jobs into a queue, others take them; the queue itself is thread-safe.

```python
q = queue.Queue()
done = object()
processed = []


def worker():
    while True:
        item = q.get()
        if item is done:
            q.task_done()
            return
        processed.append(item * 2)
        q.task_done()


ths = [threading.Thread(target=worker) for _ in range(3)]
for t in ths:
    t.start()
for i in range(6):
    q.put(i)
for _ in ths:
    q.put(done)
q.join()
for t in ths:
    t.join()
print(sorted(processed))
```

```text
[0, 2, 4, 6, 8, 10]
```

- Each job goes to exactly one of the three threads; `Queue` watches the locks itself.
- A "stop" object (`done`), one per worker, ends the threads; without it they would wait forever.
- `q.join()` returns when `task_done` has been called for every `put`.
- The list `processed` grows from several threads: appending to a list is atomic in CPython, but the order of elements cannot be relied on — hence the result is sorted.

## How to choose a concurrency model

The choice rests on two questions: "what does the time go on?" and "must data be shared between executors?".

**Time goes on waiting** (network, disk, database). The processor is idle, so it is only necessary not to wait in turn. If there are hundreds or thousands of waiting operations, asyncio fits: a coroutine is cheaper than a thread. If operations are performed by a synchronous library that cannot be rewritten, a thread pool fits. The GIL does not interfere here: during waiting it is released.

**Time goes on computation** (image processing, parsing large files, calculations). The processor is the limit here, and threads with the GIL give no speed-up — several threads run Python code in turns. Processes are needed: each with its own interpreter and its own GIL works on its own core. The price is copying data between processes (arguments and results are serialized) and a longer start. If the task is small, the overhead may exceed the gain.

**State must be shared.** The less shared mutable data, the lower the chance of a race. Prefer passing values (queues, `Future` results) to protecting shared variables with locks. If shared state is unavoidable — one owner that changes it, or a lock around a minimal stretch.

It is worth noting separately that in Python builds without the GIL (free-threaded, experimental from 3.13 on) threads will be able to execute Python code in parallel; this is covered in more detail in the [advanced](advanced.en.md) and [expert](expert.en.md) material. In practice the basic rules stay the same: threads for waiting, processes for computation, and shared data must be protected.

## When to use what

| Task | Choice | Why |
|---|---|---|
| hundreds of network requests | asyncio | cheaper than threads |
| calling a synchronous library that waits | threads (`ThreadPoolExecutor`) | the GIL is released while waiting |
| processor computations | processes (`ProcessPoolExecutor`) | each process has its own GIL |
| several threads change shared data | `Lock` or a queue | otherwise a race |
| a producer thread and consumer threads | `queue.Queue` | thread-safe, no manual locks |
| data is hard to serialize | threads or shared memory | processes copy data |
| a simple program | one thread | parallelism adds errors |

Comparison with other languages: in C# threads really run code in parallel on several cores, and `lock` and `Task` protect data ([C#: threads and concurrency](../../../csharp/modules/18-concurrency/overview.en.md)); in Python, because of the GIL, parallel computation is achieved by processes. In Go, goroutines and channels play the same role as queues.

## Try it yourself

1. Raise `workers` to 8 in `run(sell_unsafe, 20)`. How does the loss of updates change?
2. What happens if `lock` is taken again inside `with lock:` in the same thread?
3. Why is `sorted(processed)` needed in the output?
4. Why is the launch code for `ProcessPoolExecutor` necessarily placed under `if __name__ == "__main__":` on Windows and macOS?

<details>
<summary>Answers</summary>

1. There will be more losses: with an expected stock of `100 − 8·20 < 0` the result differs even more from the correct one, and the spread between runs grows. The number changes from run to run.
2. The thread blocks itself forever: `threading.Lock` is not reentrant. For repeated acquisition by one thread `threading.RLock` is needed.
3. Threads finish jobs in arbitrary order, and the order of appending to `processed` does not match the order of `put`.
4. A child process imports the main module anew; without the guard it would start creating the pool again, which leads to recursive spawning of processes.

</details>

## Common mistakes

- Threads for computation in pure Python — no speedup.
- `ProcessPoolExecutor` without `if __name__ == "__main__":`.
- A `lambda` or a local function in a process pool — it is not serializable.
- Shared mutable data between threads without a lock.
- Processes for tiny tasks — the overhead exceeds the gain.

## Summary

- The GIL lets one thread execute Python code in a process: threads help while waiting for I/O, processes for computation.
- `concurrent.futures` provides pools of threads and processes with a common interface.
- Shared mutable data in threads leads to races; a `Lock` protects a minimal stretch but creates waiting and a risk of deadlock.
- A queue (`queue.Queue`) is safer than shared variables: data is passed, not shared.
- For network waiting asyncio is usually better; threads and processes are chosen by the nature of the task.

**Next:** all examples so far were scripts. To share code with others it must be organised as a package. The [next module](../16-packaging/basics.en.md) explains building, dependencies and publishing.

## Related materials

- [Advanced theory](advanced.en.md): locks, queues, sharing data
- [C#: concurrency](../../../csharp/modules/18-concurrency/basics.en.md)

## Sources

- [threading](https://docs.python.org/3/library/threading.html)
- [concurrent.futures](https://docs.python.org/3/library/concurrent.futures.html)
- [multiprocessing](https://docs.python.org/3/library/multiprocessing.html)
- [Glossary: global interpreter lock](https://docs.python.org/3/glossary.html#term-global-interpreter-lock)
- [multiprocessing: The spawn and forkserver start methods](https://docs.python.org/3/library/multiprocessing.html#the-spawn-and-forkserver-start-methods)
