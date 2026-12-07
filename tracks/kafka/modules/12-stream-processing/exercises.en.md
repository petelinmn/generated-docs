---
title: "Exercises: Stream processing"
lang: en
track: kafka
kind: module
doc: exercises
slug: 12-stream-processing
part: 3
tags: [kafka, stream-processing, kafka-streams, windowing, state-store]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-07
---

# Exercises: Stream processing

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Total per customer

**Task:** sum each customer's orders from `orders`.

**Expected result:** `{'ann': 740, 'bob': 900}`.

<details><summary>Hint</summary>

a dictionary by key.

</details>

<details><summary>Solution</summary>

```python
totals = {}
for key, order, _ in read_all("orders"):
    totals[key] = totals.get(key, 0) + order["total"]
print(totals)
```

```text
{'ann': 740, 'bob': 900}
```

</details>

## 2. One-minute windows

**Task:** assign timestamps `[5, 59, 60, 125]` (seconds) to one-minute windows.

**Expected result:** `{0: 2, 60: 1, 120: 1}`.

<details><summary>Hint</summary>

the window start is `t - t % 60`.

</details>

<details><summary>Solution</summary>

```python
from collections import Counter

print(dict(Counter(t - t % 60 for t in [5, 59, 60, 125])))
```

```text
{0: 2, 60: 1, 120: 1}
```

</details>

## 3. Restoring state

**Task:** write counters to a `counts` topic and rebuild the dictionary from it.

**Expected result:** the latest value per key.

<details><summary>Hint</summary>

that is a changelog.

</details>

<details><summary>Solution</summary>

```python
produce("counts", [("ann", 1), ("bob", 1), ("ann", 2)])
restored = {key: value for key, value, _ in read_all("counts")}
print(restored)
```

```text
{'ann': 2, 'bob': 1}
```

</details>
