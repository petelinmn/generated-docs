---
title: "Exercises: testing in production"
lang: en
track: testing
kind: module
doc: exercises
slug: 14-testing-in-production
part: 3
tags: [testing-in-production, canary-release, feature-flags, chaos-engineering, synthetic-monitoring]
status: draft
updated: 2026-12-16
---

# Exercises: testing in production

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Your percentage

Enable a feature for 25% of users and check the share.

<details><summary>Hint</summary>

`enabled(u, "x", 25)`.

</details>

<details><summary>Solution</summary>

```python
print(sum(enabled(u, "x", 25) for u in users))  # close to 250
```

</details>

## 2. Latency

Add a p95 comparison to `verdict`.

<details><summary>Hint</summary>

A relative growth threshold.

</details>

<details><summary>Solution</summary>

```python
def slower(base_p95, canary_p95, factor=1.2):
    return canary_p95 > base_p95 * factor
```

</details>

## 3. Differences

Fix `new_price` so that the shadow run finds nothing.

<details><summary>Hint</summary>

The boundary and rounding.

</details>

<details><summary>Solution</summary>

```python
def new_price(total):
    return total - total // 10 if total >= 100 else total
```

</details>
