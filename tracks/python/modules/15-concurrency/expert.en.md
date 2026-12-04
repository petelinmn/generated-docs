---
title: "Threads and processes: expert"
lang: en
track: python
kind: module
doc: expert
slug: 15-concurrency
part: 2
tags: [threads,multiprocessing,gil,concurrency,parallelism,thread-safety]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Threads and processes: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Python 3.15.2.

## Reference

| Class | Defaults |
|---|---|
| `ThreadPoolExecutor(max_workers=None)` | `min(32, os.process_cpu_count() + 4)` threads |
| `ProcessPoolExecutor(max_workers=None, mp_context=None, max_tasks_per_child=None)` | `os.process_cpu_count()` processes |
| `InterpreterPoolExecutor(max_workers=None)` (3.14+) | subinterpreters in one process |
| `Executor.map(fn, *it, timeout=None, chunksize=1, buffersize=None)` | `buffersize` (3.14+) limits the number of tasks scheduled ahead |
| `Executor.shutdown(wait=True, cancel_futures=False)` | — |

| Start method (`multiprocessing`) | Where it is the default |
|---|---|
| `spawn` — a new interpreter | Windows, macOS |
| `forkserver` — a fork from a clean server process | Linux and other POSIX since Python 3.14 |
| `fork` — a copy of the current process | was the Linux default before 3.14; dangerous with threads |

```python
import multiprocessing as mp

print(mp.get_start_method(), sorted(mp.get_all_start_methods()))
```

```text
spawn ['spawn']
```

## Internals

### The GIL and the free-threaded build

```python
import sys
import sysconfig

print("GIL enabled:", sys._is_gil_enabled())
print("free-threaded build:", bool(sysconfig.get_config_var("Py_GIL_DISABLED")))
print("switch interval:", sys.getswitchinterval())
```

```text
GIL enabled: True
free-threaded build: False
switch interval: 0.005
```

- In the regular build a thread holds the GIL and gives it up at other threads' request once per "switch interval" (5 ms) or on a blocking call.
- The **free-threaded build** (PEP 703; experimental in 3.13, officially supported since 3.14 per PEP 779) is built without the GIL (`python3.14t`): threads run Python code in parallel, and built-in types are protected by internal locks. The cost is slightly slower single-threaded code and C-extension compatibility.

### Subinterpreters

```python
import time
from concurrent.futures import InterpreterPoolExecutor


def count_primes(limit: int) -> int:
    return sum(all(n % d for d in range(2, int(n ** 0.5) + 1)) for n in range(2, limit))


if __name__ == "__main__":
    start = time.perf_counter()
    for _ in range(4):
        count_primes(300_000)
    sequential = time.perf_counter() - start
    start = time.perf_counter()
    with InterpreterPoolExecutor(max_workers=4) as pool:     # 3.14+: one GIL per interpreter
        results = list(pool.map(count_primes, [300_000] * 4))
    print(len(set(results)) == 1, "interpreters faster:", time.perf_counter() - start < sequential * 0.7)
```

```text
True interpreters faster: True
```

The `concurrent.interpreters` module (3.14+, PEP 734) and `InterpreterPoolExecutor` run several interpreters in one process, each with its own GIL. It is parallelism with isolation, like processes, but with lower startup costs. Data between interpreters is passed by copying (through `pickle` or `concurrent.interpreters` queues).

### Atomicity of operations

```python
import threading

items: list[int] = []
counts = {"n": 0}


def work() -> None:
    for i in range(10_000):
        items.append(i)             # one bytecode-level call: safe with the GIL
        counts["n"] += 1            # read-modify-write: NOT guaranteed atomic


threads = [threading.Thread(target=work) for _ in range(4)]
for t in threads:
    t.start()
for t in threads:
    t.join()
print(len(items), counts["n"] <= 40_000)
```

```text
40000 True
```

Single operations of built-in types (`list.append`, `dict[key] = v`) are atomic in CPython, but compound ones (`d[k] += 1`, check-then-act) are not. The free-threaded build keeps the same guarantees, but relying on non-obvious atomicity is bad practice: use locks or `queue`.

## Gotchas

### Lock and RLock

```python
import threading

lock = threading.Lock()
rlock = threading.RLock()


def nested(lk) -> str:
    with lk:
        if lk.acquire(timeout=0.1):        # the same thread takes it again
            lk.release()
            return "re-entered"
        return "blocked by itself"


print("Lock:", nested(lock))
print("RLock:", nested(rlock))
```

```text
Lock: blocked by itself
RLock: re-entered
```

### Deadlock

```python
import threading

a, b = threading.Lock(), threading.Lock()


ready = threading.Barrier(2)


def t1():
    with a:
        ready.wait()
        if not b.acquire(timeout=0.2):
            print("t1: deadlock detected")
        else:
            b.release()


def t2():
    with b:
        ready.wait()
        if not a.acquire(timeout=0.2):
            print("t2: deadlock detected")
        else:
            a.release()


threads = [threading.Thread(target=t1), threading.Thread(target=t2)]
for t in threads:
    t.start()
for t in threads:
    t.join()
```

```text
t1: deadlock detected
t2: deadlock detected
```

Each thread holds one lock and waits for the other. Without a timeout the program would hang forever. The rule is to acquire locks in one global order.

### Daemon threads

```python
import threading
import time


def forever() -> None:
    while True:
        time.sleep(0.05)


threading.Thread(target=forever, daemon=True).start()   # killed at interpreter exit
print("main exits; the daemon thread does not keep the process alive")
```

```text
main exits; the daemon thread does not keep the process alive
```

A daemon thread is killed at interpreter exit without `finally` and without flushing buffers — do not use them to write data.

### fork and threads

The `fork` method copies the process together with the state of the locks, but with only one thread: if another thread held a lock (for example, inside `logging`), it stays acquired forever in the child process. That is why since Python 3.14 Linux uses `forkserver` by default, and `fork` with threads present emits a `DeprecationWarning`.

## Trade-offs and alternatives

- **Threads, processes or asyncio** — see the [table](basics.en.md#what-to-choose); they are often combined: asyncio + `to_thread` for blocking calls + a process pool for computation.
- **Your own threads or ready-made infrastructure**: for background jobs of web applications — task queues (Celery, RQ, Dramatiq, arq); for distributed computation — Dask, Ray.
- **NumPy/Numba/Cython**: it is often better to speed up computation with vectorization or compilation than to parallelize slow Python ([18 · Performance](../18-performance/overview.en.md)).
- **Free threading** is promising for CPU tasks with shared data, but the C-extension ecosystem is still adapting.

## Interview questions

<details><summary>1. What is the GIL?</summary>

The CPython global interpreter lock: in the regular build only one thread executes Python bytecode at a time. It is released during I/O and in C extensions, so threads speed up waiting but not computation in pure Python.

→ [basics](basics.en.md#the-gil)

</details>

<details><summary>2. When threads and when processes?</summary>

Threads — for I/O (network, disk, blocking libraries); processes — for CPU computation. For thousands of network connections — asyncio.

→ [basics](basics.en.md#what-to-choose)

</details>

<details><summary>3. Why `if __name__ == "__main__":` with processes?</summary>

With the `spawn` start method (Windows, macOS) the child process re-imports the main module; without the check it would start the pool again — recursion and an error.

→ [basics](basics.en.md#processes)

</details>

<details><summary>4. Are there races with the GIL?</summary>

Yes. The GIL protects the interpreter's internal structures, but `x += 1` is a read, a computation and a write, and a thread can switch between them. A `Lock` is needed.

→ [advanced](advanced.en.md#races-and-lock)

</details>

<details><summary>5. How does `Lock` differ from `RLock`?</summary>

An `RLock` can be re-acquired by the same thread (an ownership counter); a plain `Lock` re-acquired by the same thread blocks it forever.

→ [expert](expert.en.md#lock-and-rlock)

</details>

<details><summary>6. How do you avoid a deadlock?</summary>

Acquire locks in the same order, hold them as briefly as possible, use timeouts and higher-level tools (queues).

→ [expert](expert.en.md#deadlock)

</details>

<details><summary>7. What must be passed to a process?</summary>

Arguments and results are serialized with `pickle`; functions must be defined at module level — `lambda` and nested functions do not work.

→ [advanced](advanced.en.md#what-can-be-passed-to-a-process)

</details>

<details><summary>8. Why `chunksize` in `ProcessPoolExecutor.map`?</summary>

Each item is a transfer between processes; batches reduce the overhead for many small tasks.

→ [advanced](advanced.en.md#map-and-chunksize)

</details>

<details><summary>9. What is free-threaded Python?</summary>

A CPython build without the GIL (PEP 703, experimental in 3.13, supported since 3.14 per PEP 779): threads run Python code in parallel. Check with `sys._is_gil_enabled()`.

→ [expert](expert.en.md#the-gil-and-the-free-threaded-build)

</details>

<details><summary>10. What is `InterpreterPoolExecutor`?</summary>

A pool of subinterpreters (Python 3.14+): each has its own GIL, so computation runs in parallel within one process; data is passed by copying.

→ [expert](expert.en.md#subinterpreters)

</details>

<details><summary>11. How many threads does `ThreadPoolExecutor` have by default?</summary>

`min(32, os.process_cpu_count() + 4)`.

→ [expert](expert.en.md#reference)

</details>

<details><summary>12. How do you stop a thread?</summary>

There is no way to force it. The thread checks a flag (`threading.Event`) and exits on its own; daemon threads are killed at interpreter exit without cleanup.

→ [advanced](advanced.en.md#event)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [C#: concurrency](../../../csharp/modules/18-concurrency/expert.en.md)
- [14 · Asyncio](../14-asyncio/expert.en.md)

## Sources

- [Python support for free threading](https://docs.python.org/3/howto/free-threading-python.html)
- [PEP 703: Making the GIL Optional](https://peps.python.org/pep-0703/)
- [PEP 779: Criteria for supported status for free-threaded Python](https://peps.python.org/pep-0779/)
- [PEP 734: Multiple Interpreters in the Stdlib](https://peps.python.org/pep-0734/)
- [concurrent.futures.InterpreterPoolExecutor](https://docs.python.org/3/library/concurrent.futures.html#interpreterpoolexecutor)
- [multiprocessing: Contexts and start methods](https://docs.python.org/3/library/multiprocessing.html#contexts-and-start-methods)
- [sys.setswitchinterval](https://docs.python.org/3/library/sys.html#sys.setswitchinterval)
