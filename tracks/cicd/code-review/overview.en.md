---
title: "Code review: CI/CD"
lang: en
track: cicd
kind: code-review
doc: overview
slug: code-review
tags: [code-review]
versions: "GitHub Actions workflows; actionlint 1.7, PyYAML; nothing is run on GitHub"
status: draft
updated: 2026-12-16
---


# Code review: CI/CD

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
| [01 · A continuous integration workflow for a Node project](01-node-ci-workflow.en.md) | 🟢 | 1 |
| [02 · A preview environment for pull requests](02-pull-request-preview.en.md) | 🟡 | 2 |
| [03 · A workflow that publishes an image on a tag](03-release-image-workflow.en.md) | 🔴 | 3 |

The original and the fixed code with tests are in [code/](code/). Do not look there before the walkthrough.

## How to run the tests

From the repository root:

```bash
cd tracks/cicd/code-review/code
python -m pip install pyyaml   # once; actionlint is optional
bats tests                      # the workflows are only parsed and linted: nothing runs on GitHub
```

## Related materials

- [CI/CD track](../overview.en.md)
