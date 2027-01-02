---
title: "Joins and dictionaries"
lang: en
track: clickhouse
kind: module
doc: overview
slug: 07-joins-and-dictionaries
part: 2
levels: [1, 2, 3, 4]
tags: [clickhouse, joins, asof-join, dictionaries, denormalization, hash-join]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2027-01-02
---

# Joins and dictionaries

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

ClickHouse supports all the usual joins and a few of its own: `ANY`, `ASOF`, `SEMI`, `ANTI`. A join costs more here than in a row database with indexes, though: most often the whole right table is built into a hash table in memory. The module shows how to write a `JOIN` without surprises, how to choose an algorithm and what can replace a join: denormalization and **dictionaries**, reference data loaded into server memory.

## Key ideas

- Keeping the smaller table on the right pays off: the hash table is built from it.
- A row without a match gets default values, not `NULL` (`join_use_nulls = 0`).
- Filter and aggregate both sides before joining.
- `ASOF JOIN` finds the closest value in time.
- A dictionary replaces a join with a small reference table by the `dictGet` function.
- If every query needs the join, denormalizing at load time is often better.

## Minimal example

```sql
CREATE TABLE customers (id UInt32, name String) ENGINE = MergeTree ORDER BY id;
CREATE TABLE orders (id UInt32, customer_id UInt32, total UInt32) ENGINE = MergeTree ORDER BY id;

INSERT INTO customers VALUES (1, 'Ann'), (2, 'Bob');
INSERT INTO orders VALUES (10, 1, 5), (11, 1, 7), (12, 3, 9);

SELECT o.id, c.name, o.total
FROM orders AS o
LEFT JOIN customers AS c ON c.id = o.customer_id
ORDER BY o.id;
```

```text
┌─id─┬─name─┬─total─┐
│ 10 │ Ann  │     5 │
│ 11 │ Ann  │     7 │
│ 12 │      │     9 │
└────┴──────┴───────┘
```

## When to use and when not

- ✅ Enriching facts with a small reference table: a `JOIN` or a dictionary.
- ✅ A rate, price or configuration "as of the event": `ASOF JOIN`.
- ❌ A normalized schema of ten tables joined in every query.
- ❌ Joining two huge tables without a filter on a user-facing path.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | join kinds, default values, table order, a first dictionary |
| [2. Advanced](advanced.en.md) | `ASOF`, algorithms and memory, dictionary layouts, denormalization |
| [3. Expert](expert.en.md) | internals, reference, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn clickhouse 07-joins-and-dictionaries level 5` |
| 6. Tests | not generated yet — `/learn clickhouse 07-joins-and-dictionaries level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [queries and aggregations](../04-queries-and-aggregations/overview.en.md)
- Next: [08 · Changing data and MergeTree engines](../08-updates-deletes-and-engines/overview.en.md)
- [Joins and subqueries in PostgreSQL](../../../postgresql/modules/04-joins-and-subqueries/overview.en.md)
- [Hash tables](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.en.md), the basis of a hash join
- [Recipe: product analytics in ClickHouse](../../recipes/product-analytics/overview.en.md)
