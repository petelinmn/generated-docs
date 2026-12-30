---
title: "Stream processing"
lang: en
track: data-engineering
kind: module
doc: overview
slug: 08-stream-processing
part: 2
levels: [1, 2, 3, 4]
tags: [data-engineering, stream-processing, windowing, watermark, exactly-once]
versions: "Python 3.13; Apache Flink and Spark Structured Streaming (from the documentation)"
status: draft
updated: 2026-12-30
---

# Stream processing

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A stream has no end, so totals are computed over windows. Events arrive late and out of order, and one has to decide how long to wait for them.

## Key ideas

- Event time and arrival time differ.
- A window bounds an endless stream.
- A watermark says: no earlier events are expected.
- Waiting longer is more accurate but later.

## Minimal example

```python
start = event_time // SIZE * SIZE
```

## When you need it

- ✅ Reaction within seconds: anti-fraud, monitoring, live counters.
- ❌ A daily report — batch is simpler.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | windows, event time, the watermark, lateness |
| [2. Advanced](advanced.en.md) | window types, state, stream joins |
| [3. Expert](expert.en.md) | checkpoints, guarantees, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn data-engineering 08-stream-processing level 5` |
| 6. Tests | not generated yet — `/learn data-engineering 08-stream-processing level 6` |

## Related materials

- Before: [01 · Data pipelines](../01-data-pipelines/overview.en.md), [07 · Distributed processing](../07-distributed-processing/overview.en.md)
- [Kafka](../../../kafka/overview.en.md)
