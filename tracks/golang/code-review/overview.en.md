---
title: "Code review: Go"
lang: en
track: golang
kind: code-review
doc: overview
slug: code-review
tags: [code-review]
versions: "Go 1.27"
status: draft
updated: 2026-12-16
---


# Code review: Go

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
| [01 · A cart and a markup](01-cart-total.en.md) | 🟢 | 1 |
| [02 · Action history](02-history-buffer.en.md) | 🟢 | 1 |
| [03 · Reading configuration from files](03-config-files.en.md) | 🟢 | 1 |
| [04 · Repository errors](04-user-errors.en.md) | 🟢 | 1 |
| [05 · A price service client](05-price-client.en.md) | 🟡 | 2 |
| [06 · A voting handler](06-vote-handler.en.md) | 🟡 | 2 |
| [07 · Writing a report](07-report-writer.en.md) | 🟡 | 2 |
| [08 · A worker pool](08-worker-pool.en.md) | 🟡 | 2 |
| [09 · A profile cache](09-profile-cache.en.md) | 🔴 | 3 |
| [10 · The first successful reply](10-first-reply.en.md) | 🔴 | 3 |

The original and the fixed code with tests are in [code/](code/). Do not look there before the walkthrough.

## How to run the tests

From the repository root:

```bash
cd tracks/golang/code-review/code
go test ./...                  # standard library only
go vet ./...                   # see which problems the tool finds by itself
```

## Related materials

- [Go track](../overview.en.md)
