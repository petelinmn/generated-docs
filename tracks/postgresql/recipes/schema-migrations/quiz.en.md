---
title: "Quiz: migrations"
lang: en
track: postgresql
kind: recipe
doc: quiz
slug: schema-migrations
part: 2
tags: [schema-migrations,ddl,locks,zero-downtime]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Quiz: migrations

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [production](advanced.en.md) · 🔴 [scale](expert.en.md).

## 1. 🟢 Why a version table?

- A) So a migration applies once
- B) Query speed
- C) Backups
- D) Not needed

<details><summary>Answer</summary>

**A.** → [Minimal solution](basics.en.md)

</details>

## 2. 🟢 Is `ALTER TABLE ADD COLUMN` transactional?

- A) Yes
- B) No
- C) Only on a replica
- D) Only without indexes

<details><summary>Answer</summary>

**A.** → [Minimal solution](basics.en.md)

</details>

## 3. 🟡 What cannot run inside a transaction?

- A) `CREATE INDEX CONCURRENTLY`
- B) `ADD COLUMN`
- C) `INSERT`
- D) `ADD CONSTRAINT ... NOT VALID`

<details><summary>Answer</summary>

**A.** → [Production](advanced.en.md)

</details>

## 4. 🟡 Why batch a backfill?

- A) Shorter locks and transactions
- B) Smaller indexes
- C) SQL requires it
- D) To disable WAL

<details><summary>Answer</summary>

**A.** → [Production](advanced.en.md)

</details>

## 5. 🟡 What does `NOT VALID` do?

- A) Disables the constraint
- B) Skips old rows but checks new ones
- C) Deletes bad rows
- D) Nothing

<details><summary>Answer</summary>

**B.** → [Production](advanced.en.md)

</details>

## 6. 🔴 After a failed `CREATE UNIQUE INDEX CONCURRENTLY`

- A) Nothing remains
- B) An invalid index remains
- C) The table is dropped
- D) Duplicates are deleted

<details><summary>Answer</summary>

**B.** → [Scale](expert.en.md)

</details>

## 7. 🔴 Open question: an "instant" `ALTER TABLE` stalled the site for a minute. Why?

<details><summary>Key points of a good answer</summary>

- It waited for `ACCESS EXCLUSIVE` behind a long query.
- New queries queued behind it.
- `lock_timeout`, retry, remove long transactions.

→ [Scale](expert.en.md)

</details>
