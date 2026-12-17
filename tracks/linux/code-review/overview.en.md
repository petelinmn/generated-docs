---
title: "Code review: Linux"
lang: en
track: linux
kind: code-review
doc: overview
slug: code-review
tags: [code-review]
versions: "GNU bash 5, GNU coreutils and findutils (Git Bash on Windows also works)"
status: draft
updated: 2026-12-16
---


# Code review: Linux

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
| [01 · A log cleanup script](01-cleanup-logs.en.md) | 🟢 | 1 |
| [02 · A database backup script](02-database-backup.en.md) | 🟡 | 2 |
| [03 · Importing users from CSV under a lock](03-import-users.en.md) | 🔴 | 3 |

The original and the fixed code with tests are in [code/](code/). Do not look there before the walkthrough.

## How to run the tests

From the repository root:

```bash
cd tracks/linux/code-review/code
bats tests        # scripts run in a temporary sandbox; rm and other dangerous commands are stubs
# optional: shellcheck original/*/*.sh   # finds part of the problems by itself
```

## Related materials

- [Linux track](../overview.en.md)
