---
title: "Code review: JavaScript"
lang: en
track: javascript
kind: code-review
doc: overview
slug: code-review
tags: [code-review]
versions: "Node.js 24"
status: draft
updated: 2026-12-16
---


# Code review: JavaScript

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
| [01 · Cart total](01-cart-total.en.md) | 🟢 | 1 |
| [02 · Settings with overrides](02-settings-merge.en.md) | 🟢 | 1 |
| [03 · Event counter](03-event-counter.en.md) | 🟢 | 1 |
| [04 · Date reminders](04-birthday-reminder.en.md) | 🟢 | 1 |
| [05 · Sign-up validation](05-signup-validation.en.md) | 🟡 | 2 |
| [06 · User synchronisation](06-user-sync.en.md) | 🟡 | 2 |
| [07 · Search suggestions](07-search-box.en.md) | 🟡 | 2 |
| [08 · Serving files over HTTP](08-file-server.en.md) | 🟡 | 2 |
| [09 · A loading cache](09-cache-loader.en.md) | 🔴 | 3 |
| [10 · A background job queue](10-job-queue.en.md) | 🔴 | 3 |

The original and the fixed code with tests are in [code/](code/). Do not look there before the walkthrough.

## How to run the tests

From the repository root:

```bash
cd tracks/javascript/code-review/code
npm test                       # node --test, no packages to install
```

## Related materials

- [JavaScript track](../overview.en.md)
