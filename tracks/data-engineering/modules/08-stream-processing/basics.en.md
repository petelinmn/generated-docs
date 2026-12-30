---
title: "Stream processing: basics"
lang: en
track: data-engineering
kind: module
doc: basics
slug: 08-stream-processing
part: 2
tags: [data-engineering, stream-processing, windowing, watermark, exactly-once]
versions: "Python 3.13; Apache Flink and Spark Structured Streaming (from the documentation)"
status: draft
updated: 2026-12-30
---

# Stream processing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-data-pipelines/overview.en.md), [Kafka](../../../kafka/overview.en.md) helps · **Time:** ~3 h

## What this module is about

The Tea Shop shows sales for every five minutes on a screen. The courier's mobile app sends events when there is a connection: a sale at 12:02 may arrive at 12:12. In which five minutes to record it, and can the 12:00–12:05 total already be considered final?

By the end you can explain windows and watermarks and choose the allowed lateness.

## The model

Postal ballots in an election: counted by the date of sending, not of receipt, but at some point acceptance is declared closed. What comes later is not counted or counted separately.

```mermaid
flowchart LR
  E["events, out of order"] --> W["assign window by event time"] --> S["keep state"] --> C{"watermark passed window end?"}
  C -->|yes| O["emit result"]
  C -->|no| S
```

## Key concepts

**An event** is a fact with the moment it happened.

**Event time** and **processing time** — when it happened and when it got there.

**A window** is a segment over which a total is computed. **Tumbling** windows follow one another without overlap.

**A watermark** is an estimate: there will be no more events with a time before this mark. Usually the maximum seen time minus the allowed lateness.

**State** is the intermediate sums of open windows that the engine keeps.

**A late event** arrived after its window closed.

## One stream, different patience

Seven events, five-minute windows. The event with time 4 arrives at minute 7, with time 2 at minute 12.

```python
from collections import defaultdict

# (event time, arrival time, amount) in minutes; arrival order is what the stream sees
events = [(1, 1, 10), (3, 3, 5), (6, 6, 7), (4, 7, 20), (11, 11, 1), (2, 12, 100), (16, 16, 3)]
SIZE = 5

def run(allowed_lateness):
    windows, closed, dropped, watermark = defaultdict(int), [], [], 0
    for event_time, _, amount in events:
        start = event_time // SIZE * SIZE
        if start + SIZE <= watermark:
            dropped.append((event_time, amount))
        else:
            windows[start] += amount
        watermark = max(watermark, event_time - allowed_lateness)
        for s in sorted(windows):
            if s + SIZE <= watermark:
                closed.append((s, windows.pop(s)))
    print(f"lateness {allowed_lateness}: closed {closed}, open {dict(windows)}, dropped {dropped}")

for lateness in (0, 3, 10):
    run(lateness)

by_arrival = defaultdict(int)
for _, arrival, amount in events:
    by_arrival[arrival // SIZE * SIZE] += amount
print("by arrival time:", dict(by_arrival))
```

```text
lateness 0: closed [(0, 15), (5, 7), (10, 1)], open {15: 3}, dropped [(4, 20), (2, 100)]
lateness 3: closed [(0, 35), (5, 7)], open {10: 1, 15: 3}, dropped [(2, 100)]
lateness 10: closed [(0, 135)], open {5: 7, 10: 1, 15: 3}, dropped []
by arrival time: {0: 15, 5: 27, 10: 101, 15: 3}
```

Reading it:

- With no waiting the window 0–5 closed as soon as an event with time 6 arrived: total 15, two events lost.
- With 3 minutes of waiting event "4" made it: total 35, only the very late one lost.
- With 10 everything is counted, window 0–5 gives 135, but only it is published: the others are still open.
- Grouping by arrival time gives a third picture: 101 in window 10–15, though 100 of it is a sale from the start of the hour.

There is no correct waiting value: it is an agreement between freshness and completeness. It is chosen by the measured distribution of delays.

## What to do with late events

| Option | Consequence |
|---|---|
| drop | totals are understated, this must be measured |
| send to a separate stream | can be computed later |
| update an emitted total | the consumer must accept corrections |
| recompute by batch at night | two codebases, but an exact total |

## When to use what

| Need | Approach |
|---|---|
| a simple reaction to each event | a [Kafka](../../../kafka/overview.en.md) consumer |
| windows, state, joins | Flink, Spark Structured Streaming, Kafka Streams |
| an update every few minutes | scheduled micro-batches |
| a daily report | batch |

## Try it yourself

<details>
<summary>Raise the window size to 15.</summary>

There are fewer late events: event "2" more often falls into a still open window, but the total takes longer.

</details>

<details>
<summary>Add an event with time 100 in the middle of the list.</summary>

The watermark jumps forward and all following "normal" events become late. Device clocks cannot be taken on trust.

</details>

<details>
<summary>Duplicate an event in the list.</summary>

The sum counts it twice: deduplication by identifier is needed.

</details>

## Beginner mistakes

- ❌ Computing by arrival time and calling it sales for the period.
- ❌ Not measuring the share of late events.
- ❌ State without a lifetime.
- ❌ Assuming events are unique and ordered.

## Summary

- Windows cut an endless stream.
- A watermark decides when to emit a total.
- Late events need an explicit policy.
- Streaming is justified only by a need for speed.

**Next:** where to store both events and totals cheaply and reliably — [module 09](../09-data-lake-and-lakehouse/overview.en.md). Window types are in [advanced theory](advanced.en.md).

## Related materials

- [Observability](../../../observability/overview.en.md)

## Sources

- [Flink: Timely stream processing](https://nightlies.apache.org/flink/flink-docs-stable/docs/concepts/time/)
- [Spark: Structured Streaming programming guide](https://spark.apache.org/docs/latest/streaming/index.html)
