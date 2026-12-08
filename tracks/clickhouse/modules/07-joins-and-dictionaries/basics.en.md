---
title: "Joins and dictionaries: basics"
lang: en
track: clickhouse
kind: module
doc: basics
slug: 07-joins-and-dictionaries
part: 2
tags: [clickhouse, joins, asof-join, dictionaries, denormalization, hash-join]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Joins and dictionaries: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [queries](../04-queries-and-aggregations/basics.en.md), `JOIN` in any SQL database · **Time:** ~1 h

## INNER and LEFT

The syntax is familiar. `INNER JOIN` keeps matched pairs only, `LEFT JOIN` keeps every row of the left table.

```sql
CREATE TABLE customers (id UInt32, name String) ENGINE = MergeTree ORDER BY id;
CREATE TABLE orders (id UInt32, customer_id UInt32, total UInt32) ENGINE = MergeTree ORDER BY id;

INSERT INTO customers VALUES (1, 'Ann'), (2, 'Bob');
INSERT INTO orders VALUES (10, 1, 5), (11, 1, 7), (12, 3, 9);

SELECT o.id, c.name
FROM orders AS o
INNER JOIN customers AS c ON c.id = o.customer_id
ORDER BY o.id;
```

```text
┌─id─┬─name─┐
│ 10 │ Ann  │
│ 11 │ Ann  │
└────┴──────┘
```

## Empty values instead of NULL

The main difference from standard SQL: the columns of a row without a match are filled with **the default value of the type**: an empty string, zero. The `join_use_nulls = 1` setting restores the standard behavior.

```sql
SELECT o.id, c.name, c.id AS customer
FROM orders AS o
LEFT JOIN customers AS c ON c.id = o.customer_id
ORDER BY o.id;

SELECT o.id, c.name, c.id AS customer
FROM orders AS o
LEFT JOIN customers AS c ON c.id = o.customer_id
ORDER BY o.id
SETTINGS join_use_nulls = 1;
```

```text
┌─id─┬─name─┬─customer─┐
│ 10 │ Ann  │        1 │
│ 11 │ Ann  │        1 │
│ 12 │      │        0 │
└────┴──────┴──────────┘
┌─id─┬─name─┬─customer─┐
│ 10 │ Ann  │        1 │
│ 11 │ Ann  │        1 │
│ 12 │ ᴺᵁᴸᴸ │     ᴺᵁᴸᴸ │
└────┴──────┴──────────┘
```

## ANY, SEMI, ANTI

The qualifier before `JOIN` is called strictness. The default is `ALL`: every match. `ANY` takes at most one right row per left row. `SEMI` keeps rows that have a match, `ANTI` rows that do not.

```sql
SELECT c.name FROM customers AS c
LEFT SEMI JOIN orders AS o ON o.customer_id = c.id;

SELECT c.name FROM customers AS c
LEFT ANTI JOIN orders AS o ON o.customer_id = c.id;
```

```text
┌─name─┐
│ Ann  │
└──────┘
┌─name─┐
│ Bob  │
└──────┘
```

Ann has two orders, yet `SEMI` returns Ann once.

## A first dictionary

A **dictionary** is a "key → attributes" reference that the server keeps in memory. Instead of a join you call the `dictGet` function.

```sql
CREATE DICTIONARY customer_dict
(
    id   UInt64,
    name String DEFAULT 'unknown'
)
PRIMARY KEY id
SOURCE(CLICKHOUSE(TABLE 'customers'))
LAYOUT(HASHED())
LIFETIME(MIN 60 MAX 120);

SELECT id, dictGet('customer_dict', 'name', customer_id) AS name, total
FROM orders
ORDER BY id;
```

```text
┌─id─┬─name────┬─total─┐
│ 10 │ Ann     │     5 │
│ 11 │ Ann     │     7 │
│ 12 │ unknown │     9 │
└────┴─────────┴───────┘
```

`LIFETIME` sets how often the source is reread: a random moment between 60 and 120 seconds. A missing key returns the `DEFAULT` of the attribute.

## Beginner mistakes

- Testing for a missing match with `IS NULL` while `join_use_nulls = 0`: the condition is never true.
- Joining with a non-unique reference table and getting duplicated rows and sums.
- Putting the big table on the right and running out of memory.
- Assuming a dictionary sees source changes at once.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Data types and NULL](../02-data-types-and-schema/basics.en.md)

## Sources

- [ClickHouse: JOIN clause](https://clickhouse.com/docs/sql-reference/statements/select/join)
- [ClickHouse: CREATE DICTIONARY](https://clickhouse.com/docs/sql-reference/statements/create/dictionary)
