---
title: "Exercises: Multiple regions and cost"
lang: en
track: microservices
kind: module
doc: exercises
slug: 18-multi-region-and-cost
part: 3
tags: [multi-region, replication, rpo-rto, active-active, finops, data-residency]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Exercises: Multiple regions and cost

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Loss on failure

**Task:** For a replication lag of 2 seconds and 150 writes per second compute the possible loss of writes when the primary region fails.

**Expected result:**

up to 300 writes lost

<details><summary>Hint</summary>

Multiply the write rate by the lag.

</details>

<details><summary>Solution</summary>

```python
rate, lag = 150, 2
print(f"up to {rate * lag} writes lost")
```

```text
up to 300 writes lost
```

This value is an RPO estimate in writes. For payment data it must be zero, so synchronous replication is applied there.

</details>

## 2. 🟡 The nearest live region

**Task:** Implement choosing the nearest live region from a latency table. For a user in `us` with `us` down and `eu`, `asia` alive print the chosen region.

**Expected result:**

eu

<details><summary>Hint</summary>

Among live regions take the minimum by latency.

</details>

<details><summary>Solution</summary>

```python
RTT = {("us", "eu"): 110, ("us", "asia"): 180}

def pick(user, alive):
    return min(alive, key=lambda r: RTT[(user, r)])

print(pick("us", ["eu", "asia"]))
```

```text
eu
```

Of the two live regions `eu` is closer to `us` (110 ms against 180).

</details>

## 3. 🔴 Is a second region needed

**Task:** A company's internal reporting service: 200 users in one city, up to an hour of unavailability a year is acceptable. Is a second region needed?

<details><summary>Hint</summary>

Compare the availability requirement with the price.

</details>

<details><summary>Solution</summary>

Most likely **no**. The users are in one place, latency is not a problem, an hour of downtime a year is acceptable. Several availability zones in one region and regular backups with tested restoration are enough. A second region would double costs and add the complexity of replication and drills without proportional benefit.

</details>
