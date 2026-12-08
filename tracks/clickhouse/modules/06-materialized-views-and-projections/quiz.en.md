---
title: "Quiz: materialized views and projections"
lang: en
track: clickhouse
kind: module
doc: quiz
slug: 06-materialized-views-and-projections
part: 2
tags: [clickhouse, materialized-view, projections, aggregatingmergetree, pre-aggregation, backfill]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Quiz: materialized views and projections

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 When does the query of an incremental view run?

a) при каждом `SELECT` / on every `SELECT`
b) при вставке в источник / on insert into the source
c) раз в минуту / once a minute

<details><summary>Answer</summary>

**b.** It is an insert trigger. A plain view runs on every `SELECT`, a refreshable one on a schedule.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does the code print?

```sql
CREATE TABLE s (v UInt8) ENGINE = MergeTree ORDER BY v;
CREATE TABLE t (v UInt8) ENGINE = MergeTree ORDER BY v;
INSERT INTO s VALUES (1), (2);
CREATE MATERIALIZED VIEW m TO t AS SELECT v FROM s;
INSERT INTO s VALUES (3);
SELECT count() FROM t;
```

<details><summary>Answer</summary>

`1`: rows inserted before the view was created are not processed.

→ [Basics](basics.en.md)

</details>

## 3. 🟢 How should a `SummingMergeTree` target be read?

a) `SELECT *`
b) `sum(...)` с `GROUP BY` / with `GROUP BY`
c) `count()`

<details><summary>Answer</summary>

**b.** A merge may not yet have combined rows with the same key.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Which function writes uniques into a target?

a) `uniq`
b) `uniqState`
c) `uniqMerge`

<details><summary>Answer</summary>

**b.** `uniqState` writes the state, `uniqMerge` reads it; `uniq` would give a number that cannot be merged.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What triggers a view with `FROM orders LEFT JOIN customers`?

a) вставка в любую из двух / an insert into either
b) только вставка в `orders` / only an insert into `orders`
c) только вставка в `customers` / only an insert into `customers`

<details><summary>Answer</summary>

**b.** The left (first) table of the query triggers it.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What is needed after `ADD PROJECTION` for it to work on old data?

a) ничего / nothing
b) `MATERIALIZE PROJECTION`
c) перезапуск сервера / a server restart

<details><summary>Answer</summary>

**b.** Without it the projection is built only for new parts.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the problem: the target is `SummingMergeTree ORDER BY day` while the view groups by `day, city`.

<details><summary>Answer</summary>

A merge will add rows of one date and different cities together and keep an arbitrary city. The target `ORDER BY` must include every dimension.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 An insert failed because of a view. Is the source empty?

a) да, всё отменено / yes, all rolled back
b) не обязательно / not necessarily
c) да, если таблица `MergeTree` / yes for `MergeTree`

<details><summary>Answer</summary>

**b.** The source and the target are not in one transaction: the rows may already be written.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why does a view aggregate diverge from the source after data corrections?

<details><summary>Answer</summary>

Mutations and deletes do not trigger a view: it reacts to inserts only. The target must be fixed or rebuilt.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: a dashboard over 2 billion events shows views and uniques per day and country. Design the speedup.

<details><summary>Key points of a good answer</summary>

- An `AggregatingMergeTree` target with `ORDER BY (country, day)`, `SimpleAggregateFunction(sum)` and `AggregateFunction(uniq)`.
- A view `TO` that target; history backfilled with a time cutoff.
- The dashboard reads the target with `sum` and `uniqMerge`.
- Plan for corrections and retries (deduplication, partition rebuild).
- Reconcile the aggregate with the source from time to time.

→ [Expert](expert.en.md)

</details>
