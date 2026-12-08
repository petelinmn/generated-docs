---
title: "Quiz: changing data and MergeTree engines"
lang: en
track: clickhouse
kind: module
doc: quiz
slug: 08-updates-deletes-and-engines
part: 2
tags: [clickhouse, mutations, lightweight-delete, replacingmergetree, collapsingmergetree, final]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Quiz: changing data and MergeTree engines

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `ALTER TABLE t UPDATE` do by default?

a) меняет строку на месте / changes the row in place
b) запускает фоновое переписывание частей / starts a background rewrite of parts
c) блокирует таблицу до конца / locks the table until done

<details><summary>Answer</summary>

**b.** Parts are immutable, the command returns at once and the table is not locked.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does the code print?

```sql
CREATE TABLE q (id UInt8, ver UInt8) ENGINE = ReplacingMergeTree(ver) ORDER BY id;
INSERT INTO q VALUES (1, 1);
INSERT INTO q VALUES (1, 2), (2, 1);
SELECT count() AS rows, uniqExact(id) AS ids FROM q FINAL;
```

<details><summary>Answer</summary>

`2, 2`: `FINAL` keeps one row per key.

→ [Basics](basics.en.md)

</details>

## 3. 🟢 Which rows does `ReplacingMergeTree` treat as versions of one?

a) с одинаковым `PRIMARY KEY` / with the same `PRIMARY KEY`
b) с одинаковым `ORDER BY` / with the same `ORDER BY`
c) полностью одинаковые / fully identical

<details><summary>Answer</summary>

**b.** The deduplication key is the sorting key; `PRIMARY KEY` may be its prefix.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is the cheapest way to delete a month of data from a table partitioned by month?

a) `ALTER TABLE DELETE`
b) `DELETE FROM`
c) `DROP PARTITION`

<details><summary>Answer</summary>

**c.** Whole parts are removed without rewriting.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is visible right after `DELETE FROM`?

a) строк нет в запросах, но место занято / rows are gone from queries but still take space
b) строки видны до слияния / rows stay visible until a merge
c) место освобождено / the space is freed

<details><summary>Answer</summary>

**a.** Rows are masked and leave physically in merges.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does a table need for lightweight `UPDATE`?

a) колонка версии / a version column
b) настройки `enable_block_number_column` и `enable_block_offset_column` / the `enable_block_number_column` and `enable_block_offset_column` settings
c) движок `ReplacingMergeTree` / the `ReplacingMergeTree` engine

<details><summary>Answer</summary>

**b.** Patches address rows through these service columns; the engine may be a plain `MergeTree`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the problem: `ReplacingMergeTree(ver) PARTITION BY toDate(updated_at) ORDER BY user_id`.

<details><summary>Answer</summary>

A new version lands in another day partition and will never merge with the old one. Partition by an immutable field or not at all.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 An asynchronous mutation has an expression failing on one row. What does the client see?

a) ошибку / an error
b) успех, а мутация застрянет / success, while the mutation gets stuck
c) успех, строка пропущена / success with the row skipped

<details><summary>Answer</summary>

**b.** The cause is visible only in `system.mutations`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why is a scheduled `OPTIMIZE FINAL` a poor substitute for `FINAL`?

<details><summary>Answer</summary>

It rewrites whole partitions (costly in disk and CPU), and duplicates inserted afterwards stay visible until the next run.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: orders are replicated from PostgreSQL into ClickHouse as a change stream (inserts, updates, deletes). Design the table and the reading side.

<details><summary>Key points of a good answer</summary>

- `ReplacingMergeTree(version, is_deleted)` with `ORDER BY` the order key (with an immutable prefix for filters).
- The version is the change position in the source log, not an application clock.
- Partition only by an immutable field such as the creation date.
- Read with `FINAL` (or a view with `FINAL`), filtering by a key prefix.
- For aggregates remember that a materialized view sees every version.

→ [Expert](expert.en.md)

</details>
