---
title: "Quiz: sQL in applications"
lang: en
track: sql
kind: module
doc: quiz
slug: 16-sql-in-applications
part: 3
tags: [sql-injection, parameterized-queries, prepared-statements, n-plus-one, migrations, connection-pooling, transactions, keyset-pagination, idempotency, orm]
status: draft
updated: 2026-12-15
---

# Quiz: sQL in applications

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does the concatenating search return for the input `x' OR '1'='1`?

- A) nothing
- B) all rows
- C) a compile error
- D) one row

<details><summary>Answer</summary>

**B.** The condition became `name = 'x' OR '1'='1'`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How to correctly pass a value into a query?

- A) as a parameter
- B) with an f-string
- C) by concatenation
- D) via `eval`

<details><summary>Answer</summary>

**A.** Text and values separately.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What happens to `ORDER BY ?` with the value `"name"`?

- A) sorts by name
- B) an error
- C) sorts descending
- D) sorts by a constant

<details><summary>Answer</summary>

**D.** A parameter is a value, not an identifier.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `with conn:` in sqlite3 do on an exception?

- A) commits
- B) ignores
- C) rolls back
- D) closes the connection

<details><summary>Answer</summary>

**C.** The balances stayed the same.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How many queries did the N+1 variant run for 100 authors?

- A) 100
- B) 101
- C) 2
- D) 500

<details><summary>Answer</summary>

**B.** 1 + 100.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does keyset pagination give?

- A) a jump to any page
- B) sorting without an index
- C) reading only the needed rows
- D) unique pages without a key

<details><summary>Answer</summary>

**C.** But it needs a unique ordered key.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Which `ADD COLUMN` rewrote the table?

- A) `DEFAULT random()`
- B) `DEFAULT 'free'`
- C) nullable without `DEFAULT`
- D) all of them

<details><summary>Answer</summary>

**A.** A volatile default is computed for each row.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What happens to a pool when connections run out?

- A) creates new ones without limit
- B) returns `NULL`
- C) shuts down the server
- D) the request waits or fails on timeout

<details><summary>Answer</summary>

**D.** In the toy pool — `queue.Empty`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Why an idempotency key?

- A) speeds up the query
- B) protects against a double effect on retry
- C) replaces the primary key
- D) encrypts data

<details><summary>Answer</summary>

**B.** `ON CONFLICT DO NOTHING`.
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 Why is injection impossible in PostgreSQL's extended protocol?

- A) everything is encrypted
- B) values are checked by regexes
- C) Parse and Bind are separate
- D) queries are limited in length

<details><summary>Answer</summary>

**C.** A value does not pass SQL parsing.
→ [Expert](expert.en.md)

</details>

## 11. 🔴 What to do on serialization failure 40001?

- A) retry the whole transaction
- B) retry the last statement
- C) ignore it
- D) change the DBMS

<details><summary>Answer</summary>

**A.** The transaction was aborted entirely.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why are session `SET`s dangerous with transaction pooling?

- A) they are forbidden
- B) they are slow
- C) they are encrypted
- D) the next transaction may get a different connection

<details><summary>Answer</summary>

**D.** Session state is not carried over.
→ [Expert](expert.en.md)

</details>
