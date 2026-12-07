---
title: "actionlint"
lang: en
track: cicd
kind: library
doc: overview
slug: actionlint
part: 2
levels: [1, 2, 3, 4]
tags: [cicd, actionlint, github-actions, static-analysis, linting]
versions: "actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# actionlint

🌐 [Русский](overview.ru.md) · **English**

> A static checker for GitHub Actions workflows: it finds mistakes before you push.

## In short

actionlint checks workflow syntax and schema, the types of `${{ }}` expressions, `needs` relations and action inputs, and common vulnerabilities. It is a single binary that does not contact GitHub, so it runs well locally and in CI. All messages come from version 1.7.12; the shellcheck and pyflakes integrations were not run.

## Key ideas

- An error is found in a second, not after a push.
- Expressions are typed: a misspelled property shows up.
- Untrusted input inside `run` is flagged.
- Custom runner labels are declared in the configuration.
- A clean report does not mean the workflow does what you want.

## Minimal example

```bash
go install github.com/rhysd/actionlint/cmd/actionlint@latest
actionlint
```

## When to use and when not

| Task | Tool |
|---|---|
| Check syntax and expressions | actionlint |
| Audit security settings | dedicated analysers (such as zizmor), CodeQL |
| See what actually runs | [act](../act/overview.en.md) or a test repository |
| GitLab CI | GitLab's built-in CI Lint |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | installing, running and reading messages |
| [2. Advanced theory](advanced.en.md) | expressions, types, matrix, needs, injections, configuration and CI |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cicd actionlint level 5` |
| 6. Tests | not created yet — `/learn cicd actionlint level 6` |

## Related materials

- [05 · Workflow syntax](../../modules/05-workflow-syntax/overview.en.md)
- [09 · Quality gates](../../modules/09-quality-gates/overview.en.md)
- [14 · Pipeline security](../../modules/14-pipeline-security/overview.en.md)
- [act](../../tools/act/overview.en.md)
- [pre-commit](../../tools/pre-commit/overview.en.md)
