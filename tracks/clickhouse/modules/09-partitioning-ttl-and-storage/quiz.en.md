---
title: "Quiz: partitions, TTL and storage"
lang: en
track: clickhouse
kind: module
doc: quiz
slug: 09-partitioning-ttl-and-storage
part: 2
tags: [clickhouse, partitioning, ttl, storage-tiers, object-storage, data-retention]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Quiz: partitions, TTL and storage

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 The main purpose of partitions in MergeTree?

a) ускорять любой запрос / speeding up any query
b) управлять данными крупными кусками / managing data in large chunks
c) обеспечивать уникальность / ensuring uniqueness

<details><summary>Answer</summary>

**b.** Query speed comes primarily from the sorting key.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does the code print?

```sql
CREATE TABLE q (d Date, note String TTL d + INTERVAL 1 DAY) ENGINE = MergeTree ORDER BY d;
INSERT INTO q VALUES ('2020-01-01', 'secret');
OPTIMIZE TABLE q FINAL;
SELECT count() AS rows, countIf(note = '') AS empty_notes FROM q;
```

<details><summary>Answer</summary>

`1, 1`: a column TTL clears the value but keeps the row.

→ [Basics](basics.en.md)

</details>

## 3. 🟢 Which partitioning is reasonable for events kept for a year?

a) `PARTITION BY user_id`
b) `PARTITION BY toYYYYMM(ts)`
c) `PARTITION BY ts`

<details><summary>Answer</summary>

**b.** About 12 partitions; the others produce enormous numbers.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `DETACH PARTITION` do?

a) удаляет безвозвратно / deletes for good
b) убирает из таблицы, оставляя на диске / removes from the table, keeping it on disk
c) переносит на другой сервер / moves to another server

<details><summary>Answer</summary>

**b.** The partition can be attached back with `ATTACH`.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does a rollup TTL require?

a) `GROUP BY` — префикс первичного ключа / `GROUP BY` is a prefix of the primary key
b) движок `SummingMergeTree` / the `SummingMergeTree` engine
c) материализованное представление / a materialized view

<details><summary>Answer</summary>

**a.** Rollup works in a plain `MergeTree` too.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `REPLACE PARTITION … FROM` require? (several)

a) одинаковые колонки / the same columns
b) одинаковые ключи партиционирования и сортировки / the same partition and sorting keys
c) одинаковое число строк / the same number of rows

<details><summary>Answer</summary>

**a, b.** The number of rows can be anything.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the problem: a log table `PARTITION BY (toDate(ts), service)`, 300 services, 2 years of retention.

<details><summary>Answer</summary>

About 219,000 partitions: a mountain of small parts and "too many parts" errors. A monthly partition is enough, with `service` in `ORDER BY`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why did TTL not delete rows right after the deadline?

<details><summary>Answer</summary>

TTL is applied during merges, and TTL merges start no more often than once per `merge_with_ttl_timeout`. If you need precision, filter in the query.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 The disk is filling up while `system.parts` shows little data. Where do you look? (several)

a) `system.detached_parts`
b) снимки `FREEZE` в `shadow` / `FREEZE` snapshots in `shadow`
c) неактивные части / inactive parts
d) словари / dictionaries

<details><summary>Answer</summary>

**a, b, c.** Dictionaries live in memory; the rest takes disk and is hidden by an `active` filter.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: metrics at 100,000 points per second. Required: raw for 7 days, per minute for 90 days, per hour for 3 years. Design the storage.

<details><summary>Key points of a good answer</summary>

- A raw table: daily partitions, 7-day TTL, `ttl_only_drop_parts = 1`.
- Two `AggregatingMergeTree` tables filled by materialized views: per minute (90-day TTL) and per hour (3-year TTL), monthly partitions.
- A `cold` volume or cached object storage for old hourly data.
- Separate tables are better than a rollup TTL: they are fresh at once and independent of merges.
- Monitor part counts and space.

→ [Expert](expert.en.md)

</details>
