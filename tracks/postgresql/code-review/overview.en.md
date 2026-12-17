---
title: "Code review: PostgreSQL"
lang: en
track: postgresql
kind: code-review
doc: overview
slug: code-review
tags: [code-review]
versions: "PostgreSQL 17 (postgres:17-alpine), psycopg 3"
status: draft
updated: 2026-12-16
---


# Code review: PostgreSQL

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
| [01 · The payments table](01-payments-table.en.md) | 🟢 | 1 |
| [02 · Withdrawing money](02-withdraw-money.en.md) | 🟡 | 2 |
| [03 · A page of unshipped orders](03-unshipped-orders-page.en.md) | 🔴 | 3 |

The original and the fixed code with tests are in [code/](code/). Do not look there before the walkthrough.

## How to run the tests

From the repository root:

```bash
cd tracks/postgresql/code-review/code
docker run -d --name learn-pg -e POSTGRES_PASSWORD=review -p 127.0.0.1:5432:5432 postgres:17-alpine   # disposable server
uv run pytest      # without a server the tests are skipped; another address: REVIEW_PG_DSN
```

## Related materials

- [PostgreSQL track](../overview.en.md)
