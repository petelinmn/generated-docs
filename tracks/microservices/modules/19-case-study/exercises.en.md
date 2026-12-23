---
title: "Exercises: A whole-system walkthrough"
lang: en
track: microservices
kind: module
doc: exercises
slug: 19-case-study
part: 3
tags: [case-study, architecture, saga, outbox, idempotency, modular-monolith]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Exercises: A whole-system walkthrough

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 An idempotent request

**Task:** Implement `handle(key, amount)` that changes the balance once per key. Call it twice with one key and once with another; print the balance.

**Expected result:**

balance = 15

<details><summary>Hint</summary>

Keep executed keys in a dict and return the stored result.

</details>

<details><summary>Solution</summary>

```python
balance = 0
done = {}

def handle(key, amount):
    global balance
    if key in done:
        return done[key]
    balance += amount
    done[key] = balance
    return balance

handle("a", 10)
handle("a", 10)        # a retry with the same key
handle("b", 5)
print("balance =", balance)
```

```text
balance = 15
```

The repeat with key `a` returned the earlier result and did not change the balance.

</details>

## 2. 🟡 A two-step saga

**Task:** Implement a saga: steps `reserve` and `charge`; if `charge` fails, `release` runs. Print the log when payment fails.

**Expected result:**

['reserve', 'charge failed', 'release']

<details><summary>Hint</summary>

A try/except around the second step, the compensation in the handler.

</details>

<details><summary>Solution</summary>

```python
def run(charge_ok):
    log = []

    def reserve():
        log.append("reserve")

    def charge():
        if not charge_ok:
            log.append("charge failed")
            raise RuntimeError("card declined")
        log.append("charge")

    def release():
        log.append("release")        # compensation of the completed step

    reserve()
    try:
        charge()
    except RuntimeError:
        release()
    return log

print(run(False))
```

```text
['reserve', 'charge failed', 'release']
```

Only completed steps are compensated: the reservation is released, the payment did not happen.

</details>

## 3. 🔴 Choosing an architecture

**Task:** A company: 3 teams, the domain is still unclear, there is no platform, the whole application is released once a week. Which architecture and order of actions do you recommend?

<details><summary>Hint</summary>

Use the questions of the selection heuristic.

</details>

<details><summary>Solution</summary>

Recommendation: a **modular monolith**, not microservices. The domain is unclear (boundaries have not been found yet), there is no platform (no automated release or observability), and the current weekly release works. Plan: define modules by business capability in the monolith ([02 · Decomposition](../02-decomposition/overview.en.md)); build the platform (automated release, logs, metrics, on-call, [09 · Observability](../09-observability/overview.en.md), [12 · Deployment and releases](../12-deployment/overview.en.md)); measure joint changes; when boundaries settle and a need for independent releases appears, extract parts gradually (strangler fig, [13 · Migration from a monolith](../13-migration/overview.en.md)), starting with the least coupled one.

</details>
