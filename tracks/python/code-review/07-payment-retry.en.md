---
title: "07 · Retrying a payment"
lang: en
track: python
kind: code-review
doc: task
slug: 07-payment-retry
part: 2
tags: [code-review]
versions: "Python 3.12+"
status: draft
updated: 2026-12-16
---


# 07 · Retrying a payment 🟡

🌐 [Русский](07-payment-retry.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A payment gateway client is getting retries. Requirements:

- `send(payload)` sends a payment and may raise `TimeoutError` (no answer, the payment **may have gone through**) or `ValueError` (the gateway rejected the data).
- At most 3 attempts in total.
- Only transient errors (`TimeoutError`, `ConnectionError`) are retried.
- The gateway does not charge twice if the retries carry the same idempotency key `key`.
- The pauses grow: 1 s, 2 s. If all attempts fail, the error reaches the caller.

## Code

`payment_retry.py`:

```python
import time
import uuid
from collections.abc import Callable

RETRIES = 3


def pay(send: Callable[[dict], str], amount: int, sleep=time.sleep) -> str | None:
    attempt = 0
    while attempt <= RETRIES:
        payload = {"amount": amount, "key": str(uuid.uuid4())}
        try:
            return send(payload)
        except Exception as error:
            print(f"attempt {attempt} failed: {error}")
            attempt += 1
            sleep(attempt)
    return None
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**5 problems:** 1 blocker and 4 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 10 · important · four attempts instead of three**

`attempt` takes 0, 1, 2, 3: four calls. `for attempt in range(1, ATTEMPTS + 1)` reads unambiguously.

**PR comment:** "This makes 4 attempts, the requirement says 3"

</details>

<details><summary>Problem 2</summary>

**Line 11 · blocker · a new idempotency key on every attempt**

After a `TimeoutError` the payment may have gone through. A retry with a new key is a new payment for the gateway, which charges again. Create the key once, before the loop.

**PR comment:** "Blocker: double charge. One key for all attempts"

</details>

<details><summary>Problem 3</summary>

**Line 14 · important · permanent errors are retried too**

Rejected data does not become valid on the second try, and programming errors hide behind retries. Catch only `TimeoutError` and `ConnectionError`.

**PR comment:** "Retry only transient errors"

</details>

<details><summary>Problem 4</summary>

**Line 17 · important · wrong pauses and a useless final one**

The pauses are 1, 2, 3, 4 s, and waiting after the last failure is pointless. Use `2 ** (attempt - 1)` with no pause after the last attempt.

**PR comment:** "Pauses of 1 and 2 s; do not wait after the last attempt"

</details>

<details><summary>Problem 5</summary>

**Line 18 · important · the failure turns into `None`**

The caller does not learn what happened and may consider the payment declined although it may have gone through. Re-raise the last exception (`raise`).

**PR comment:** "Raise instead of returning `None`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 8.** The sleep function is a parameter so that tests do not wait real seconds. The default is a reference to a function, which is immutable, so there is no mutable-default trap.

</details>

<details><summary>Comments that do not count</summary>

Validate the amount before sending; `print` instead of `logging`; jitter is usually added to the pauses. In practice [Tenacity](../libraries/tenacity/overview.en.md) is used for retries.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/payment_retry.py](code/fixed/payment_retry.py), [code/tests/test_payment_retry.py](code/tests/test_payment_retry.py).

```bash
cd tracks/python/code-review/code
python -m pytest tests/test_payment_retry.py
```

</details>

<details><summary>Related materials</summary>

- [Exceptions and context managers](../modules/06-exceptions-and-context-managers/overview.en.md)
- [Tenacity](../libraries/tenacity/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Built-in exceptions: OS exceptions](https://docs.python.org/3/library/exceptions.html#os-exceptions)
- [range](https://docs.python.org/3/library/stdtypes.html#range)

</details>
