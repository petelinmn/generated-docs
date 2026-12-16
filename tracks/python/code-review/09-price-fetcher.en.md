---
title: "09 · Polling suppliers concurrently"
lang: en
track: python
kind: code-review
doc: task
slug: 09-price-fetcher
part: 3
tags: [code-review]
versions: "Python 3.12+"
status: draft
updated: 2026-12-16
---


# 09 · Polling suppliers concurrently 🔴

🌐 [Русский](09-price-fetcher.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A service polls suppliers with `asyncio`. Requirements:

- `fetch(name)` is a coroutine returning a price; it may hang or fail.
- No more than `limit` requests at a time.
- An answer slower than `timeout` seconds, or an error, simply leaves the supplier out of the result.
- Cancelling the whole operation must cancel the requests.
- The result is reported to an audit in the background (`audit(result)`); the response does not wait for it, but the record must not be lost.

## Code

`price_fetcher.py`:

```python
import asyncio
import time


async def fetch_prices(names, fetch, audit, limit=5, timeout=1.0) -> dict[str, int]:
    prices = {}
    semaphore = asyncio.Semaphore(limit)

    async def one(name):
        async with asyncio.Semaphore(limit):
            for _ in range(2):
                try:
                    prices[name] = await fetch(name)
                    return
                except:
                    time.sleep(0.05)

    await asyncio.wait_for(
        asyncio.gather(*(one(n) for n in names)),
        timeout,
    )

    asyncio.create_task(audit(prices))
    return prices
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**5 problems:** 2 blockers and 3 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 10 · blocker · the limit does not work**

Every call creates its **own** semaphore and takes it at once: nobody waits for anybody. All requests leave together and the supplier bans the client. Use the shared `semaphore` created above.

**PR comment:** "Blocker: a new semaphore per request means no limit"

</details>

<details><summary>Problem 2</summary>

**Line 15 · important · cancellation is swallowed**

A bare `except:` catches `asyncio.CancelledError` (a `BaseException`). A cancelled request is repeated, and cancellation and timeouts stop working. Catch `Exception`.

**PR comment:** "`except Exception`, or cancellation breaks"

</details>

<details><summary>Problem 3</summary>

**Line 16 · blocker · a blocking sleep in a coroutine**

`time.sleep` stops the whole event loop: every request and the whole service freeze for that time. Use `await asyncio.sleep`.

**PR comment:** "Blocker: `time.sleep` stalls the event loop"

</details>

<details><summary>Problem 4</summary>

**Line 18 · important · one timeout for all instead of one per supplier**

One hanging supplier cancels everything and fails the function with `TimeoutError` although the others have answered. Put the timeout inside `one`: `async with asyncio.timeout(timeout)`.

**PR comment:** "The timeout belongs to each request"

</details>

<details><summary>Problem 5</summary>

**Line 23 · important · an unreferenced task may vanish**

The event loop keeps only a weak reference to a task. Without your own reference it may be garbage-collected before finishing, and its exception goes unnoticed. Keep tasks in a set and remove them with `add_done_callback`.

**PR comment:** "Keep a reference to the background task"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 13.** Writing to a shared dictionary from several coroutines needs no lock: they all run in one thread, and switching happens only at `await`, not in the middle of an assignment.

</details>

<details><summary>Comments that do not count</summary>

The order of keys depends on who answered first. `audit` receives the same dictionary as the caller: if the caller mutates it, pass a copy.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/price_fetcher.py](code/fixed/price_fetcher.py), [code/tests/test_price_fetcher.py](code/tests/test_price_fetcher.py).

```bash
cd tracks/python/code-review/code
python -m pytest tests/test_price_fetcher.py
```

</details>

<details><summary>Related materials</summary>

- [Asyncio](../modules/14-asyncio/overview.en.md)
- [Threads and processes](../modules/15-concurrency/overview.en.md)

</details>

<details><summary>Sources</summary>

- [asyncio.create_task](https://docs.python.org/3/library/asyncio-task.html#asyncio.create_task)
- [Task cancellation](https://docs.python.org/3/library/asyncio-task.html#task-cancellation)

</details>
