---
title: "Code review: Git"
lang: en
track: git
kind: code-review
doc: overview
slug: code-review
tags: [code-review]
versions: "Git 2.4x, GNU bash 5 (Git Bash on Windows also works); every test uses a temporary repository and a local bare remote"
status: draft
updated: 2026-12-16
---


# Code review: Git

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
| [01 · A pre-commit hook: keys and big files](01-pre-commit-secrets.en.md) | 🟢 | 1 |
| [02 · A release script](02-release-script.en.md) | 🟡 | 2 |
| [03 · Cleaning up merged branches](03-prune-branches.en.md) | 🔴 | 3 |

The original and the fixed code with tests are in [code/](code/). Do not look there before the walkthrough.

## How to run the tests

From the repository root:

```bash
cd tracks/git/code-review/code
bats tests        # every test creates a temporary repository and a local bare remote
```

## Related materials

- [Git track](../overview.en.md)
