---
title: "08 · Searching users"
lang: en
track: python
kind: code-review
doc: task
slug: 08-user-search
part: 2
tags: [code-review]
versions: "Python 3.12+"
status: draft
updated: 2026-12-16
---


# 08 · Searching users 🟡

🌐 [Русский](08-user-search.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

An admin panel is getting a search by name over SQLite. Requirements:

- Substring search; `%` and `_` in the query are ordinary characters.
- Deleted users (`deleted = 1`) are not shown.
- Paged: `page` starts at 1, `size` records, ordered by name, stable between pages.
- The function opens the database itself and leaves no open connections.

## Code

`user_search.py`:

```python
import sqlite3


def search_users(db: str, query: str, page: int, size: int = 20) -> list[tuple]:
    with sqlite3.connect(db) as connection:
        sql = (
            "SELECT id, name FROM users "
            f"WHERE deleted = 0 AND name LIKE '%{query}%' OR email = '{query}' "
            "ORDER BY name "
            f"LIMIT {size} OFFSET {page * size}"
        )
        return connection.execute(sql).fetchall()
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**5 problems:** 2 blockers and 3 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 5 · important · the connection is not closed**

The `with` of a `sqlite3` connection manages the transaction (commit or rollback) and does not close the connection. Open files pile up under load. Wrap it in `contextlib.closing`.

**PR comment:** "`with` does not close the connection here"

</details>

<details><summary>Problem 2</summary>

**Line 8 · blocker · SQL injection**

The input is pasted into the query text. `' OR 1=1 --` returns the whole table, and an apostrophe in a surname breaks the query. Pass values as `?` parameters.

**PR comment:** "Blocker: injection. Use parameters only"

</details>

<details><summary>Problem 3</summary>

**Line 8 · blocker · deleted users leak because of `OR` precedence**

`AND` binds tighter than `OR`: the condition reads as `(deleted = 0 AND name …) OR email = …`, so a deleted user is found by email. Parentheses are needed.

**PR comment:** "Parenthesise `name … OR email …`"

</details>

<details><summary>Problem 4</summary>

**Line 9 · important · unstable page order**

Equal names may swap between queries: a record shows up on two pages or on none. Add a unique key: `ORDER BY name, id`.

**PR comment:** "Add `id` to the ordering"

</details>

<details><summary>Problem 5</summary>

**Line 10 · important · the first page is skipped**

Pages start at 1, so the offset is `(page - 1) * size`.

**PR comment:** "`(page - 1) * size`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 7.** Adjacent string literals in parentheses are joined by the compiler: a normal way to split a long query, no `+` needed. The danger is not the joined literals but the values formatted into them.

</details>

<details><summary>Comments that do not count</summary>

SQLite's `LIKE` is case-insensitive for ASCII only: ask whether case-insensitive search is needed for other alphabets. Named records would beat `list[tuple]`.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/user_search.py](code/fixed/user_search.py), [code/tests/test_user_search.py](code/tests/test_user_search.py).

```bash
cd tracks/python/code-review/code
python -m pytest tests/test_user_search.py
```

</details>

<details><summary>Related materials</summary>

- [Databases](../modules/20-databases/overview.en.md)
- [Files and I/O](../modules/11-files-and-io/overview.en.md)

</details>

<details><summary>Sources</summary>

- [sqlite3: placeholders](https://docs.python.org/3/library/sqlite3.html#how-to-use-placeholders-to-bind-values-in-sql-queries)
- [sqlite3: context manager](https://docs.python.org/3/library/sqlite3.html#how-to-use-the-connection-context-manager)

</details>
