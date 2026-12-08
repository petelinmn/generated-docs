---
title: "Quiz: mergeTree and the primary key"
lang: en
track: clickhouse
kind: module
doc: quiz
slug: 03-mergetree-and-primary-key
part: 1
tags: [clickhouse, mergetree, primary-key, sparse-index, partitioning, lsm-tree]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-08
---

# Quiz: mergeTree and the primary key

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How many rows are in a granule by default?

a) 1024
b) 8192
c) 65 536

<details><summary>Answer</summary>

**b.** `index_granularity = 8192`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What happens to a part after it is written?

a) в неё дописываются строки / rows are appended to it
b) она не меняется, но может быть слита в новую / it never changes but may be merged into a new one
c) она пересортировывается по запросам / it is re-sorted by queries

<details><summary>Answer</summary>

**b.** Parts are immutable.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 A table with `ORDER BY (country, user_id)`. Which filter uses the key prefix?

a) `country = 'NO'`
b) `user_id = 7`
c) `ts > now()`

<details><summary>Answer</summary>

**a.** `user_id` is the second column (it helps less), `ts` is not in the key.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How many active parts does the code report?

```sql
CREATE TABLE q (d Date) ENGINE = MergeTree PARTITION BY toYYYYMM(d) ORDER BY d;
INSERT INTO q VALUES ('2026-01-01'), ('2026-02-01'), ('2026-02-02');
OPTIMIZE TABLE q FINAL;
SELECT count() FROM system.parts WHERE database = currentDatabase() AND table = 'q' AND active;
```

<details><summary>Answer</summary>

`2`: merges do not cross partitions, so there is one part per month.

→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which key order is better when filtering by both `site` (5 values) and `user_id` (millions)?

a) `(user_id, site)`
b) `(site, user_id)`
c) без разницы / no difference

<details><summary>Answer</summary>

**b.** A low-cardinality column first keeps the index useful for the second one too.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What is true of partitions? Choose all.

a) их можно быстро удалить целиком / a whole one can be dropped quickly
b) чем их больше, тем быстрее запросы / the more of them, the faster the queries
c) части разных партиций не сливаются / parts of different partitions are not merged

<details><summary>Answer</summary>

**a, c.** Many partitions mean many small parts and slow things down.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the problem: `PARTITION BY user_id` on a table with a million users.

<details><summary>Answer</summary>

There would be a million sets of parts: inserts hit `max_partitions_per_insert_block` and parts do not merge. `user_id` belongs in `ORDER BY`, and partitioning should be by month or absent.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 In `SummingMergeTree` a `SELECT` returned two rows with the same key after two inserts. Is it a bug?

<details><summary>Answer</summary>

No: summing happens during a merge that has not happened yet. Query with `sum` and `GROUP BY`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What key changes does `ALTER TABLE … MODIFY ORDER BY` allow?

a) любые / any
b) переставить колонки / reordering columns
c) дописать в конец колонки, добавленные тем же `ALTER` / appending columns added in the same `ALTER`

<details><summary>Answer</summary>

**c.** Existing parts are already sorted; columns cannot be reordered without a rewrite.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: an events table has `ORDER BY event_id` (UUID). A dashboard filters by `tenant_id` and time and is slow. What do you do?

<details><summary>Key points of a good answer</summary>

- Confirm with `EXPLAIN indexes = 1`: all granules are read.
- A new table `ORDER BY (tenant_id, ts)`, possibly partitioned by month.
- Move the data with `INSERT … SELECT`, redirect writes, swap names with `EXCHANGE TABLES`.
- If lookup by `event_id` is needed, use a projection or a skipping index.
- Compare rows read and time before and after.

→ [Expert](expert.en.md)

</details>
