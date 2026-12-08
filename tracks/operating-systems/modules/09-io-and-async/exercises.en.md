---
title: "Exercises: I/O and asynchrony"
lang: en
track: operating-systems
kind: module
doc: exercises
slug: 09-io-and-async
part: 3
tags: [computer-science, operating-systems, non-blocking-io, epoll, io-uring, iocp, event-loop]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: I/O and asynchrony

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Lines from chunks

**Task:** assemble lines from arbitrarily split data.

**Expected result:**

```text
([b'abc', b'def', b''], b'g')
```

<details><summary>Hint</summary>

The last piece after `split` is incomplete.

</details>

<details><summary>Solution</summary>

```python
def read_lines(chunks):
    buffer, lines = b"", []
    for chunk in chunks:
        buffer += chunk
        *complete, buffer = buffer.split(b"\n")
        lines += complete
    return lines, buffer

print(read_lines([b"ab", b"c\nde", b"f\n\ng"]))
```

```text
([b'abc', b'def', b''], b'g')
```

Any delimiter-based protocol works like this.

</details>

## 2. 🟡 Limit concurrency

**Task:** run 10 jobs, at most three at once.

**Expected result:**

```text
(285, 3)
```

<details><summary>Hint</summary>

`asyncio.Semaphore`.

</details>

<details><summary>Solution</summary>

```python
import asyncio

async def limited(items, limit):
    gate, active, peak = asyncio.Semaphore(limit), 0, 0
    async def job(x):
        nonlocal active, peak
        async with gate:
            active += 1
            peak = max(peak, active)
            await asyncio.sleep(0.01)
            active -= 1
            return x * x
    results = await asyncio.gather(*map(job, items))
    return sum(results), peak

print(asyncio.run(limited(range(10), 3)))
```

```text
(285, 3)
```

`gather` preserves result order.

</details>

## 3. 🔴 Timeout

**Task:** cancel a slow operation.

**Expected result:**

```text
timed out
```

<details><summary>Hint</summary>

`asyncio.timeout`.

</details>

<details><summary>Solution</summary>

```python
import asyncio

async def slow():
    await asyncio.sleep(1)
    return "done"

async def main():
    try:
        async with asyncio.timeout(0.05):
            return await slow()
    except TimeoutError:
        return "timed out"

print(asyncio.run(main()))
```

```text
timed out
```

Cancellation reaches the coroutine as `CancelledError` at its await point.

</details>
