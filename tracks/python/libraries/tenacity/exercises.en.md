---
title: "Exercises: Tenacity"
lang: en
track: python
kind: library
doc: exercises
slug: tenacity
part: 2
tags: [tenacity,retry,backoff,resilience]
versions: "tenacity 9.2.1, Python 3.15"
status: draft
updated: 2026-12-04
---

# Exercises: Tenacity

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Python 3.15.

## 1. 🟢 Retrying a read

**Task:** a function `read_config()` fails with `OSError` twice and returns `"cfg"` on the third call. Wrap it so the call returns `cfg` without pauses, and print the number of attempts.

**Expected result:** `cfg 3`.

<details><summary>Hint</summary>

`stop_after_attempt(3)`, `wait_none()`, `statistics`.

</details>

<details><summary>Solution</summary>

```python
from tenacity import retry, retry_if_exception_type, stop_after_attempt, wait_none

calls = {"n": 0}


@retry(retry=retry_if_exception_type(OSError), stop=stop_after_attempt(3), wait=wait_none())
def read_config() -> str:
    calls["n"] += 1
    if calls["n"] < 3:
        raise OSError("busy")
    return "cfg"


print(read_config(), read_config.statistics["attempt_number"])
```

```text
cfg 3
```

</details>

## 2. 🟡 Polling for readiness

**Task:** a function `status()` returns `"pending"` twice, then `"done"`. Retry on the result until `done`, at most 5 attempts; record the waits (linear 1, 2, …) in a list without really waiting.

**Expected result:** `done [1.0, 2.0]`.

<details><summary>Hint</summary>

`retry_if_result(lambda s: s != "done")`, `wait_incrementing(start=1, increment=1)`, `sleep=list.append`.

</details>

<details><summary>Solution</summary>

```python
from tenacity import Retrying, retry_if_result, stop_after_attempt, wait_incrementing

answers = iter(["pending", "pending", "done"])
slept: list[float] = []

retrying = Retrying(retry=retry_if_result(lambda s: s != "done"), stop=stop_after_attempt(5),
                    wait=wait_incrementing(start=1, increment=1), sleep=slept.append)
print(retrying(lambda: next(answers)), slept)
```

```text
done [1.0, 2.0]
```

</details>

## 3. 🔴 A reliable client

**Task:** an async `fetch()` fails with `TimeoutError` twice and then returns `"data"`; on `ValueError` it must not be retried. Needed: up to 4 attempts, exponential wait without real waiting (replace `sleep`), `reraise=True`. Show the success and that `ValueError` is not retried.

**Expected result:** `data 3 [1.0, 2.0]` and `ValueError 1`.

<details><summary>Hint</summary>

`AsyncRetrying` takes `sleep` as a coroutine.

</details>

<details><summary>Solution</summary>

```python
import asyncio

from tenacity import AsyncRetrying, retry_if_exception_type, stop_after_attempt, wait_exponential

slept: list[float] = []


async def fake_sleep(seconds: float) -> None:
    slept.append(seconds)


def make() -> AsyncRetrying:
    return AsyncRetrying(retry=retry_if_exception_type(TimeoutError), stop=stop_after_attempt(4),
                         wait=wait_exponential(multiplier=1), sleep=fake_sleep, reraise=True)


async def main() -> None:
    calls = {"n": 0}

    async def fetch() -> str:
        calls["n"] += 1
        if calls["n"] < 3:
            raise TimeoutError
        return "data"

    print(await make()(fetch), calls["n"], slept)

    bad = {"n": 0}

    async def validate() -> None:
        bad["n"] += 1
        raise ValueError("bad payload")

    try:
        await make()(validate)
    except ValueError as e:
        print(type(e).__name__, bad["n"])


asyncio.run(main())
```

```text
data 3 [1.0, 2.0]
ValueError 1
```

</details>
