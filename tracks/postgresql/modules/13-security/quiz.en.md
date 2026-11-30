---
title: "Quiz: security"
lang: en
track: postgresql
kind: module
doc: quiz
slug: 13-security
part: 3
tags: [security,roles,privileges,row-level-security,tls,sql-injection]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Quiz: security

🌐 [Русский](quiz.ru.md) · **English**

> The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a group in PostgreSQL?

- A) A separate object type
- B) A role that other roles are members of
- C) A schema
- D) A database

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 `SELECT` on a table but no `USAGE` on its schema. Result?

- A) Rows are read
- B) `permission denied for schema`
- C) An empty result
- D) The table is created

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 3. 🟢 Does `GRANT ... ON ALL TABLES` cover future tables?

- A) Yes
- B) No
- C) Temporary ones only
- D) For the owner only

<details><summary>Answer</summary>

**B.** Use default privileges. → [Basics](basics.en.md)

</details>

## 4. 🟢 How do you prevent injection through a value?

- A) Escape by hand
- B) Query parameters
- C) Check the length
- D) Use `trust`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 5. 🟡 RLS is on with no policies. An ordinary role sees

- A) Everything
- B) Nothing
- C) Half
- D) Always an error

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select everyone who bypasses RLS without `FORCE`

- [ ] A) A superuser
- [ ] B) A role with `BYPASSRLS`
- [ ] C) The table owner
- [ ] D) Any role with `SELECT`

<details><summary>Answer</summary>

**A, B, C.** → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the bug

```sql
CREATE FUNCTION f() RETURNS text LANGUAGE sql SECURITY DEFINER AS 'SELECT v FROM secret';
```

<details><summary>Answer</summary>

`search_path` is not pinned and `PUBLIC` has `EXECUTE`. Add `SET search_path = ..., pg_temp` and `REVOKE`.

→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Which `sslmode` checks the server name?

- A) `require`
- B) `prefer`
- C) `verify-full`
- D) `verify-ca`

<details><summary>Answer</summary>

**C.** → [Advanced](advanced.en.md)

</details>

## 9. 🟡 A superuser-owned view over an RLS table

- A) Applies the reader's policies
- B) Bypasses policies unless `security_invoker`
- C) Always errors
- D) Returns nothing

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 10. 🔴 `SET row_security = off` for an ordinary role

- A) Disables policies
- B) Errors on a query that would be filtered
- C) Changes nothing
- D) Drops the policies

<details><summary>Answer</summary>

**B.** → [Expert](expert.en.md)

</details>

## 11. 🔴 How are restrictive policies combined?

- A) `OR`
- B) `AND`
- C) The last wins
- D) By name

<details><summary>Answer</summary>

**B.** → [Expert](expert.en.md)

</details>

## 12. 🔴 Open question: design roles for a web application with migrations and analysts.

<details><summary>Key points of a good answer</summary>

- An object owner the application cannot log in as, a migration role.
- An application role with only the DML it needs.
- A read role for analytics, preferably on a replica.
- Default privileges set by the migration role; no superusers.

→ [Expert](expert.en.md)

</details>
