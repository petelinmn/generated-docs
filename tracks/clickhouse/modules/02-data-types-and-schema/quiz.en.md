---
title: "Quiz: data types and schema"
lang: en
track: clickhouse
kind: module
doc: quiz
slug: 02-data-types-and-schema
part: 1
tags: [clickhouse, data-types, low-cardinality, nullable, json, compression-codecs, schema-design]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-08
---

# Quiz: data types and schema

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which type suits a payment amount?

a) `Float64`
b) `Decimal(12, 2)`
c) `String`

<details><summary>Answer</summary>

**b.** `Float64` is inexact, and a string cannot be summed without conversion.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does an omitted `UInt8` column without `DEFAULT` get?

a) `NULL`
b) `0`
c) ошибку / an error

<details><summary>Answer</summary>

**b.** The type default. `NULL` is possible only for `Nullable`.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is true of `MATERIALIZED`? Choose all.

a) хранится на диске / stored on disk
b) нельзя вставить явно / cannot be inserted explicitly
c) входит в `SELECT *` / included in `SELECT *`

<details><summary>Answer</summary>

**a, b.** It is not included in `SELECT *` by default.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does the code print?

```sql
CREATE TABLE a (id UInt8, n UInt8, s String) ENGINE = MergeTree ORDER BY id;
INSERT INTO a (id) VALUES (1);
SELECT n, s = '', isNull(n) FROM a;
```

<details><summary>Answer</summary>

`0`, `1`, `0`: the number got zero, the string is empty, there is no `NULL`.

→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which column benefits from `LowCardinality`?

a) идентификатор запроса / request id
b) код страны / country code
c) время с миллисекундами / time with milliseconds

<details><summary>Answer</summary>

**b.** There are few values. Identifiers and timestamps are nearly unique: a dictionary only hurts.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does the code print?

```sql
SELECT toUInt8(260) AS a, accurateCastOrNull(260, 'UInt8') AS b;
```

<details><summary>Answer</summary>

`4` and `NULL`: the plain conversion takes it modulo 256, the accurate one refuses.

→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the problem: `birthday Date` in a customers table.

<details><summary>Answer</summary>

`Date` starts in 1970: earlier dates are clamped to 1970-01-01. Use `Date32`.

→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 `SELECT data.user.id FROM t` for a row without that path returns…

a) ошибку / an error
b) `NULL`
c) `0`

<details><summary>Answer</summary>

**b.** A missing `JSON` path gives `NULL`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why can two sums of one `Float64` column differ in the last digits?

<details><summary>Answer</summary>

Floating point addition is not associative, and parallel aggregation changes the order of addition.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: a log table is declared as `(ts String, level String, user_id String, payload String)`. How do you redo it and verify the gain?

<details><summary>Key points of a good answer</summary>

- `ts`: `DateTime64(3, 'UTC')` with `CODEC(DoubleDelta, ZSTD)` (verify on data).
- `level`: `LowCardinality(String)`; `user_id`: a numeric type or `UUID`.
- `payload`: `JSON`, with frequently used fields moved to columns.
- Load a sample into both schemas and compare `system.columns`, query and insert times.

→ [Expert](expert.en.md)

</details>
