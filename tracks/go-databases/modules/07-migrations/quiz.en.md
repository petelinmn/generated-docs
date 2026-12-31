---
title: "Quiz: 07 · Migrations"
lang: en
track: go-databases
kind: module
doc: quiz
slug: 07-migrations
part: 2
tags: [go, postgresql, migrations, zero-downtime, schema]
versions: "Go 1.27, goose 3.30, golang-migrate 4.20, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Quiz: 07 · Migrations

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 A typo in a column name was found in a migration applied yesterday. What do you do?

- A) fix the file
- B) fix the file and the table by hand
- C) write a new migration
- D) delete the row from the version table

<details>
<summary>Answer</summary>


**C.** The rest makes databases drift apart. → [Basics](basics.en.md)


</details>

## 2. 🟢 How does a migrator know what has been done?

<details>
<summary>Answer</summary>


From the version table in the database itself. → [Basics](basics.en.md)


</details>

## 3. 🟢 What is `go:embed` for?

<details>
<summary>Answer</summary>


Files inside the program: the code and the schema of one version. → [Basics](basics.en.md)


</details>

## 4. 🟢 Three copies of a service start together. What saves from a triple run?

<details>
<summary>Answer</summary>


A lock in the database: `WithSessionLocker`. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why is `down` dangerous in a production database?

<details>
<summary>Answer</summary>


It may delete data together with a column. → [Basics](basics.en.md)


</details>

## 6. 🟡 A migration of a millisecond stopped the site. Why?

<details>
<summary>Answer</summary>


It waited for a lock behind a long transaction, the others queued behind it; `lock_timeout` is needed. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why does `CREATE INDEX CONCURRENTLY` need `NO TRANSACTION`?

<details>
<summary>Answer</summary>


The command is forbidden in a transaction. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What does `NOT VALID` give?

<details>
<summary>Answer</summary>


The rule works for new rows at once, the old ones are checked later under a weak lock. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 The program was rolled back to the previous version. What about the schema?

<details>
<summary>Answer</summary>


It stayed new, so it must suit the old version too. → [Expert](expert.en.md)


</details>

## 10. 🔴 Why should a Go migration not use models of the program?

<details>
<summary>Answer</summary>


They change, and the old migration breaks on a new database. → [Expert](expert.en.md)


</details>
