---
title: "Tenacity: advanced"
lang: en
track: python
kind: library
doc: advanced
slug: tenacity
part: 2
tags: [tenacity,retry,backoff,resilience]
versions: "tenacity 9.2.1, Python 3.15"
status: draft
updated: 2026-12-04
---

# Tenacity: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). The examples were run on Python 3.15.2, tenacity 9.2.1.

## Exponential backoff and jitter

```python
from tenacity import wait_chain, wait_exponential, wait_fixed, wait_incrementing


class State:  # the minimal retry state the wait strategies read
    def __init__(self, n: int) -> None:
        self.attempt_number = n
        self.outcome = None
        self.idle_for = 0
        self.seconds_since_start = 0


def waits(strategy, count: int = 6) -> list[float]:
    return [strategy(State(n)) for n in range(1, count + 1)]


print("exponential:", waits(wait_exponential(multiplier=1, min=1, max=10)))
print("chain      :", waits(wait_chain(wait_fixed(1), wait_fixed(5)), 3))
print("increment  :", waits(wait_incrementing(start=1, increment=2), 3))
```

```text
exponential: [1.0, 2, 4, 8, 10.0, 10.0]
chain      : [1.0, 5.0, 5.0]
increment  : [1.0, 3.0, 5.0]
```

`wait_exponential(multiplier=1, min=1, max=10)` grows as `multiplier * 2**(n-1)` and is bounded by `min`/`max`. If many clients failed at once, equal pauses bring them back at once — so randomness is added: `wait_random_exponential` or `wait_exponential_jitter`. Strategies combine:

```python
from tenacity import stop_after_attempt, stop_after_delay, wait_fixed, wait_random

stop = stop_after_attempt(3) | stop_after_delay(10)
wait = wait_fixed(1) + wait_random(0, 2)
print(type(stop).__name__, type(wait).__name__)
```

```text
stop_any wait_combine
```

`|` on `stop` — stop on any condition; `+` on `wait` — the sum of waits.

## The Retrying block and callbacks

```python
from tenacity import Retrying, stop_after_attempt, wait_none

calls = {"n": 0}
for attempt in Retrying(stop=stop_after_attempt(3), wait=wait_none()):
    with attempt:
        calls["n"] += 1
        if calls["n"] < 3:
            raise OSError("again")
print("succeeded after", calls["n"], "attempts")
```

```text
succeeded after 3 attempts
```

`Retrying` gives the same rules for a piece of code rather than a whole function; `AsyncRetrying` — for async code. In addition:

```python
from tenacity import RetryError, TryAgain, retry, stop_after_attempt, wait_none


@retry(stop=stop_after_attempt(2), wait=wait_none(), retry_error_callback=lambda state: "fallback")
def with_fallback() -> str:
    raise ValueError


print(with_fallback())


@retry(stop=stop_after_attempt(5), wait=wait_none())
def always_again() -> None:
    raise TryAgain  # an explicit "retry" signal, not an error


try:
    always_again()
except RetryError:
    print("attempts:", always_again.statistics["attempt_number"])
```

```text
fallback
attempts: 5
```

- `retry_error_callback` returns a value instead of `RetryError`.
- `TryAgain` asks to retry regardless of `retry=`.
- The callbacks `before`, `after`, `before_sleep` receive the attempt state.

## Async

```python
import asyncio

from tenacity import retry, stop_after_attempt, wait_none

calls = {"n": 0}


@retry(stop=stop_after_attempt(3), wait=wait_none())
async def fetch() -> str:
    calls["n"] += 1
    if calls["n"] < 3:
        raise OSError("temporary")
    return "async ok"


print(asyncio.run(fetch()), calls)
```

```text
async ok {'n': 3}
```

For `async def` the decorator uses `AsyncRetrying` and `asyncio.sleep` itself.

## Logging and statistics

```python
import logging
import sys

from tenacity import before_sleep_log, retry, stop_after_attempt, wait_none

logging.basicConfig(level="INFO", format="%(levelname)s %(message)s", stream=sys.stdout)
log = logging.getLogger("retry")
calls = {"n": 0}


@retry(stop=stop_after_attempt(3), wait=wait_none(), before_sleep=before_sleep_log(log, logging.INFO))
def work() -> int:
    calls["n"] += 1
    if calls["n"] < 3:
        raise OSError("boom")
    return 1


work()
print(work.statistics["attempt_number"], sorted(work.statistics))
```

```text
INFO Retrying __main__.work in 0 seconds as it raised OSError: boom.
INFO Retrying __main__.work in 0 seconds as it raised OSError: boom.
3 ['attempt_number', 'delay_since_first_attempt', 'idle_for', 'start_time']
```

`before_sleep_log` writes "Retrying … in N seconds as it raised …". The function's `statistics` holds `attempt_number`, `idle_for`, `delay_since_first_attempt`.

## Tests without real sleeps

```python
from tenacity import Retrying, stop_after_attempt, wait_exponential, wait_exponential_jitter

slept: list[float] = []
retrying = Retrying(stop=stop_after_attempt(4), wait=wait_exponential(multiplier=0.5),
                    sleep=slept.append, reraise=True)  # a fake sleep: nothing really waits

calls = {"n": 0}


def work() -> str:
    calls["n"] += 1
    if calls["n"] < 4:
        raise OSError("temporary")
    return "done"


print(retrying(work), slept)
print(type(wait_exponential_jitter(initial=1, max=10)).__name__)
```

```text
done [0.5, 1.0, 2.0]
wait_exponential_jitter
```

Pass `sleep=` with a fake function — the waits are recorded in a list and nothing really waits; or in tests substitute `wait_none()` through `retry_with(wait=wait_none())`. Check `statistics["attempt_number"]`.

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [14 · Asyncio](../../modules/14-asyncio/overview.en.md)
- [httpx](../httpx/overview.en.md)

## Sources

- [Tenacity: documentation (Waiting, Stopping, Logging, Statistics)](https://tenacity.readthedocs.io/en/latest/)
- [Tenacity: API Reference](https://tenacity.readthedocs.io/en/latest/api.html)
- [AWS: Exponential Backoff And Jitter](https://aws.amazon.com/blogs/architecture/exponential-backoff-and-jitter/)
