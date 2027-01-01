---
title: "Project: an analytics service"
lang: en
track: clickhouse
kind: project
doc: overview
slug: analytics-service
part: 2
tags: [clickhouse, analytics, materialized-view, aggregation, batching]
status: draft
updated: 2027-01-01
---

# Project: an analytics service

🌐 [Русский](overview.ru.md) · **English**

> We build a service: it accepts site events over HTTP, writes them to ClickHouse in batches and gives reports in fractions of a second. It practises table schemas, inserting, materialized views and reading query plans.

**Uses modules:** [02 · Types and schema](../../modules/02-data-types-and-schema/overview.en.md), [03 · MergeTree and the primary key](../../modules/03-mergetree-and-primary-key/overview.en.md), [05 · Inserting data](../../modules/05-inserting-data/overview.en.md), [06 · Materialized views](../../modules/06-materialized-views-and-projections/overview.en.md), [09 · Partitions, TTL and storage](../../modules/09-partitioning-ttl-and-storage/overview.en.md), [10 · Query performance](../../modules/10-query-performance/overview.en.md)  
**Time:** ~8–10 h

## Requirements

### Mandatory

- The server is a disposable container with the prefix `learn-` on a free port, with its own password.
- `POST /events` accepts an array of events `{event_id, user_id, type, page, ts, properties}`, rejects wrong ones with a clear error and answers before the write to the database.
- Events pile up in memory and are inserted in batches: by size or by time, whichever comes first.
- When the service stops, what has piled up is written; when the database is unavailable, the insert is repeated, and the queue is limited.
- A repeat of the same event does not change the reports.
- Reports: visitors and views by day, the ten most popular pages, the funnel "view → cart → order".
- The daily report reads a precomputed aggregate and not the raw events.
- Raw events are kept for 90 days, aggregates without a limit.
- The user of the service in the database has only the rights needed; query parameters are not concatenated with the SQL string.

### Extra

- Retention: the share of visitors who returned on the 1st, 7th and 30th day.
- Accepting events through Kafka instead of an in-memory queue.
- A dashboard in Grafana.
- Deleting all the data of a user on their request.

## Architecture

```mermaid
flowchart LR
    S[Site] -->|POST /events| A[API]
    A --> Q[In-memory queue]
    Q -->|batches| E[(events)]
    E -->|materialized view| D[(events_daily)]
    R[GET /reports] --> D
    R --> E
```

The in-memory queue is a deliberate trade-off: in a crash the events of the last seconds are lost. If this is unacceptable, a broker is put before the database ([Kafka](../../../kafka/overview.en.md)).

## Stages

1. Start the server and describe the table of events: types, `ORDER BY`, partitions. Write down which queries the chosen order has to speed up.
2. Write a generator: ten million events over 90 days with repeats.
3. Make accepting events with a check and inserting in batches.
4. Add a daily aggregate and a materialized view.
5. Write the reports and compare them with a reference computed from the raw events.
6. Decide how to remove repeats and prove that the aggregate does not count them twice.
7. Limit the retention period and the rights of the user.
8. Measure the rows read and the time for every report, before and after the improvements. Put the table into the README.

## Definition of done

- The tests pass; tests with the database are skipped if it is unavailable.
- The reports match the reference on data with repeats.
- The daily report reads hundreds of times fewer rows than a full scan of the events.
- After stopping the service under load all the confirmed batches are in place.
- The number of active parts of the table does not grow without limit under load.
- The `learn-*` containers are removed after the work.

## Hints

<details><summary>Stuck on the sorting order</summary>

Start from the reports and not from the events: by which columns do they filter? First the columns with few values that are in every filter, then the time. `event_id` at the beginning would make the index useless for the reports ([03 · MergeTree and the primary key](../../modules/03-mergetree-and-primary-key/overview.en.md)).

</details>

<details><summary>The error "too many parts" appeared</summary>

The inserts are too frequent or touch many partitions. Increase the batch and the interval, check that a partition is a month and not a day or a user ([05 · Inserting data](../../modules/05-inserting-data/overview.en.md)).

</details>

<details><summary>The aggregate counts repeats twice</summary>

A materialized view sees every inserted batch and knows nothing about the future merge. The options: remove repeats before the insert; keep in the aggregate a state of unique values, to which a repeat makes no difference; recompute the last days on a schedule ([06 · Materialized views](../../modules/06-materialized-views-and-projections/overview.en.md)).

</details>

<details><summary>How to count visitors of a week from a daily aggregate</summary>

Daily numbers must not be added: one person came on different days. Keep the state of the aggregate function and merge it when reading ([04 · Queries and aggregations](../../modules/04-queries-and-aggregations/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).
