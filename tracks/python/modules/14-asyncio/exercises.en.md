---
title: "Exercises: Asyncio"
lang: en
track: python
kind: module
doc: exercises
slug: 14-asyncio
part: 2
tags: [asyncio,async-await,event-loop,coroutine,concurrency,structured-concurrency]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Exercises: Asyncio

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Python 3.15.

## 1. 🟢 A concurrent download

**Task:** a function `download_all(names)` "downloads" files (`asyncio.sleep(0.1)`) concurrently with `gather` and returns a dict name → size (the name's length); measure the time.

**Expected result:** `{'a.txt': 5, 'bb.txt': 6, 'ccc.txt': 7}` and `≈ 0.1s`.

<details><summary>Hint</summary>

`dict(zip(names, await asyncio.gather(...)))`.

</details>

<details><summary>Solution</summary>

```python
import asyncio
import time


async def download(name: str) -> int:
    await asyncio.sleep(0.1)
    return len(name)


async def download_all(names: list[str]) -> dict[str, int]:
    sizes = await asyncio.gather(*(download(n) for n in names))
    return dict(zip(names, sizes))


start = time.perf_counter()
print(asyncio.run(download_all(["a.txt", "bb.txt", "ccc.txt"])))
print(f"≈ {time.perf_counter() - start:.1f}s")
```

```text
{'a.txt': 5, 'bb.txt': 6, 'ccc.txt': 7}
≈ 0.1s
```

</details>

## 2. 🟡 Timeouts and errors

**Task:** check a list of "services" with different delays: each call with a 0.2 s timeout; the result is a dict service → `ok`/`timeout`/`error: ...`. Use a `TaskGroup`, but so that one error does not cancel the others.

**Expected result:** `{'api': 'ok', 'db': 'timeout', 'cache': 'error: refused'}`.

<details><summary>Hint</summary>

Handle exceptions inside a wrapper coroutine, not outside the group.

</details>

<details><summary>Solution</summary>

```python
import asyncio

SERVICES = {"api": 0.05, "db": 1.0, "cache": -1}


async def ping(name: str, delay: float) -> None:
    if delay < 0:
        raise ConnectionError("refused")
    await asyncio.sleep(delay)


async def check(name: str, delay: float) -> str:
    try:
        async with asyncio.timeout(0.2):
            await ping(name, delay)
        return "ok"
    except TimeoutError:
        return "timeout"
    except ConnectionError as e:
        return f"error: {e}"


async def main() -> dict[str, str]:
    async with asyncio.TaskGroup() as tg:
        tasks = {name: tg.create_task(check(name, d)) for name, d in SERVICES.items()}
    return {name: t.result() for name, t in tasks.items()}


print(asyncio.run(main()))
```

```text
{'api': 'ok', 'db': 'timeout', 'cache': 'error: refused'}
```

</details>

## 3. 🟡 A bounded crawl

**Task:** process 20 "pages" with a limit of 4 at a time using a `Semaphore`; check the peak concurrency and that all pages are processed.

**Expected result:** `20 pages, peak 4`.

<details><summary>Hint</summary>

A counter of active tasks inside `async with sem`.

</details>

<details><summary>Solution</summary>

```python
import asyncio


class Crawler:
    def __init__(self, limit: int) -> None:
        self.sem = asyncio.Semaphore(limit)
        self.active = self.peak = 0

    async def fetch(self, page: int) -> int:
        async with self.sem:
            self.active += 1
            self.peak = max(self.peak, self.active)
            await asyncio.sleep(0.02)
            self.active -= 1
            return page


async def main() -> None:
    crawler = Crawler(limit=4)
    async with asyncio.TaskGroup() as tg:
        tasks = [tg.create_task(crawler.fetch(p)) for p in range(20)]
    print(f"{len({t.result() for t in tasks})} pages, peak {crawler.peak}")


asyncio.run(main())
```

```text
20 pages, peak 4
```

</details>

## 4. 🔴 A queue pipeline

**Task:** a pipeline: a producer puts the numbers 1..10 into a queue of size 3, three workers square them and put them into a second queue, an aggregator sums them. Shut the workers down correctly after all items are processed.

**Expected result:** `385`.

<details><summary>Hint</summary>

`await q.join()`, then `cancel()` the workers; or `Queue.shutdown()` (3.13+).

</details>

<details><summary>Solution</summary>

```python
import asyncio


async def producer(q: asyncio.Queue) -> None:
    for n in range(1, 11):
        await q.put(n)


async def worker(src: asyncio.Queue, dst: asyncio.Queue) -> None:
    while True:
        n = await src.get()
        await asyncio.sleep(0.005)
        await dst.put(n * n)
        src.task_done()


async def main() -> int:
    src: asyncio.Queue[int] = asyncio.Queue(maxsize=3)
    dst: asyncio.Queue[int] = asyncio.Queue()
    workers = [asyncio.create_task(worker(src, dst)) for _ in range(3)]
    await producer(src)
    await src.join()
    for w in workers:
        w.cancel()
    await asyncio.gather(*workers, return_exceptions=True)
    total = 0
    while not dst.empty():
        total += dst.get_nowait()
    return total


print(asyncio.run(main()))
```

```text
385
```

</details>
