---
title: "02 · Merging duplicate users"
lang: en
track: sql
kind: code-review
doc: task
slug: 02-merge-duplicate-users
part: 2
tags: [code-review]
versions: "SQLite 3.53 (Python sqlite3); the ideas apply to PostgreSQL 17"
status: draft
updated: 2026-12-16
---


# 02 · Merging duplicate users 🟡

🌐 [Русский](02-merge-duplicate-users.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A one-off database cleanup script. The tables:

```sql
users(id, email, created_at)          -- email may be NULL (sign-up by phone)
orders(id, user_id REFERENCES users(id))
```

Requirements:

- Users with the same email are duplicates, **ignoring case** (`Ann@x.com` and `ann@x.com`). The **oldest** by `created_at` stays.
- Users without an email (`NULL`) are not duplicates and are not deleted.
- The orders of the removed duplicates move to the kept user; foreign keys are enforced.

## Code

`merge_duplicate_users.sql`:

```sql
DELETE FROM users
WHERE id NOT IN (SELECT MIN(id) FROM users GROUP BY email);
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**3 problems:** 2 blockers and 1 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 1 · blocker · the orders of the removed users are not moved**

With foreign keys on, the `DELETE` fails with a constraint violation; with them off it leaves orders without an owner. First the orders are moved to the kept user (`UPDATE orders ...`), then the duplicates are deleted, all in one transaction so that stopping halfway does not leave the database half cleaned.

**PR comment:** "Blocker: move the orders first, all in a transaction"

</details>

<details><summary>Problem 2</summary>

**Line 2 · blocker · `NULL` addresses are treated as duplicates**

`GROUP BY` puts all `NULL`s into one group and of the users without an email only the one with the smallest `id` stays. The script deletes the others although they are not duplicates: data loss. Rows without an email must be excluded from the comparison (`WHERE email IS NOT NULL`) and never deleted.

**PR comment:** "Blocker: users without an email are deleted"

</details>

<details><summary>Problem 3</summary>

**Line 2 · important · case is ignored wrongly and the oldest is not the one kept**

`Ann@x.com` and `ann@x.com` are different rows for `GROUP BY`, so both stay. And `MIN(id)` is not "the oldest": the requirement picks the smallest `created_at`, `id` breaking a tie. Use `lower(email)` and `ROW_NUMBER() OVER (PARTITION BY lower(email) ORDER BY created_at, id)`.

**PR comment:** "`lower(email)` and the oldest by `created_at`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 2.** `NOT IN` with a subquery is safe here in itself: `MIN(id)` is a row `id`, which is never `NULL`. `NOT IN` breaks with `NULL` in the subquery, but not in this case.

</details>

<details><summary>Comments that do not count</summary>

Before deleting data such a script is first run as a `SELECT` and a backup is made. After the cleanup add a unique index on `lower(email)` so duplicates do not come back.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/merge_duplicate_users.sql](code/fixed/merge_duplicate_users.sql), [code/tests/test_merge_duplicate_users.py](code/tests/test_merge_duplicate_users.py).

```bash
cd tracks/sql/code-review/code
python -m pytest tests/test_merge_duplicate_users.py
```

</details>

<details><summary>Related materials</summary>

- [Data modification](../modules/05-data-modification/overview.en.md)
- [Transactions and isolation](../modules/12-transactions-and-isolation/overview.en.md)
- [Window functions](../modules/08-window-functions/overview.en.md)

</details>

<details><summary>Sources</summary>

- [PostgreSQL: Window functions](https://www.postgresql.org/docs/17/tutorial-window.html)
- [PostgreSQL: NULL comparisons](https://www.postgresql.org/docs/17/functions-comparison.html)
- [SQLite: Foreign key support](https://www.sqlite.org/foreignkeys.html)

</details>
