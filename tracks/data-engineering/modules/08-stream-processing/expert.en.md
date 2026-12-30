---
title: "Stream processing: expert"
lang: en
track: data-engineering
kind: module
doc: expert
slug: 08-stream-processing
part: 2
tags: [data-engineering, stream-processing, windowing, watermark, exactly-once]
versions: "Python 3.13; Apache Flink and Spark Structured Streaming (from the documentation)"
status: draft
updated: 2026-12-30
---

# Stream processing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Checkpoints

The engine periodically saves a consistent snapshot of state and read positions. After a failure it restores the snapshot and rereads the stream from the positions.

## Exactly-once

Inside the engine — through checkpoints. Up to the sink — an idempotent write or a transactional (two-phase) commit.

## State

Kept in memory or in an embedded database (RocksDB) on disk; its size determines recovery time.

## Backpressure

A slow sink slows reading; lag grows.

## Gotchas

- A logic change may make an old checkpoint incompatible.
- Replaying gives a different result if processing time is used.
- A hot key overloads one task.
- Device clocks lie.
- The first result appears only after the watermark moves.

## Trade-offs

Latency, completeness, cost of state and operational complexity.

> ⚠️ Check: internals are described from the documentation.

## Code review

Bad:

```python
totals[event["shop"]] += event["amount"]   # in memory, never expires
```

Comments: lost on restart; duplicates; no window.

Better: state in an engine with a window, TTL and checkpoints.

## Code review checklist

- By which time do we compute?
- What about late and duplicate events?
- Is state bounded?
- How to recover?

## Interview questions

**1. Event time versus processing time?**

<details><summary>Answer</summary>

When it happened versus when processed.

</details>

**2. What is a watermark?**

<details><summary>Answer</summary>

An estimate of completeness by time.

</details>

**3. Window types?**

<details><summary>Answer</summary>

Tumbling, hopping, session.

</details>

**4. What is state?**

<details><summary>Answer</summary>

Data accumulated between events.

</details>

**5. How does a stream recover?**

<details><summary>Answer</summary>

From a checkpoint with rereading.

</details>

**6. Exactly-once to the sink?**

<details><summary>Answer</summary>

Idempotency or a transaction.

</details>

**7. Backpressure?**

<details><summary>Answer</summary>

Slowing the source.

</details>

**8. How to choose allowed lateness?**

<details><summary>Answer</summary>

By the delay distribution and requirements.

</details>

**9. A session window?**

<details><summary>Answer</summary>

A window by pauses.

</details>

**10. Why does state grow?**

<details><summary>Answer</summary>

No window or TTL.

</details>

**11. Micro-batch versus stream?**

<details><summary>Answer</summary>

Portions versus per-event processing.

</details>

## Cheat sheet

- Event time → window → watermark → lateness policy.

## Related materials

- [Distributed systems](../../../distributed-systems/overview.en.md)

## Sources

- [Flink: Stateful stream processing](https://nightlies.apache.org/flink/flink-docs-stable/docs/concepts/stateful-stream-processing/)
- [The Dataflow Model](https://research.google/pubs/the-dataflow-model-a-practical-approach-to-balancing-correctness-latency-and-cost-in-massive-scale-unbounded-out-of-order-data-processing/)
