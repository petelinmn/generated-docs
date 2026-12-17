---
title: "Code review: Angular"
lang: en
track: angular
kind: code-review
doc: overview
slug: code-review
tags: [code-review]
versions: "Angular 22, TypeScript 6, Vitest 4"
status: draft
updated: 2026-12-16
---


# Code review: Angular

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
| [01 · A filtered product list](01-product-list.en.md) | 🟢 | 1 |
| [02 · A user page driven by the route](02-user-page.en.md) | 🟡 | 2 |
| [03 · A notification banner](03-notification-banner.en.md) | 🔴 | 3 |

The original and the fixed code with tests are in [code/](code/). Do not look there before the walkthrough.

## How to run the tests

From the repository root:

```bash
cd tracks/angular/code-review/code
npm install                    # once
npm test                       # ng test, Vitest runner
npx tsc --noEmit -p tsconfig.app.json   # the original code compiles: the compiler does not find these problems
```

## Related materials

- [Angular track](../overview.en.md)
