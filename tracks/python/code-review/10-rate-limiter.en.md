---
title: "10 · A rate limiter"
lang: en
track: python
kind: code-review
doc: task
slug: 10-rate-limiter
part: 3
tags: [code-review]
versions: "Python 3.12+"
status: draft
updated: 2026-12-16
---


# 10 · A rate limiter 🔴

🌐 [Русский](10-rate-limiter.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

The limiter is used from several web server threads. Requirements:

- No more than `limit` permissions per user within `window` seconds (a sliding window).
- `allow` is thread-safe.
- A rejected request does not spend the quota.
- Changes of the system clock do not affect it.
- Memory does not grow forever because of users who never come back: `cleanup` is there for that.

## Code

`rate_limiter.py`:

```python
import threading
import time
from collections.abc import Callable


class RateLimiter:
    def __init__(self, limit: int, window: float, clock: Callable[[], float] = time.time):
        self.limit = limit
        self.window = window
        self.clock = clock
        self.calls: dict[str, list[float]] = {}
        self.lock = threading.Lock()

    def allow(self, user: str) -> bool:
        now = self.clock()
        calls = self.calls.setdefault(user, [])
        calls[:] = [t for t in calls if now - t < self.window]
        calls.append(now)

        if len(calls) > self.limit:
            return False
        return True

    def cleanup(self) -> None:
        now = self.clock()
        for user, calls in self.calls.items():
            if not calls or now - calls[-1] >= self.window:
                del self.calls[user]
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 1 blocker and 3 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 7 · important · wall clock instead of a monotonic one**

`time.time` jumps on clock synchronisation and adjustment: backwards, the user is blocked for long; forwards, the limit resets. Intervals need `time.monotonic`.

**PR comment:** "Measure intervals with `time.monotonic`"

</details>

<details><summary>Problem 2</summary>

**Line 16 · blocker · the lock is declared and never used**

Checking and changing the list is not atomic: two threads see a free slot at once, and `calls[:] = …` may erase the other's record. The GIL does not protect against this, free-threaded builds even less so. Put the whole body of `allow` under `with self.lock`.

**PR comment:** "Blocker: `self.lock` is never acquired"

</details>

<details><summary>Problem 3</summary>

**Lines 18 and 20 · important · rejected requests spend the quota**

The time is recorded before the check. A client that retries more often than the window is never unblocked, and the list grows. Check `>= self.limit` first, then append.

**PR comment:** "Record the time only for an allowed request"

</details>

<details><summary>Problem 4</summary>

**Line 26 · important · deleting from a dict while iterating**

After the first `del` the next loop step raises `RuntimeError: dictionary changed size during iteration`. Iterate over a copy `list(self.calls.items())` and hold the lock.

**PR comment:** "`cleanup` crashes on the first deletion"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 17.** Slice assignment changes the very list the dictionary refers to, which is intentional: a plain `calls = [...]` would create a new list and leave the old one in the dictionary.

</details>

<details><summary>Comments that do not count</summary>

`if …: return False; return True` can be folded. The limiter lives in one process: with several workers the limit multiplies, so a shared counter is needed, for example in [Redis](../../redis/overview.en.md). A `deque` would be faster than a list.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/rate_limiter.py](code/fixed/rate_limiter.py), [code/tests/test_rate_limiter.py](code/tests/test_rate_limiter.py).

```bash
cd tracks/python/code-review/code
python -m pytest tests/test_rate_limiter.py
```

</details>

<details><summary>Related materials</summary>

- [Threads and processes](../modules/15-concurrency/overview.en.md)
- [Decorators and closures](../modules/10-decorators-and-closures/overview.en.md)

</details>

<details><summary>Sources</summary>

- [time.monotonic](https://docs.python.org/3/library/time.html#time.monotonic)
- [threading.Lock](https://docs.python.org/3/library/threading.html#lock-objects)

</details>
