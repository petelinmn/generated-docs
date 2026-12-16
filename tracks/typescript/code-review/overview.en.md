---
title: "Code review: TypeScript"
lang: en
track: typescript
kind: code-review
doc: overview
slug: code-review
tags: [code-review]
versions: "TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-16
---


# Code review: TypeScript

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
| [01 · Order status transitions](01-order-status.en.md) | 🟢 | 1 |
| [02 · A profile from an external API](02-profile-api.en.md) | 🟢 | 1 |
| [03 · Price list and discounts](03-price-list.en.md) | 🟢 | 1 |
| [04 · A cart reducer](04-cart-reducer.en.md) | 🟢 | 1 |
| [05 · A typed event bus](05-event-bus.en.md) | 🟡 | 2 |
| [06 · Loading configuration](06-config-loader.en.md) | 🟡 | 2 |
| [07 · Access check](07-access-check.en.md) | 🟡 | 2 |
| [08 · Active users, page by page](08-active-users.en.md) | 🟡 | 2 |
| [09 · Memoising asynchronous calls](09-memoize.en.md) | 🔴 | 3 |
| [10 · Transferring money between accounts](10-money-transfer.en.md) | 🔴 | 3 |

The original and the fixed code with tests are in [code/](code/). Do not look there before the walkthrough.

## How to run the tests

From the repository root:

```bash
cd tracks/typescript/code-review/code
npm install                    # once
npm test                       # vitest run
npx tsc --noEmit               # the original code type-checks: the compiler does not find these problems
```

## Related materials

- [TypeScript track](../overview.en.md)
