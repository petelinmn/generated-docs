---
title: "ClickHouse basics: expert"
lang: en
track: clickhouse
kind: module
doc: expert
slug: 01-clickhouse-basics
part: 1
tags: [clickhouse, olap, columnar-storage, sql, async-insert, aggregations]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# ClickHouse basics: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Inserted rows are sorted by the key, split into columns, compressed in blocks and written as an immutable part. Background merges combine parts into larger ones. A query reads row ranges in parallel, processes them in blocks (up to 65,409 rows by default) with vectorized operations and merges the partial aggregates of the threads.

A filter first reads only the condition columns and the others just for the matching blocks (the `PREWHERE` optimization, on by default).

## Reference

### Interfaces

| Interface | Default port | Used for |
|---|---|---|
| Native protocol | 9000 | `clickhouse-client`, some drivers |
| HTTP | 8123 | applications, `curl`, `clickhouse-connect` |
| `clickhouse-local` | — | SQL over files without a server |

### Main statements

| Statement | Purpose |
|---|---|
| `CREATE TABLE … ENGINE = … ORDER BY …` | a table |
| `CREATE OR REPLACE TABLE` | replace a table atomically |
| `INSERT INTO … VALUES / SELECT / FORMAT` | insert |
| `SELECT … FINAL`, `SAMPLE`, `PREWHERE`, `LIMIT BY` | `SELECT` extensions |
| `ALTER TABLE … UPDATE / DELETE` | a mutation: rewrites parts in the background |
| `DELETE FROM` | lightweight delete |
| `TRUNCATE`, `DROP` | empty and remove |
| `SHOW CREATE TABLE`, `DESCRIBE` | inspect the schema |
| `EXPLAIN` | query plan |

### System tables

| Table | What it shows |
|---|---|
| `system.tables`, `system.columns` | schema and sizes |
| `system.parts` | table parts |
| `system.merges`, `system.mutations` | running merges and mutations |
| `system.processes` | running queries |
| `system.query_log` | query history |
| `system.settings` | session settings |

## Gotchas

### A number is silently wrapped

```sql
CREATE TABLE small (x UInt8) ENGINE = MergeTree ORDER BY x;
INSERT INTO small VALUES (256), (-1), (300);
SELECT x FROM small ORDER BY x;
```

```text
┌───x─┐
│   0 │
│  44 │
│ 255 │
└─────┘
```

Out-of-range values raise no error: they are taken modulo 256. Choose a type with headroom and validate input in the application or with a `CONSTRAINT … CHECK` on a wider column.

### The primary key is not unique

```sql
CREATE TABLE users (id UInt32, name String) ENGINE = MergeTree PRIMARY KEY id;
INSERT INTO users VALUES (1, 'Ann');
INSERT INTO users VALUES (1, 'Bob');
SELECT id, name FROM users ORDER BY name;
```

```text
┌─id─┬─name─┐
│  1 │ Ann  │
│  1 │ Bob  │
└────┴──────┘
```

Both rows stay. Replacing versions is the job of the `ReplacingMergeTree` engine or of the application.

### Aggregates over an empty set

```sql
SELECT count() AS count, sum(number) AS sum, min(number) AS min,
       max(number) AS max, avg(number) AS avg, minOrNull(number) AS min_or_null
FROM numbers(10)
WHERE number > 100;
```

```text
┌─count─┬─sum─┬─min─┬─max─┬─avg─┬─min_or_null─┐
│     0 │   0 │   0 │   0 │ nan │        ᴺᵁᴸᴸ │
└───────┴─────┴─────┴─────┴─────┴─────────────┘
```

In standard SQL `min` over an empty set is `NULL`. Here it is the type default (`0`), and `avg` gives `nan`. When emptiness must be distinguishable, use the `OrNull` suffix.

### An alias shadows a column

```sql
CREATE TABLE prices (item String, price UInt32) ENGINE = MergeTree ORDER BY item;
INSERT INTO prices VALUES ('pen', 2), ('bag', 40), ('hat', 15);

SELECT item, price * 100 AS price
FROM prices
WHERE price > 1000
ORDER BY price;
```

```text
┌─item─┬─price─┐
│ hat  │  1500 │
│ bag  │  4000 │
└──────┴───────┘
```

`price` in `WHERE` is already the alias (the price in cents), not the column: that is how names are resolved by default. Give a computed value a different name.

### Division by zero is not an error

```sql
SELECT 1 / 0 AS division, -1 / 0 AS negative, 0 / 0 AS undefined;
```

```text
┌─division─┬─negative─┬─undefined─┐
│      inf │     -inf │       nan │
└──────────┴──────────┴───────────┘
```

Ordinary division is done in `Float64` and follows IEEE 754 ([data representation](../../../computer-architecture/modules/01-data-representation/overview.en.md)). Protect yourself with `if` or `nullIf` in the denominator.

## Trade-offs and alternatives

- Columnar storage speeds up aggregations at the price of expensive point reads and changes.
- Asynchronous inserts make life easier for clients but add response latency while the buffer fills.
- If you need text search with relevance, that is [OpenSearch](../../../opensearch/overview.en.md); if transactions, [PostgreSQL](../../../postgresql/overview.en.md).
- For small volumes an ordinary relational database is simpler than one more system.

## Interview questions

**1. Why is a columnar database faster for reports?**

<details><summary>Answer</summary>

Only the needed columns are read, similar data compresses well, and processing is block-wise and parallel.

</details>

**2. What is a table engine?**

<details><summary>Answer</summary>

It defines how data is stored and read: support for indexes, merges, replication. The main family is `MergeTree`.

</details>

**3. Does the primary key guarantee uniqueness?**

<details><summary>Answer</summary>

No. It sets the row order and a sparse index for skipping unneeded ranges.

</details>

**4. Why are small inserts bad?**

<details><summary>Answer</summary>

Each batch creates a part; merges fall behind, queries read many parts, and past the thresholds inserts are first slowed down and then rejected.

</details>

**5. What do asynchronous inserts do?**

<details><summary>Answer</summary>

The server buffers small inserts and writes them as one part. On by default since 26.3; `wait_for_async_insert = 1` keeps the acknowledgement after the write.

</details>

**6. What does `min` over an empty selection return?**

<details><summary>Answer</summary>

The type default, not `NULL`; use `minOrNull` for `NULL`.

</details>

**7. How does `uniqExact` differ from `uniq`?**

<details><summary>Answer</summary>

`uniqExact` is exact and needs memory proportional to the number of distinct values; `uniq` is approximate with bounded memory.

</details>

**8. What is a mutation?**

<details><summary>Answer</summary>

`ALTER TABLE … UPDATE` or `DELETE`: an asynchronous rewrite of the affected parts. It is a heavy operation, not an ordinary row change.

</details>

**9. Is row order guaranteed without `ORDER BY`?**

<details><summary>Answer</summary>

No: parts are read by several threads.

</details>

**10. How do you see how much space a column takes?**

<details><summary>Answer</summary>

In `system.columns`: `data_compressed_bytes` and `data_uncompressed_bytes`.

</details>

## Cheat sheet

| I want | Command |
|---|---|
| Console | `docker exec -it clickhouse clickhouse-client` |
| Table schema | `SHOW CREATE TABLE t` |
| Sizes | `system.columns`, `system.parts` |
| Test rows | `numbers(n)` |
| Conditional count | `countIf(cond)` |
| Output format | `… FORMAT JSONEachRow` |
| Parameter | `{name:Type}` |

## Related materials

- [Sorting](../../../algorithms/modules/05-sorting/overview.en.md), the basis of merges
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [ClickHouse: What is ClickHouse?](https://clickhouse.com/docs/intro)
- [ClickHouse: SELECT](https://clickhouse.com/docs/sql-reference/statements/select)
- [ClickHouse: CREATE TABLE](https://clickhouse.com/docs/sql-reference/statements/create/table)
- [ClickHouse: Asynchronous inserts](https://clickhouse.com/docs/optimize/asynchronous-inserts)
- [ClickHouse: HTTP interface](https://clickhouse.com/docs/interfaces/http)
