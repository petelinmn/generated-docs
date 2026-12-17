---
title: "Code review: React"
lang: en
track: react
kind: code-review
doc: overview
slug: code-review
tags: [code-review]
versions: "React 19.3, TypeScript 7.0, Vitest 5"
status: draft
updated: 2026-12-16
---


# Code review: React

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
| [01 · A shopping list](01-shopping-list.en.md) | 🟢 | 1 |
| [02 · A user profile](02-user-profile.en.md) | 🟡 | 2 |
| [03 · Autosaving a draft](03-draft-autosave.en.md) | 🔴 | 3 |

The original and the fixed code with tests are in [code/](code/). Do not look there before the walkthrough.

## How to run the tests

From the repository root:

```bash
cd tracks/react/code-review/code
npm install                    # once
npm test                       # vitest run
npx tsc --noEmit               # the original code type-checks: the compiler does not find these problems
```

## Related materials

- [React track](../overview.en.md)
