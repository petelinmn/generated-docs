---
title: "Quiz: clickHouse basics"
lang: en
track: clickhouse
kind: module
doc: quiz
slug: 01-clickhouse-basics
part: 1
tags: [clickhouse, olap, columnar-storage, sql, async-insert, aggregations]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Quiz: clickHouse basics

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `SELECT sum(price) FROM orders` read in a columnar table with 50 columns?

a) все строки целиком / whole rows
b) только колонку `price` / only the `price` column
c) только первичный ключ / only the primary key

<details><summary>Answer</summary>

**b.** Columns are stored separately. Whole rows are read by a row store, and the key does not contain price sums.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which port does the HTTP interface use by default?

a) 9000
b) 8123
c) 5432

<details><summary>Answer</summary>

**b.** 9000 is the native protocol, 5432 is PostgreSQL.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Does `ORDER BY` in `CREATE TABLE` guarantee the order of a `SELECT` result?

a) да / yes
b) нет / no
c) только на одном сервере / only on a single server

<details><summary>Answer</summary>

**b.** It is the storage order within a part. There are several parts and threads, so the order is set in the query itself.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does the code print?

```sql
CREATE TABLE k (id UInt8) ENGINE = MergeTree PRIMARY KEY id;
INSERT INTO k VALUES (5);
INSERT INTO k VALUES (5);
SELECT count() FROM k;
```

<details><summary>Answer</summary>

`2`. The primary key does not forbid duplicates: both inserts are kept.

→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does the code print?

```sql
CREATE TABLE q (x UInt8) ENGINE = MergeTree ORDER BY x;
INSERT INTO q VALUES (257);
SELECT x FROM q;
```

<details><summary>Answer</summary>

`1`: the value is taken modulo 256, with no error.

→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What is true about asynchronous inserts in 26.8? Choose all.

a) включены по умолчанию / on by default
b) клиент по умолчанию ждёт записи / by default the client waits for the write
c) делают дубликаты невозможными / make duplicates impossible
d) отменяют пользу крупных пакетов / remove the benefit of large batches

<details><summary>Answer</summary>

**a, b.** They do not guarantee deduplication, and large batches are still more efficient.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the problem: `client.query(f"SELECT * FROM t WHERE name = '{name}'")`.

<details><summary>Answer</summary>

SQL injection and breakage on a quote in the name. Use the `{name:String}` parameter and the `parameters` dictionary.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `SELECT min(number) FROM numbers(10) WHERE number > 100` return?

a) `NULL`
b) `0`
c) пустой результат / an empty result

<details><summary>Answer</summary>

**b.** An aggregate without `GROUP BY` always yields a row, and for an empty set `min` returns the type default.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why does `SELECT price * 100 AS price FROM p WHERE price > 1000` find rows priced above 10?

<details><summary>Answer</summary>

The name `price` in `WHERE` resolves to the alias, that is the multiplied value. The result needs a different name.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: a team wants to move the whole database of an online shop from PostgreSQL to ClickHouse "for speed". What do you answer?

<details><summary>Key points of a good answer</summary>

- Orders and payments need transactions, constraints and frequent row changes, which is not ClickHouse’s profile.
- Aggregations over large volumes get faster, not reading a single record.
- A sensible design: PostgreSQL stays the source of truth, events and a reporting copy go to ClickHouse.
- First measure what is actually slow: [indexes](../../../postgresql/modules/05-indexes/overview.en.md) often suffice.

→ [Expert](expert.en.md)

</details>
