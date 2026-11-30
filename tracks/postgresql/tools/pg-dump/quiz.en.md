---
title: "Quiz: pg_dump"
lang: en
track: postgresql
kind: library
doc: quiz
slug: pg-dump
part: 2
tags: [pg-dump,pg-restore,backup]
versions: "PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# Quiz: pg_dump

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What restores `-Fc`?

- A) `psql`
- B) `pg_restore`
- C) `createdb`
- D) `pg_dumpall`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 How many databases does one `pg_dump` export?

- A) All
- B) One
- C) Two
- D) None

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 3. 🟡 `--exclude-table-data=t` means

- A) No table at all
- B) Structure yes, rows no
- C) Rows yes, structure no
- D) An error

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 4. 🟡 Why quote `-t 'items*'`?

<details><summary>Answer</summary>

So `pg_dump` receives the pattern instead of the shell expanding it. → [Advanced](advanced.en.md)

</details>

## 5. 🔴 Which format supports `-j` when dumping?

- A) c
- B) d
- C) t
- D) p

<details><summary>Answer</summary>

**B.** → [Expert](expert.en.md)

</details>
