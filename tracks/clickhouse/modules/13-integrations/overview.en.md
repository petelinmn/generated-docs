---
title: "Integrations"
lang: en
track: clickhouse
kind: module
doc: overview
slug: 13-integrations
part: 3
levels: [1, 2, 3, 4]
tags: [clickhouse, kafka, postgresql, s3, table-functions, named-collections, ingestion]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14; Kafka 4.3.1; PostgreSQL 17"
status: draft
updated: 2027-01-02
---

# Integrations

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

ClickHouse is rarely the only store: orders live in PostgreSQL, events travel through Kafka, archives sit in S3 object storage. The module covers three ways to work with external data: **table functions** (read in place with one query), **integration table engines** (a permanent "link" to the source) and **ingestion pipelines** (the Kafka or S3Queue engine plus a materialized view move data into `MergeTree`). The examples expect the lab stand: `python labs/lab.py up clickhouse 13` starts ClickHouse, PostgreSQL, Kafka and S3-compatible storage in one Docker network, which is why the queries use the names `learn-postgres`, `learn-kafka` and `learn-s3`. The keys and passwords are for learning only.

## Key ideas

- A table function reads a source where it is, without loading it.
- The `Kafka` and `S3Queue` engines are consumers, not storage: a materialized view takes the data out of them.
- Delivery from Kafka allows repeats: the target table must tolerate them.
- Only some conditions are sent to PostgreSQL; aggregation and joins run in ClickHouse.
- Addresses and secrets go into named collections.
- For repeated reads it is better to bring the data in.

## Minimal example

```sql
SELECT city, count() AS customers
FROM postgresql('learn-postgres:5432', 'learn', 'ch_customers', 'postgres', 'learn')
GROUP BY city
ORDER BY city NULLS LAST;
```

```text
┌─city─┬─customers─┐
│ Oslo │         1 │
│ Rome │         1 │
│ ᴺᵁᴸᴸ │         1 │
└──────┴───────────┘
```

## When to use and when not

- ✅ A one-off export, reconciliation or migration: a table function.
- ✅ A constant stream of events or files: a pipeline with a view.
- ❌ A dashboard whose every query reads PostgreSQL over the network.
- ❌ The Kafka engine as a place to "look at" the data.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | table functions, reading S3 and PostgreSQL, a first Kafka pipeline |
| [2. Advanced](advanced.en.md) | what is sent to PostgreSQL, dictionaries and named collections, Kafka errors, S3Queue |
| [3. Expert](expert.en.md) | internals, reference, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn clickhouse 13-integrations level 5` |
| 6. Tests | not generated yet — `/learn clickhouse 13-integrations level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [materialized views](../06-materialized-views-and-projections/overview.en.md), [inserting data](../05-inserting-data/overview.en.md)
- Next: [the track roadmap](../../overview.en.md)
- [Kafka basics](../../../kafka/modules/01-kafka-basics/overview.en.md)
- [PostgreSQL basics](../../../postgresql/modules/01-postgresql-basics/overview.en.md)
- [clickhouse-client — the ClickHouse command-line client](../../tools/clickhouse-client/overview.en.md)
- [ClickHouse.Driver — the .NET ClickHouse client](../../libraries/clickhouse-driver-dotnet/overview.en.md)
- [clickhouse-connect — the Python ClickHouse client](../../libraries/clickhouse-connect/overview.en.md)
