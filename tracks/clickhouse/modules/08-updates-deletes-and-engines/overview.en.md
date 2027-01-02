---
title: "Changing data and MergeTree engines"
lang: en
track: clickhouse
kind: module
doc: overview
slug: 08-updates-deletes-and-engines
part: 2
levels: [1, 2, 3, 4]
tags: [clickhouse, mutations, lightweight-delete, replacingmergetree, collapsingmergetree, final]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2027-01-02
---

# Changing data and MergeTree engines

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

MergeTree parts are immutable, so "change one row" means something different in ClickHouse than in PostgreSQL. There are three ways: a **mutation** rewrites parts, **lightweight** `DELETE` and `UPDATE` mark rows or add patches, and **combining engines** change nothing at all: a new version of the row is inserted and the extra ones disappear on merge. The module explains what to choose and why you need `FINAL` or aggregation until a merge happens.

## Key ideas

- `ALTER TABLE … UPDATE/DELETE` is an asynchronous heavy operation that rewrites parts.
- `DELETE FROM` hides rows at once, while space is freed later.
- `ReplacingMergeTree` keeps the latest version of rows with the same sorting key.
- Merges happen whenever they like: until then the table holds every version.
- `FINAL` gives the combined result at query time at the cost of speed.
- The cheapest delete is `DROP PARTITION`.

## Minimal example

```sql
CREATE TABLE profiles (id UInt32, city String, updated UInt32)
ENGINE = ReplacingMergeTree(updated) ORDER BY id;

INSERT INTO profiles VALUES (1, 'Oslo', 1);
INSERT INTO profiles VALUES (1, 'Rome', 2);

SELECT * FROM profiles ORDER BY updated;
SELECT * FROM profiles FINAL;
```

```text
┌─id─┬─city─┬─updated─┐
│  1 │ Oslo │       1 │
│  1 │ Rome │       2 │
└────┴──────┴─────────┘
┌─id─┬─city─┬─updated─┐
│  1 │ Rome │       2 │
└────┴──────┴─────────┘
```

## When to use and when not

- ✅ A change stream from an OLTP database: `ReplacingMergeTree` with a version.
- ✅ A rare targeted deletion on a user request: `DELETE FROM`.
- ❌ Updating a counter in a row on every event.
- ❌ Frequent mutations as part of normal application work.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | mutations, `DELETE FROM`, `ReplacingMergeTree` and `FINAL` |
| [2. Advanced](advanced.en.md) | tracking mutations, patch-part `UPDATE`, the delete flag, collapsing engines |
| [3. Expert](expert.en.md) | internals, reference, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn clickhouse 08-updates-deletes-and-engines level 5` |
| 6. Tests | not generated yet — `/learn clickhouse 08-updates-deletes-and-engines level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [MergeTree and the primary key](../03-mergetree-and-primary-key/overview.en.md)
- Next: [09 · Partitions, TTL and storage](../09-partitioning-ttl-and-storage/overview.en.md)
- [Transactions and MVCC in PostgreSQL](../../../postgresql/modules/06-transactions/overview.en.md), a different model of changing rows
- [Topics and retention in Kafka](../../../kafka/modules/04-topics-and-retention/overview.en.md): compaction also keeps the latest value of a key
