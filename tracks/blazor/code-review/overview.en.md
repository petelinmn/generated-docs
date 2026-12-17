---
title: "Code review: Blazor"
lang: en
track: blazor
kind: code-review
doc: overview
slug: code-review
tags: [code-review]
versions: ".NET 11, bUnit 2, xUnit v3"
status: draft
updated: 2026-12-16
---


# Code review: Blazor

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
| [01 · A user card](01-user-card.en.md) | 🟢 | 1 |
| [02 · A price ticker](02-stock-ticker.en.md) | 🟡 | 2 |
| [03 · A search box with focus](03-focus-search.en.md) | 🔴 | 3 |

The original and the fixed code with tests are in [code/](code/). Do not look there before the walkthrough.

## How to run the tests

From the repository root:

```bash
cd tracks/blazor/code-review/code
dotnet test                    # xUnit v3; the packages are restored on the first run
```

## Related materials

- [Blazor track](../overview.en.md)
