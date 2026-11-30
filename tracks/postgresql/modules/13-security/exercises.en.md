---
title: "Exercises: security"
lang: en
track: postgresql
kind: module
doc: exercises
slug: 13-security
part: 3
tags: [security,roles,privileges,row-level-security,tls,sql-injection]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Exercises: security

🌐 [Русский](exercises.ru.md) · **English**

> Create a new database `lab` and connect to it as a superuser.

## 1. 🟢 A read-only role

**Task:** a table `items`; the role `viewer` may read but not write.

<details><summary>Hint</summary>

`GRANT SELECT`; check with `SET ROLE`.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE items (id int, owner_name text);
INSERT INTO items VALUES (1, 'ann'), (2, 'ben');
CREATE ROLE viewer NOLOGIN;
GRANT SELECT ON items TO viewer;
SET ROLE viewer;
SELECT count(*) FROM items;
INSERT INTO items VALUES (3, 'x');
RESET ROLE;
```

The read returns `2`, the insert `permission denied`.

</details>

## 2. 🟡 Only your own rows

**Task:** roles `ann` and `ben` see only the rows with their name.

<details><summary>Hint</summary>

A policy on `current_user`.

</details>

<details><summary>Solution</summary>

```sql
CREATE ROLE ann NOLOGIN;
CREATE ROLE ben NOLOGIN;
GRANT viewer TO ann, ben;
ALTER TABLE items ENABLE ROW LEVEL SECURITY;
CREATE POLICY own_rows ON items USING (owner_name = current_user);
SET ROLE ann; SELECT * FROM items; RESET ROLE;
```

Unlike a custom setting, the client cannot forge `current_user`.

</details>

## 3. 🟡 Column privileges

**Task:** the role `counter` may read only the `id` column.

<details><summary>Hint</summary>

`GRANT SELECT (id)`.

</details>

<details><summary>Solution</summary>

```sql
CREATE ROLE counter NOLOGIN;
GRANT SELECT (id) ON items TO counter;
CREATE POLICY counter_all ON items FOR SELECT TO counter USING (true);
SET ROLE counter;
SELECT id FROM items ORDER BY id;
SELECT owner_name FROM items;
RESET ROLE;
```

The first query returns both rows (a policy of its own for `counter`), the second `permission denied`.

</details>

## 4. 🔴 A privilege audit

**Task:** show whether each of `viewer`, `ann` and `counter` can read and delete `items`.

<details><summary>Hint</summary>

`has_table_privilege`.

</details>

<details><summary>Solution</summary>

```sql
SELECT r, has_table_privilege(r, 'items', 'SELECT') AS can_select,
       has_table_privilege(r, 'items', 'DELETE') AS can_delete
FROM unnest(ARRAY['viewer', 'ann', 'counter']) AS r;
```

`counter` shows `can_select` false: the function checks the table-wide right, while it only has a column right (`has_column_privilege` checks that).

</details>
