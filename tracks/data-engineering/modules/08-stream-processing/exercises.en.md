---
title: "Exercises: Stream processing"
lang: en
track: data-engineering
kind: module
doc: exercises
slug: 08-stream-processing
part: 2
tags: [data-engineering, stream-processing, windowing, watermark, exactly-once]
versions: "Python 3.13; Apache Flink and Spark Structured Streaming (from the documentation)"
status: draft
updated: 2026-12-30
---

# Exercises: Stream processing

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Delays

**Task:** print the delay of every event.

**Expected result:** the maximum is 10.

<details><summary>Hint</summary>

`arrival - event_time`.

</details>

<details><summary>Solution</summary>

```python
print([arrival - event_time for event_time, arrival, _ in events])
```

</details>

## 2. 🟡 Sliding windows

**Task:** windows of size 10 with step 5.

**Expected result:** an event belongs to two windows.

<details><summary>Hint</summary>

Two starts per event.

</details>

<details><summary>Solution</summary>

```python
totals = defaultdict(int)
for event_time, _, amount in events:
    last = event_time // 5 * 5
    for start in (last - 5, last):
        totals[start] += amount
print(dict(sorted(totals.items())))
```

</details>

## 3. 🔴 Sessions

**Task:** group times into sessions with a pause over 3.

**Expected result:** `[[1, 2, 3, 4, 6], [11], [16]]`.

<details><summary>Hint</summary>

Sort.

</details>

<details><summary>Solution</summary>

```python
times = sorted(t for t, _, _ in events)
sessions = [[times[0]]]
for t in times[1:]:
    if t - sessions[-1][-1] > 3:
        sessions.append([])
    sessions[-1].append(t)
print(sessions)
```

</details>
