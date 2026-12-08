---
title: "Joins and dictionaries: expert"
lang: en
track: clickhouse
kind: module
doc: expert
slug: 07-joins-and-dictionaries
part: 2
tags: [clickhouse, joins, asof-join, dictionaries, denormalization, hash-join]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Joins and dictionaries: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A hash join runs in two phases. First the right side is read and a hash table is built on the key (`FillRightFirst` in the plan), then the left side is streamed and probed against it. So memory is determined by the right side while the left one can be arbitrarily large.

Recent versions optimize joins themselves: swap sides by size estimates, push filters down and build a **runtime filter** from the right-side keys to drop left rows earlier (`enable_join_runtime_filters = 1`).

```sql
CREATE TABLE big (k UInt64) ENGINE = MergeTree ORDER BY k;
CREATE TABLE small (k UInt64) ENGINE = MergeTree ORDER BY k;
INSERT INTO big SELECT number FROM numbers(1000000);
INSERT INTO small SELECT number * 100000 FROM numbers(10);

SELECT * FROM (EXPLAIN SELECT count() FROM big INNER JOIN small USING (k))
FORMAT TSVRaw;
```

```text
Output: count()

Aggregating
│  Keys:
│  Aggregates: count()
│  Skip merging: 0
└──Join (JOIN FillRightFirst)
   │  big[1000000] ⋈ small[10]
   │  Type: inner | Strictness: all | Algorithm: SpillingHashJoin(HashJoin)
   │  Result rows: 9
   │  Join conditions: k = k
   │  Output:
   │    Left:  __join_result_dummy
   │    Right: Empty
   ├──Filter
   │  │  Filter column: RF1(k, k from learn.small)
   │  └──ReadFromMergeTree (learn.big)
   │        Read type: Default
   │        Parts: 1 | Granules: 122
   │        Output: k
   └──BuildRuntimeFilter (Build runtime join filter on k)
      │  Filter id: RF1
      │  Source table: learn.small
      └──ReadFromMergeTree (learn.small)
            Read type: Default
            Parts: 1 | Granules: 1
            Output: k
```

A dictionary is a server object: it is loaded once per node and shared by all queries. By default loading is lazy: at first use. In a cluster every replica has its own dictionary and refreshes at different moments, so replicas may answer differently for a while.

In a distributed query a plain `JOIN` runs on every shard against the local right table; `GLOBAL JOIN` computes the right side once on the initiating node and sends it to the shards. More in the module on replication and sharding.

## Reference

### Kinds and strictness

| Construct | Result |
|---|---|
| `INNER`, `LEFT`, `RIGHT`, `FULL` | the standard kinds |
| `CROSS` | Cartesian product |
| `ALL` (default) | every match |
| `ANY` | at most one match |
| `LEFT/RIGHT SEMI` | rows that have a match |
| `LEFT/RIGHT ANTI` | rows without a match |
| `ASOF` | the closest by an inequality |
| `PASTE` | glue rows by position |
| `GLOBAL …` | the right side is sent to the shards |

### Settings

| Setting | Default in 26.8 | Meaning |
|---|---|---|
| `join_algorithm` | `direct,parallel_hash,hash,ie_join` | allowed algorithms |
| `join_use_nulls` | 0 | `NULL` instead of default values |
| `join_default_strictness` | `ALL` | strictness when not stated |
| `join_any_take_last_row` | 0 | which row a `Join` table takes with `ANY` |
| `max_rows_in_join`, `max_bytes_in_join` | 0 (no limit) | limits of the right side |
| `max_bytes_ratio_before_external_join` | 0.5 | memory share after which spilling to disk is possible |
| `query_plan_join_swap_table` | `auto` | whether to swap the sides |
| `enable_join_runtime_filters` | 1 | runtime filters |

### Dictionary functions

| Function | What it does |
|---|---|
| `dictGet(dictionary, attribute, key)` | the value or the `DEFAULT` |
| `dictGetOrDefault(…, value)` | your own value for a missing key |
| `dictGetOrNull(…)` | `NULL` for a missing key |
| `dictHas(dictionary, key)` | whether the key exists |
| `dictGetHierarchy`, `dictIsIn` | walking a hierarchy |
| `SELECT * FROM dictionary` | read the contents |
| `SYSTEM RELOAD DICTIONARY name` | reread the source |

### Direct join and period values

If the right side is a dictionary and the join is `LEFT ANY` on its key, the `direct` algorithm is chosen:

```sql
CREATE TABLE users (id UInt64, name String) ENGINE = MergeTree ORDER BY id;
INSERT INTO users VALUES (1, 'Ann');
CREATE DICTIONARY user_dict (id UInt64, name String)
PRIMARY KEY id SOURCE(CLICKHOUSE(TABLE 'users')) LAYOUT(HASHED()) LIFETIME(0);
CREATE TABLE visits (user_id UInt64) ENGINE = MergeTree ORDER BY user_id;
INSERT INTO visits VALUES (1);

SELECT * FROM (
    EXPLAIN SELECT d.name FROM visits AS v LEFT ANY JOIN user_dict AS d ON d.id = v.user_id
) WHERE explain LIKE '%Algorithm%';

CREATE TABLE price_history (item String, from_date Date, to_date Date, price UInt32)
ENGINE = MergeTree ORDER BY (item, from_date);
INSERT INTO price_history VALUES
    ('tea', '2026-01-01', '2026-06-30', 100), ('tea', '2026-07-01', '2026-12-31', 120);

CREATE DICTIONARY price_dict (item String, from_date Date, to_date Date, price UInt32)
PRIMARY KEY item
SOURCE(CLICKHOUSE(TABLE 'price_history'))
LAYOUT(COMPLEX_KEY_RANGE_HASHED())
RANGE(MIN from_date MAX to_date)
LIFETIME(0);

SELECT dictGet('price_dict', 'price', 'tea', toDate('2026-03-01')) AS march,
       dictGet('price_dict', 'price', 'tea', toDate('2026-12-08')) AS december;
```

```text
┌─explain──────────────────────────┐
│ │  Algorithm: DirectKeyValueJoin │
└──────────────────────────────────┘
┌─march─┬─december─┐
│   100 │      120 │
└───────┴──────────┘
```

## Gotchas

### A non-unique reference multiplies sums

```sql
CREATE TABLE o (customer UInt8, total UInt32) ENGINE = MergeTree ORDER BY customer;
CREATE TABLE c (id UInt8, name String) ENGINE = MergeTree ORDER BY id;
INSERT INTO o VALUES (1, 100);
INSERT INTO c VALUES (1, 'Ann'), (1, 'Anna');

SELECT sum(o.total) AS all_join FROM o INNER JOIN c ON c.id = o.customer;
SELECT sum(o.total) AS any_join FROM o LEFT ANY JOIN c ON c.id = o.customer;
```

```text
┌─all_join─┐
│      200 │
└──────────┘
┌─any_join─┐
│      100 │
└──────────┘
```

Nothing in ClickHouse guarantees key uniqueness: `ORDER BY` is not a constraint. `ANY` removes the multiplication, but which row is taken is not under your control.

### NULL does not equal NULL

```sql
SELECT a.x, b.y
FROM (SELECT arrayJoin([1, NULL]) AS k, 'left' AS x) AS a
INNER JOIN (SELECT arrayJoin([1, NULL]) AS k, 'right' AS y) AS b ON a.k = b.k;
```

```text
┌─x────┬─y─────┐
│ left │ right │
└──────┴───────┘
```

Only the `1 = 1` pair is found. To make `NULL` match `NULL`, write `IS NOT DISTINCT FROM`.

### `IS NULL` does not find the missing

```sql
SELECT count() AS found
FROM o LEFT JOIN (SELECT toUInt8(9) AS id, 'x' AS name) AS r ON r.id = o.customer
WHERE r.name IS NULL;

SELECT count() AS found
FROM o LEFT ANTI JOIN (SELECT toUInt8(9) AS id) AS r ON r.id = o.customer;
```

```text
┌─found─┐
│     0 │
└───────┘
┌─found─┐
│     1 │
└───────┘
```

The standard SQL idiom silently returns no rows. Use `ANTI JOIN`, `NOT IN` or `join_use_nulls = 1`.

### Duplicate keys in a dictionary source raise no error

```sql
CREATE DICTIONARY c_dict (id UInt64, name String)
PRIMARY KEY id SOURCE(CLICKHOUSE(TABLE 'c')) LAYOUT(HASHED()) LIFETIME(0);

SELECT count() AS keys FROM c_dict;
```

```text
┌─keys─┐
│    1 │
└──────┘
```

The source has two rows with key 1, the dictionary has one. Which one survives must not be part of your logic: make the choice explicit in `SOURCE(CLICKHOUSE(QUERY '…'))`, for example with `argMax`.

## Trade-offs and alternatives

- A hash join is fast and memory-hungry; sort-merge and `grace_hash` are slower but survive large volumes.
- A dictionary gives the fastest lookup at the cost of permanent memory and lag.
- Denormalization speeds up reads and complicates corrections.
- A table with the `Join` engine keeps a ready hash table but fixes the join kind and strictness.

## Interview questions

**1. Which table goes on the right and why?**

<details><summary>Answer</summary>

The smaller one: the in-memory structure is built from it. The optimizer may swap sides, but do not count on it.

</details>

**2. What is in unmatched columns of a `LEFT JOIN`?**

<details><summary>Answer</summary>

Default values of the type while `join_use_nulls = 0`.

</details>

**3. How does `ANY` differ from `SEMI`?**

<details><summary>Answer</summary>

`LEFT ANY` keeps every left row adding at most one match; `LEFT SEMI` keeps only those that have a match.

</details>

**4. What is `ASOF JOIN` for?**

<details><summary>Answer</summary>

To take the value in effect at the moment of an event: a rate, a price, a configuration version.

</details>

**5. What if the right table does not fit in memory?**

<details><summary>Answer</summary>

Shrink it with filters and aggregation; choose `grace_hash` or `full_sorting_merge`; rethink the model and denormalize.

</details>

**6. What is a dictionary?**

<details><summary>Answer</summary>

A "key → attributes" structure in server memory, loaded from a source and refreshed by `LIFETIME`.

</details>

**7. When does a dictionary go stale?**

<details><summary>Answer</summary>

From the source change until the next refresh; force it with `SYSTEM RELOAD DICTIONARY`.

</details>

**8. Why is denormalization cheaper in ClickHouse than in OLTP?**

<details><summary>Answer</summary>

Columns are stored apart and compressed: repeats cost almost nothing and queries read only the needed columns.

</details>

**9. What is wrong with a `JOIN` inside a materialized view?**

<details><summary>Answer</summary>

Only inserts into the left table fire it, and the right table is read for every inserted block.

</details>

**10. What does `GLOBAL JOIN` do?**

<details><summary>Answer</summary>

In a distributed query it computes the right side once and ships it to all shards so that they join against the full data.

</details>

## Cheat sheet

| I want | How |
|---|---|
| All pairs | `INNER JOIN` |
| Only an existence check | `LEFT SEMI JOIN` or `IN` |
| Find the missing | `LEFT ANTI JOIN` or `NOT IN` |
| `NULL` for the missing | `SETTINGS join_use_nulls = 1` |
| The value as of a moment | `ASOF LEFT JOIN … AND a.ts >= b.ts` |
| Does not fit in memory | `join_algorithm = 'grace_hash'` |
| A reference in memory | `CREATE DICTIONARY` + `dictGet` |

## Related materials

- [Materialized views](../06-materialized-views-and-projections/expert.en.md): a `JOIN` in a view
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [ClickHouse: JOIN clause](https://clickhouse.com/docs/sql-reference/statements/select/join)
- [ClickHouse: Minimize and optimize JOINs](https://clickhouse.com/docs/best-practices/minimize-optimize-joins)
- [ClickHouse: Dictionaries](https://clickhouse.com/docs/dictionary)
- [ClickHouse: CREATE DICTIONARY](https://clickhouse.com/docs/sql-reference/statements/create/dictionary)
- [ClickHouse: Join table engine](https://clickhouse.com/docs/engines/table-engines/special/join)
