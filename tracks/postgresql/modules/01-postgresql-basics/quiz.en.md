---
title: "Quiz: PostgreSQL basics"
lang: en
track: postgresql
kind: module
doc: quiz
slug: 01-postgresql-basics
part: 1
tags: [postgresql, database, schema, table, psql]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Quiz: PostgreSQL basics

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the solution. 🟢 [fundamentals](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a connection made to?

- A) All databases of the cluster at once
- B) Exactly one database
- C) One schema
- D) One table

<details><summary>Answer</summary>

**B.** Another database needs another connection; schemas and tables are chosen inside the database.

</details>

## 2. 🟢 What is a schema?

- A) A namespace inside a database
- B) A set of databases
- C) A configuration file
- D) A user

<details><summary>Answer</summary>

**A.** A database contains schemas, a schema contains tables and other objects.

</details>

## 3. 🟢 The prompt changed to `learn-#`. What does it mean?

- A) A server error
- B) The command is unfinished: `psql` waits for `;`
- C) The connection is lost
- D) Read-only mode

<details><summary>Answer</summary>

**B.**

</details>

## 4. 🟢 Table `app.users` exists and `search_path` is the default. What does `SELECT * FROM users;` give?

- A) Rows of `app.users`
- B) `ERROR: relation "users" does not exist`
- C) An empty result

<details><summary>Answer</summary>

**B.** `app` is not in `"$user", public`.

</details>

## 5. 🟡 Which statements are true? (several)

- A) `CREATE TABLE` can be rolled back
- B) `CREATE DATABASE` can be rolled back in a transaction block
- C) Rollback returns the identity number
- D) An unquoted name is folded to lower case

<details><summary>Answer</summary>

**A, D.** B: the command refuses to run in a block; C: sequences are not rolled back.

</details>

## 6. 🟡 What does this print? `app.users` is freshly created and holds ids 1 and 2.

```sql
BEGIN; INSERT INTO app.users(name) VALUES ('a'); ROLLBACK;
INSERT INTO app.users(name) VALUES ('b') RETURNING id;
```

<details><summary>Answer</summary>

**4.** Number 3 was consumed by the rolled-back insert.

</details>

## 7. 🟡 Find the bug

```sql
CREATE TABLE "Orders" (id int);
SELECT * FROM Orders;
```

<details><summary>Answer</summary>

The name in the query folds to `orders` while the table is `Orders`. Better create it unquoted.

</details>

## 8. 🟡 A transaction after an error: what does `COMMIT` do?

- A) Saves the commands before the error
- B) Rolls everything back
- C) Retries the failed command

<details><summary>Answer</summary>

**B.** Part of the work survives only with a savepoint set beforehand and `ROLLBACK TO`.

</details>

## 9. 🟡 Where is the portable list of tables?

- A) `information_schema.tables`
- B) `pg_hba.conf`
- C) `search_path`

<details><summary>Answer</summary>

**A.**

</details>

## 10. 🔴 A setting has context `postmaster`. How is a change applied?

- A) `SET` in a session
- B) `pg_reload_conf()`
- C) By restarting the server

<details><summary>Answer</summary>

**C.**

</details>

## 11. 🔴 What makes a committed transaction durable?

- A) Immediate writing of all table pages
- B) Writing the WAL at commit
- C) `shared_buffers`

<details><summary>Answer</summary>

**B.** Table pages are written later; `shared_buffers` is memory and does not survive a crash.

</details>

## 12. 🔴 Open question: two services on one PostgreSQL. Separate databases or separate schemas?

<details><summary>Answer</summary>

Databases if the services must not see each other's data and are restored separately. Schemas if shared queries and transactions are needed. Server resources are shared either way.

</details>
