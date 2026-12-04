---
title: "Tenacity: basics"
lang: en
track: python
kind: library
doc: basics
slug: tenacity
part: 2
tags: [tenacity,retry,backoff,resilience]
versions: "tenacity 9.2.1, Python 3.15"
status: draft
updated: 2026-12-04
---

# Tenacity: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run on Python 3.15.2, tenacity 9.2.1.

## Installation

```console
uv add tenacity
```

## retry and limiting attempts

```python
from tenacity import retry, stop_after_attempt, wait_fixed

calls = {"n": 0}


@retry(stop=stop_after_attempt(3), wait=wait_fixed(0))
def flaky() -> str:
    calls["n"] += 1
    if calls["n"] < 3:
        raise ConnectionError("down")
    return "ok"


print(flaky(), calls)
```

```text
ok {'n': 3}
```

- `stop_after_attempt(3)` — at most three attempts (the call + two retries).
- `wait_fixed(0)` — the pause between attempts (zero here for a fast example; in real code — seconds).
- Without `stop` the decorator retries **forever**, without `wait` — with no pauses.

## What the caller sees

```python
from tenacity import RetryError, retry, stop_after_attempt, wait_none


@retry(stop=stop_after_attempt(2), wait=wait_none())
def bad() -> None:
    raise ValueError("x")


@retry(stop=stop_after_attempt(2), wait=wait_none(), reraise=True)
def bad_reraise() -> None:
    raise ValueError("x")


try:
    bad()
except RetryError as e:
    print("RetryError, last error:", repr(e.last_attempt.exception()), "attempt", e.last_attempt.attempt_number)

try:
    bad_reraise()
except ValueError as e:
    print("original error:", e)
```

```text
RetryError, last error: ValueError('x') attempt 2
original error: x
```

By default `RetryError` is raised after the last attempt; the function's error is in `last_attempt`. With `reraise=True` the caller gets the original exception — usually more convenient, since existing `except` clauses keep working.

## Which errors to retry

```python
from tenacity import RetryError, retry, retry_if_exception_type, retry_if_result, stop_after_attempt, wait_none


@retry(retry=retry_if_exception_type(KeyError), stop=stop_after_attempt(3), wait=wait_none())
def only_key() -> None:
    raise ValueError("not in the retry list")


try:
    only_key()
except ValueError as e:
    print("not retried:", e, "| attempts:", only_key.statistics["attempt_number"])


@retry(retry=retry_if_result(lambda r: r is None), stop=stop_after_attempt(3), wait=wait_none())
def poll() -> None:
    return None


try:
    poll()
except RetryError as e:
    print("gave up, last result:", e.last_attempt.result())
```

```text
not retried: not in the retry list | attempts: 1
gave up, last result: None
```

Without `retry=` any exception is retried — including bugs like `TypeError`. Retry **only** temporary errors: `retry_if_exception_type((ConnectionError, TimeoutError))`. `retry_if_result` retries on a value (polling "is it ready").

## Related materials

- [Advanced theory](advanced.en.md)
- [httpx](../httpx/overview.en.md)
- Analogues: [C#: Polly](../../../csharp/libraries/polly/overview.en.md)

## Sources

- [Tenacity: documentation](https://tenacity.readthedocs.io/en/latest/)
- [Tenacity: API Reference](https://tenacity.readthedocs.io/en/latest/api.html)
- [Tenacity on GitHub: README](https://github.com/jd/tenacity)
