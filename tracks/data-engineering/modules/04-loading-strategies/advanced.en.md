---
title: "Loading strategies: advanced"
lang: en
track: data-engineering
kind: module
doc: advanced
slug: 04-loading-strategies
part: 1
tags: [data-engineering, incremental-load, cdc, idempotency, backfill, upsert]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Loading strategies: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Log-based CDC

The tool reads the write-ahead log (PostgreSQL WAL, MySQL binlog) and emits `insert`, `update`, `delete` events. The source is not loaded with table queries.

> ⚠️ Check: running Debezium and the settings of particular DBMSs were not performed here.

## Order and duplicates

Events are delivered at least once. Apply by key only if the log position is newer than the stored one:

```sql
ON CONFLICT (id) DO UPDATE SET status = excluded.status, lsn = excluded.lsn
WHERE excluded.lsn > target.lsn
```

## Replication slots

In PostgreSQL a slot retains WAL until the consumer has read it; a stopped consumer fills the disk. Monitoring is mandatory.

## Deduplicating a batch

```sql
SELECT * FROM changes
QUALIFY row_number() OVER (PARTITION BY id ORDER BY updated_at DESC) = 1
```

## Best practices

- Store the watermark with the result, in one transaction.
- Reconcile counts and sums on a schedule.

## Common mistakes

- ❌ Two versions of one key in one upsert: the order is undefined.

## Related materials

- [Kafka](../../../kafka/overview.en.md)

## Sources

- [PostgreSQL: Replication slots](https://www.postgresql.org/docs/current/logicaldecoding-explanation.html)
- [Debezium: PostgreSQL connector](https://debezium.io/documentation/reference/stable/connectors/postgresql.html)
