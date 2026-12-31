---
title: "Exercises: 09 · Reliability"
lang: en
track: rest
kind: module
doc: exercises
slug: 09-reliability
part: 2
tags: [rest, idempotency, retries, rate-limiting, long-running-operations]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Exercises: 09 · Reliability

🌐 [Русский](exercises.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · **Exercises**

> Solve them yourself before opening the hints. Exercise 3 changes the server from the [basics](basics.en.md).

## 1. 🟢 Who needs a key

**Task:** which requests need a key: `GET /orders`, `POST /orders`, `PUT /carts/9`, `POST /orders/17/refunds`?

<details><summary>Hint</summary>

What happens on a repeat?

</details>

<details><summary>Solution</summary>

`POST /orders` and `POST /orders/17/refunds`: a repeat creates a second order or refund. `GET` is safe, `PUT` replaces the same with the same.

</details>

## 2. 🟡 Retry pauses

**Task:** write a function for the pause before attempt `n` (from zero): jitter from 0 to `0.5 * 2^n` seconds, at most 30.

<details><summary>Hint</summary>

`random.uniform` and `min`.

</details>

<details><summary>Solution</summary>

```python
import random


def delay(attempt, retry_after=None):
    if retry_after is not None:
        return retry_after
    return random.uniform(0, min(30, 0.5 * 2 ** attempt))
```

The `Retry-After` sent by the server outweighs your own calculation.

</details>

## 3. 🔴 Do not lose the key

**Task:** a bad body should give `400` and release the key.

<details><summary>Hint</summary>

Wrap the parsing in `try` and delete the entry from `seen`.

</details>

<details><summary>Solution</summary>

```python
        try:
            time.sleep(float(self.headers.get("X-Delay", 0)))  # a slow payment provider
            payment = {"id": len(payments) + 1, **json.loads(raw)}
        except (ValueError, TypeError):
            del seen[key]  # nothing was done: the client may fix the request and retry
            return self.problem(400, "Malformed request")
        payments.append(payment)
        seen[key] = (raw, payment)
        self.reply(201, payment)
```

After `400` the same key with a corrected body gives `201`. A key may be released only while it is certain there was no effect.

</details>
