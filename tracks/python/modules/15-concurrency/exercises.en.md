---
title: "Exercises: Threads and processes"
lang: en
track: python
kind: module
doc: exercises
slug: 15-concurrency
part: 2
tags: [threads,multiprocessing,gil,concurrency,parallelism,thread-safety]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Exercises: Threads and processes

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Python 3.15.

## 1. 🟢 Checking links in parallel

**Task:** a function `check_all(urls, check)` checks "links" in a pool of 8 threads and returns a dict url → status in the original order; the check is simulated with `time.sleep(0.1)`.

**Expected result:** a dict of 8 links and `≈ 0.1s`.

<details><summary>Hint</summary>

`dict(zip(urls, pool.map(check, urls)))`.

</details>

<details><summary>Solution</summary>

```python
import time
from concurrent.futures import ThreadPoolExecutor


def check(url: str) -> int:
    time.sleep(0.1)
    return 404 if "old" in url else 200


def check_all(urls: list[str], check) -> dict[str, int]:
    with ThreadPoolExecutor(max_workers=8) as pool:
        return dict(zip(urls, pool.map(check, urls)))


urls = [f"https://site/{p}" for p in ["a", "b", "old-c", "d", "e", "old-f", "g", "h"]]
start = time.perf_counter()
result = check_all(urls, check)
print(sum(s == 200 for s in result.values()), "ok,", sum(s == 404 for s in result.values()), "missing")
print(f"≈ {time.perf_counter() - start:.1f}s")
```

```text
6 ok, 2 missing
≈ 0.1s
```

</details>

## 2. 🟡 A thread-safe counter

**Task:** a class `Stats` counts events by type from several threads: a method `record(kind)` and `snapshot()` (a copy of the dict); 8 threads with 1000 events each.

**Expected result:** `{'click': 4000, 'view': 4000}`.

<details><summary>Hint</summary>

`threading.Lock` in `record` and in `snapshot`.

</details>

<details><summary>Solution</summary>

```python
import threading
from collections import Counter


class Stats:
    def __init__(self) -> None:
        self._lock = threading.Lock()
        self._counts: Counter[str] = Counter()

    def record(self, kind: str) -> None:
        with self._lock:
            self._counts[kind] += 1

    def snapshot(self) -> dict[str, int]:
        with self._lock:
            return dict(self._counts)


stats = Stats()


def emit(kind: str) -> None:
    for _ in range(1000):
        stats.record(kind)


threads = [threading.Thread(target=emit, args=("click" if i % 2 else "view",)) for i in range(8)]
for t in threads:
    t.start()
for t in threads:
    t.join()
print(dict(sorted(stats.snapshot().items())))
```

```text
{'click': 4000, 'view': 4000}
```

</details>

## 3. 🟡 Computation in processes

**Task:** compute SHA-256 the "heavy" way (10,000 hashing iterations) for 8 inputs in a `ProcessPoolExecutor` with `chunksize=2`; the result matches the sequential one.

**Expected result:** `True 8`.

<details><summary>Hint</summary>

A module-level function and `if __name__ == "__main__":`.

</details>

<details><summary>Solution</summary>

```python
import hashlib
from concurrent.futures import ProcessPoolExecutor


def stretch(seed: str) -> str:
    h = seed.encode()
    for _ in range(10_000):
        h = hashlib.sha256(h).digest()
    return h.hex()[:12]


if __name__ == "__main__":
    seeds = [f"user{i}" for i in range(8)]
    with ProcessPoolExecutor(max_workers=4) as pool:
        parallel = list(pool.map(stretch, seeds, chunksize=2))
    print(parallel == [stretch(s) for s in seeds], len(parallel))
```

```text
True 8
```

</details>

## 4. 🔴 A worker pool with shutdown

**Task:** a class `WorkerPool(n, handler)`: `submit(item)` puts into a queue, workers process, `close()` stops everyone correctly (stop signals) and returns the results; handler errors are collected separately and do not kill the workers.

**Expected result:** `results: [1, 4, 16, 25]`, `errors: ['bad input: 3']`.

<details><summary>Hint</summary>

A sentinel `_STOP = object()`, `queue.Queue`, `try/except` inside the worker loop.

</details>

<details><summary>Solution</summary>

```python
import queue
import threading

_STOP = object()


class WorkerPool:
    def __init__(self, n: int, handler) -> None:
        self.handler = handler
        self.tasks: queue.Queue = queue.Queue()
        self.results: list = []
        self.errors: list[str] = []
        self._lock = threading.Lock()
        self.workers = [threading.Thread(target=self._run) for _ in range(n)]
        for w in self.workers:
            w.start()

    def _run(self) -> None:
        while (item := self.tasks.get()) is not _STOP:
            try:
                value = self.handler(item)
            except Exception as e:
                with self._lock:
                    self.errors.append(str(e))
            else:
                with self._lock:
                    self.results.append(value)

    def submit(self, item) -> None:
        self.tasks.put(item)

    def close(self) -> tuple[list, list[str]]:
        for _ in self.workers:
            self.tasks.put(_STOP)
        for w in self.workers:
            w.join()
        return sorted(self.results), self.errors


def square(x: int) -> int:
    if x == 3:
        raise ValueError(f"bad input: {x}")
    return x * x


pool = WorkerPool(3, square)
for i in range(1, 6):
    pool.submit(i)
results, errors = pool.close()
print("results:", results)
print("errors:", errors)
```

```text
results: [1, 4, 16, 25]
errors: ['bad input: 3']
```

</details>
