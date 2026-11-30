---
title: "Quiz: configuration"
lang: en
track: postgresql
kind: recipe
doc: quiz
slug: configuration
part: 3
tags: [configuration,connection-string,roles,security,secrets]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Quiz: configuration

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [production](advanced.en.md) · 🔴 [scale](expert.en.md).

## 1. 🟢 How do you write `@` in a password inside a URI?

- A) `@`
- B) `%40`
- C) `\@`
- D) You cannot

<details><summary>Answer</summary>

**B.** → [Minimal solution](basics.en.md)

</details>

## 2. 🟢 Which variable sets the host?

- A) `DBHOST`
- B) `PGHOST`
- C) `POSTGRES_SERVER`
- D) `HOST`

<details><summary>Answer</summary>

**B.** → [Minimal solution](basics.en.md)

</details>

## 3. 🟡 The application role should not

- A) Read data
- B) Own tables
- C) Insert
- D) Have a timeout

<details><summary>Answer</summary>

**B.** → [Production](advanced.en.md)

</details>

## 4. 🟡 An insert into a `serial` table fails for `app`. What is missing?

- A) `USAGE` on the sequence
- B) `SUPERUSER`
- C) `CREATE` on the schema
- D) `TRUNCATE`

<details><summary>Answer</summary>

**A.** → [Production](advanced.en.md)

</details>

## 5. 🟡 `ALTER DEFAULT PRIVILEGES FOR ROLE migrator` affects

- A) All objects of all roles
- B) Objects `migrator` creates
- C) Existing tables
- D) Databases only

<details><summary>Answer</summary>

**B.** → [Production](advanced.en.md)

</details>

## 6. 🔴 Select what breaks with a transaction-mode pooler

- [ ] A) Session `SET`
- [ ] B) Temporary tables across transactions
- [ ] C) A plain `SELECT`
- [ ] D) Session advisory locks

<details><summary>Answer</summary>

**A, B, D.** → [Scale](expert.en.md)

</details>

## 7. 🔴 Open question: how do you rotate a password without downtime?

<details><summary>Key points of a good answer</summary>

- Two login roles sharing rights.
- Switch the application, then change the old password.
- Remember that open connections live on.

→ [Scale](expert.en.md)

</details>
