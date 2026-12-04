---
title: "Exercises: Background tasks"
lang: en
track: python
kind: recipe
doc: exercises
slug: background-tasks
part: 2
tags: [background-tasks,task-queue,fastapi,asyncio,idempotency,outbox]
versions: "Python 3.15, FastAPI 0.165"
status: draft
updated: 2026-12-04
---

# Exercises: Background tasks

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Python 3.15.

## 1. 🟢 A log after the response

**Task:** the endpoint `POST /ping` answers `{"pong": true}` and adds `after response` to a log; make sure the entry is made after the handler.

**Expected result:** `{'pong': True}` and `['handler', 'after response']`.

<details><summary>Hint</summary>

`BackgroundTasks.add_task`.

</details>

<details><summary>Solution</summary>

```python
from fastapi import BackgroundTasks, FastAPI
from fastapi.testclient import TestClient

log: list[str] = []
app = FastAPI()


@app.post("/ping")
def ping(background: BackgroundTasks) -> dict:
    log.append("handler")
    background.add_task(log.append, "after response")
    return {"pong": True}


with TestClient(app) as client:
    print(client.post("/ping").json())
print(log)
```

```text
{'pong': True}
['handler', 'after response']
```

</details>

## 2. 🟡 Workers count

**Task:** an `asyncio.Queue` and 3 workers process the numbers 1..9 (doubling); after `join()` print the sorted results and the total processed by the workers.

**Expected result:** `[2, 4, 6, 8, 10, 12, 14, 16, 18]` and `9`.

<details><summary>Hint</summary>

`queue.task_done()` in `finally`; cancel the workers after `join()`.

</details>

<details><summary>Solution</summary>

```python
import asyncio


async def worker(queue: asyncio.Queue, results: list[int], counts: dict[str, int], name: str) -> None:
    while True:
        n = await queue.get()
        try:
            await asyncio.sleep(0)
            results.append(n * 2)
            counts[name] = counts.get(name, 0) + 1
        finally:
            queue.task_done()


async def main() -> None:
    queue: asyncio.Queue[int] = asyncio.Queue()
    results: list[int] = []
    counts: dict[str, int] = {}
    workers = [asyncio.create_task(worker(queue, results, counts, f"w{i}")) for i in range(3)]
    for n in range(1, 10):
        queue.put_nowait(n)
    await queue.join()
    for w in workers:
        w.cancel()
    print(sorted(results), sum(counts.values()))


asyncio.run(main())
```

```text
[2, 4, 6, 8, 10, 12, 14, 16, 18] 9
```

</details>

## 3. 🔴 An idempotent payment

**Task:** a function `pay(key, amount)` charges money once for one `key` and returns the earlier result on a repeat. Call it 5 times concurrently with the same key and verify the balance was charged once.

**Expected result:** `balance 90`, `charges 1`.

<details><summary>Hint</summary>

An `asyncio.Lock` or a dict of tasks by key is needed: the check and the write must be atomic.

</details>

<details><summary>Solution</summary>

```python
import asyncio

balance = 100
charges = 0
results: dict[str, str] = {}
lock = asyncio.Lock()


async def pay(key: str, amount: int) -> str:
    global balance, charges
    async with lock:                       # check-and-record must not interleave
        if key in results:
            return results[key]
        await asyncio.sleep(0.01)          # a call to the payment provider
        balance -= amount
        charges += 1
        results[key] = "paid"
        return results[key]


async def main() -> None:
    print(await asyncio.gather(*(pay("order-7", 10) for _ in range(5))))
    print("balance", balance)
    print("charges", charges)


asyncio.run(main())
```

```text
['paid', 'paid', 'paid', 'paid', 'paid']
balance 90
charges 1
```

</details>
