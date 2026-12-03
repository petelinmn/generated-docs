---
title: "Exercises: LLMs in production"
lang: en
track: llm
kind: module
doc: exercises
slug: 15-production
part: 3
tags: [llm,production,cost,latency,observability,guardrails,fallback,reliability]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-03
---

# Exercises: LLMs in production

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers.

## 1. 🟢 Budget

**Task:** write a function rejecting a charge that would exceed the limit.

**Expected result:** with a limit of 1.0 and charges 0.6 and 0.6 the second is rejected.

<details><summary>Hint</summary>

Check before adding.

</details>

<details><summary>Solution</summary>

```python
def charge(spent, cost, limit):
    if spent + cost > limit:
        raise ValueError("budget exceeded")
    return spent + cost

s = charge(0.0, 0.6, 1.0)
try: charge(s, 0.6, 1.0)
except ValueError as e: print(e)   # budget exceeded
```

</details>

## 2. 🟢 Percentile

**Task:** implement the nearest-rank percentile.

**Expected result:** p50 = 3 for `[1, 2, 3, 4, 5]`.

<details><summary>Hint</summary>

`k = ceil(p/100 * n)`.

</details>

<details><summary>Solution</summary>

```python
import math

def percentile(values, p):
    s = sorted(values)
    return s[max(1, math.ceil(p / 100 * len(s))) - 1]

print(percentile([1, 2, 3, 4, 5], 50), percentile([1, 2, 3, 4, 5], 95))   # 3 5
```

</details>

## 3. 🟡 Email redaction

**Task:** replace email addresses with the label `[email]`.

**Expected result:** `Hi [email]!` for `Hi a@b.com!`.

<details><summary>Hint</summary>

Use `re.sub`.

</details>

<details><summary>Solution</summary>

```python
import re

def redact(text):
    return re.sub(r"[\w.+-]+@[\w-]+\.[\w.]+", "[email]", text)

print(redact("Hi a@b.com!"))   # Hi [email]!
```

</details>

## 4. 🔴 A fallback chain

**Task:** call models in order and return the name of the first successful one.

**Expected result:** `'b'` if `a` failed and `b` answered.

<details><summary>Hint</summary>

Catch exceptions in a loop.

</details>

<details><summary>Solution</summary>

```python
def first_ok(models):
    for name, fn in models:
        try:
            fn()
            return name
        except Exception:
            continue
    raise RuntimeError("all failed")

def bad():
    raise TimeoutError()

print(first_ok([("a", bad), ("b", lambda: "ok")]))   # b
```

</details>
