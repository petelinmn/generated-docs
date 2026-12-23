---
title: "Exercises: Resilience"
lang: en
track: microservices
kind: module
doc: exercises
slug: 06-resilience
part: 2
tags: [resilience, timeout, retry, circuit-breaker, bulkhead, fallback, backoff]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Exercises: Resilience

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A retry with backoff

**Task:** Implement a call with retries: up to three attempts, delays of 0.1, 0.2 and 0.4 seconds (simulate the pause by accumulating time rather than `sleep`).

**Expected result:**

attempts=3 waited=0.3 result=ok

<details><summary>Hint</summary>

Count the accumulated waiting time and return the result of the first successful attempt.

</details>

<details><summary>Solution</summary>

```python
def call_with_backoff(fn, retries=3, base=0.1):
    waited = 0.0
    for attempt in range(1 + retries):
        try:
            return fn(attempt), attempt + 1, round(waited, 2)
        except ConnectionError:
            waited += base * 2 ** attempt
    raise ConnectionError("gave up")

def flaky(attempt):
    if attempt < 2:
        raise ConnectionError("down")   # the first two attempts fail
    return "ok"

result, attempts, waited = call_with_backoff(flaky)
print(f"attempts={attempts} waited={waited} result={result}")
```

```text
attempts=3 waited=0.3 result=ok
```

The first two attempts fail (we wait 0.1 and 0.2), the third succeeds. Real code calls `time.sleep` with jitter instead of accumulating.

</details>

## 2. 🟡 A threshold by failure share

**Task:** Change the circuit breaker so that it opens not after N failures in a row but when the failure share in the last 10 calls is at least 50 % (and there are at least 10 calls).

**Expected result:**

state=open after 5 failures of 10

<details><summary>Hint</summary>

Keep a window of the last results (`collections.deque(maxlen=10)`).

</details>

<details><summary>Solution</summary>

```python
from collections import deque

class RateBreaker:
    def __init__(self, window=10, threshold=0.5):
        self.results = deque(maxlen=window)
        self.window, self.threshold, self.state = window, threshold, "closed"

    def record(self, ok):
        self.results.append(ok)
        if len(self.results) == self.window:
            failures = self.results.count(False)
            if failures / self.window >= self.threshold:
                self.state = "open"
        return self.state

b = RateBreaker()
for ok in [True, False] * 5:
    state = b.record(ok)
print(f"state={state} after {b.results.count(False)} failures of {b.window}")
```

```text
state=open after 5 failures of 10
```

A share in a window is more robust to single failures than a count of consecutive ones, especially at high traffic.

</details>

## 3. 🔴 A timeout budget

**Task:** A user request must complete within 2 seconds. It calls service A, which calls B, which calls C. Assign timeouts to each call and explain.

<details><summary>Hint</summary>

Each next timeout must be smaller than the previous with a margin for its own work.

</details>

<details><summary>Solution</summary>

An example: user → gateway 2.0 s; gateway → A 1.8 s; A → B 1.2 s; B → C 0.6 s.

- Each level leaves a margin for its own processing and the answer, so timeouts decrease toward the dependency.
- If C is slow, B gives up after 0.6 s and has time to return a fallback or an error, A has time to react, and the gateway answers the user within their 2 seconds.
- Retries are acceptable at one level (for example B → C one retry within the budget), otherwise the budget is overspent.

</details>
