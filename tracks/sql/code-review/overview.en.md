---
title: "Code review: SQL"
lang: en
track: sql
kind: code-review
doc: overview
slug: code-review
tags: [code-review]
versions: "SQLite 3.53 (Python sqlite3); the ideas apply to PostgreSQL 17"
status: draft
updated: 2026-12-16
---


# Code review: SQL

🌐 [Русский](overview.ru.md) · **English**

Code review practice: you get a change from a pull request with its requirements, and problems are planted in it. The topics are mixed and not named in advance, as in a real review.

## How to work through it

1. Read the context: some errors are visible only from the requirements.
2. Write down your comments: the line, what will happen, how serious it is, how to fix it.
3. Open the walkthrough and compare. Count both misses and false alarms: every task has code that looks suspicious but is correct.

## Severity of comments

| Severity | Meaning |
|---|---|
| Blocker | A wrong result, lost money or data, a hang, a security hole. Must not be merged |
| Important | A requirement is broken, there will be a problem under load or in a rare case. Fix before merging |
| Minor | Readability and style. Does not block |

## Tasks

| Task | Difficulty | Part |
|---|---|---|
| [01 · A customer revenue report](01-customer-revenue.en.md) | 🟢 | 1 |
| [02 · Merging duplicate users](02-merge-duplicate-users.en.md) | 🟡 | 2 |
| [03 · Orders of a day, paged](03-orders-of-the-day.en.md) | 🔴 | 3 |

The original and the fixed code with tests are in [code/](code/). Do not look there before the walkthrough.

## How to run the tests

From the repository root:

```bash
cd tracks/sql/code-review/code
python -m pip install pytest   # once; with uv this step is not needed
python -m pytest               # no database server: the tests use the SQLite built into Python
```

## Related materials

- [SQL track](../overview.en.md)
