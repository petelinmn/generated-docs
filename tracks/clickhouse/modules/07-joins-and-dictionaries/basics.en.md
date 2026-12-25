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
updated: 2026-12-24
---

# Joins and dictionaries: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [queries](../04-queries-and-aggregations/basics.en.md), `JOIN` in any SQL database · **Time:** ~1 h

## What this module is about

The queries of [module 04](../04-queries-and-aggregations/basics.en.md) read one table. Now data from several tables is combined. By the end of the module the reader can:

- write `INNER`, `LEFT`, `SEMI`, `ANTI` joins and know how they differ from familiar SQL;
- avoid row multiplication on a non-unique reference table;
- replace a `JOIN` with a reference table by a dictionary and a `dictGet` call.

## The model: the right table is loaded into memory

A **join** (`JOIN`) finds rows of the right table for rows of the left one by a condition. In ClickHouse by default the right table is read entirely and turned into a hash table in memory, then the left table is streamed through it. The analogy is a phone book: the right part is first sorted on your desk and then names from the list are looked up in it. A **dictionary** is such a “key → attributes” reference that the server keeps in memory permanently and refreshes on a schedule; the function `dictGet` is called instead of a join. The strictness (`ANY`, `SEMI`, `ANTI`) sets how many matches are returned.

```mermaid
flowchart LR
  R["right table (small)"] --> H["hash table in memory"]
  L["left table (big): streamed"] --> J["JOIN"]
  H --> J
  D["dictionary users_dict"] -.->|"dictGet instead of JOIN"| L
```

## Preparation

A ClickHouse 26.8 server and `clickhouse-client` from the [track overview](../../overview.en.md) are needed. The examples run in a separate database; the blocks of one document go in order and use tables created earlier.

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

## A scenario: joining a table of users

A million page views `views` must be split by the countries of the users in `users` (50,000 rows). A `JOIN`, a `dictGet` dictionary and the case where the reference table contains duplicates (`users_dup`) are compared.

```sql
CREATE TABLE users (id UInt32, country LowCardinality(String)) ENGINE = MergeTree ORDER BY id;

CREATE TABLE users_dup (id UInt32, country LowCardinality(String)) ENGINE = MergeTree ORDER BY id;

CREATE TABLE views (user_id UInt32, ms UInt32) ENGINE = MergeTree ORDER BY user_id;

INSERT INTO users SELECT number, ['DE', 'FR', 'PL', 'ES', 'IT'][number % 5 + 1] FROM numbers(50000);

INSERT INTO users_dup SELECT number % 50000, ['DE', 'FR', 'PL', 'ES', 'IT'][number % 5 + 1] FROM numbers(100000);

INSERT INTO views SELECT cityHash64(number) % 50000, 100 FROM numbers(1000000);

SELECT count() AS views, sum(ms) AS total_ms FROM views;

SELECT u.country, count() AS views
FROM views AS v
INNER JOIN users AS u ON u.id = v.user_id
GROUP BY u.country
ORDER BY u.country;

SELECT count() AS views_after_join_with_duplicates
FROM views AS v
INNER JOIN users_dup AS u ON u.id = v.user_id;

SELECT count() AS views_after_any_left_join
FROM views AS v
ANY LEFT JOIN users_dup AS u ON u.id = v.user_id;

CREATE DICTIONARY users_dict
(
    id      UInt64,
    country String DEFAULT 'unknown'
)
PRIMARY KEY id
SOURCE(CLICKHOUSE(TABLE 'users' DB 'learn07'))
LAYOUT(FLAT())
LIFETIME(MIN 60 MAX 120);

SELECT dictGet('users_dict', 'country', toUInt64(user_id)) AS country, count() AS views
FROM views
GROUP BY country
ORDER BY country;

SELECT name, status, element_count, formatReadableSize(bytes_allocated) AS memory
FROM system.dictionaries
WHERE database = 'learn07';
```

```text
CREATE TABLE users (id UInt32, country LowCardinality(String)) ENGINE = MergeTree ORDER BY id;

CREATE TABLE users_dup (id UInt32, country LowCardinality(String)) ENGINE = MergeTree ORDER BY id;

CREATE TABLE views (user_id UInt32, ms UInt32) ENGINE = MergeTree ORDER BY user_id;

INSERT INTO users SELECT number, ['DE', 'FR', 'PL', 'ES', 'IT'][number % 5 + 1] FROM numbers(50000);

INSERT INTO users_dup SELECT number % 50000, ['DE', 'FR', 'PL', 'ES', 'IT'][number % 5 + 1] FROM numbers(100000);

INSERT INTO views SELECT cityHash64(number) % 50000, 100 FROM numbers(1000000);

SELECT count() AS views, sum(ms) AS total_ms FROM views;
   ┌───views─┬──total_ms─┐
1. │ 1000000 │ 100000000 │ -- 100.00 million
   └─────────┴───────────┘

SELECT u.country, count() AS views
FROM views AS v
INNER JOIN users AS u ON u.id = v.user_id
GROUP BY u.country
ORDER BY u.country;
   ┌─country─┬──views─┐
1. │ DE      │ 200269 │
2. │ ES      │ 200467 │
3. │ FR      │ 200032 │
4. │ IT      │ 199457 │
5. │ PL      │ 199775 │
   └─────────┴────────┘

SELECT count() AS views_after_join_with_duplicates
FROM views AS v
INNER JOIN users_dup AS u ON u.id = v.user_id;
   ┌─views_after_join_with_duplicates─┐
1. │                          2000000 │ -- 2.00 million
   └──────────────────────────────────┘

SELECT count() AS views_after_any_left_join
FROM views AS v
ANY LEFT JOIN users_dup AS u ON u.id = v.user_id;
   ┌─views_after_any_left_join─┐
1. │                   1000000 │
   └───────────────────────────┘

CREATE DICTIONARY users_dict
(
    id      UInt64,
    country String DEFAULT 'unknown'
)
PRIMARY KEY id
SOURCE(CLICKHOUSE(TABLE 'users' DB 'learn07'))
LAYOUT(FLAT())
LIFETIME(MIN 60 MAX 120);

SELECT dictGet('users_dict', 'country', toUInt64(user_id)) AS country, count() AS views
FROM views
GROUP BY country
ORDER BY country;
   ┌─country─┬──views─┐
1. │ DE      │ 200269 │
2. │ ES      │ 200467 │
3. │ FR      │ 200032 │
4. │ IT      │ 199457 │
5. │ PL      │ 199775 │
   └─────────┴────────┘

SELECT name, status, element_count, formatReadableSize(bytes_allocated) AS memory
FROM system.dictionaries
WHERE database = 'learn07';
   ┌─name───────┬─status─┬─element_count─┬─memory───┐
1. │ users_dict │ LOADED │         50000 │ 1.12 MiB │
   └────────────┴────────┴───────────────┴──────────┘
```

### Walkthrough

- `INNER JOIN` with the table `users` and `dictGet` over the dictionary `users_dict` gave identical numbers by country: about 200 thousand views each. The dictionary keeps 50,000 elements in memory (`system.dictionaries`: status `LOADED`, about 1 MiB) and the query does not build a hash table of the right side at every run.
- In `users_dup` every `id` occurs twice so `JOIN` returned 2,000,000 rows instead of a million: every view multiplied by two reference rows and sums and counts doubled.
- `ANY LEFT JOIN` takes at most one row on the right and returns 1,000,000 rows. A reference table must be unique by key otherwise `ANY` has to be chosen explicitly.
- The right table is loaded into memory entirely: so the smaller table or a dictionary goes on the right.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| add a name or country from a small reference | `dictGet` over a dictionary | a `JOIN` in every query |
| join two big tables | `JOIN` with the smaller table on the right | a big one on the right: memory runs out |
| find rows with or without a match | `SEMI`/`ANTI` | `IN` or `NOT IN` work too |
| a reference with duplicate keys | `ANY LEFT JOIN` | an ordinary `JOIN`: it multiplies rows |
| attributes are needed in queries often | denormalise into the table at insert | a `JOIN` in a hot query |

Comparison with analogues: In [PostgreSQL](../../../postgresql/overview.en.md) the planner chooses the join method itself (nested loops, hash, merge) and joins are the main tool; in ClickHouse queries are usually built on a wide table and references are replaced by dictionaries. A join without a match returns default values and not `NULL` while `join_use_nulls = 0`. The alternative to `JOIN` is denormalisation: store the user's country right in the events table as documents are embedded in [MongoDB](../../../mongodb/overview.en.md).

## Try it yourself

1. What does `LEFT JOIN` return for a row without a match when `join_use_nulls = 0`?
2. Why did the `JOIN` with `users_dup` give 2,000,000 rows?
3. Which table is put on the right?

<details>
<summary>Answers</summary>

1. Type defaults: an empty string or 0 and not `NULL` (section “Empty values instead of NULL”).
2. Every `id` in `users_dup` occurs twice and every left row matched two right ones (scenario).
3. The smaller one: the right table is loaded into memory entirely (scenario).

</details>

## Summary

- The right table of a `JOIN` is loaded into memory: put the smaller one on the right.
- A join without a match gives default values until `join_use_nulls` is enabled.
- `ANY`, `SEMI`, `ANTI` set the strictness and guard against row multiplication.
- A dictionary with `dictGet` replaces a `JOIN` with a reference.
- A dictionary refreshes by `LIFETIME` and not instantly.

**Next:** how to change and delete data in tables where parts are immutable is in [module 08](../08-updates-deletes-and-engines/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Data types and NULL](../02-data-types-and-schema/basics.en.md)

## Sources

- [ClickHouse: JOIN clause](https://clickhouse.com/docs/sql-reference/statements/select/join)
- [ClickHouse: CREATE DICTIONARY](https://clickhouse.com/docs/sql-reference/statements/create/dictionary)
