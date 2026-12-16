---
title: "Testing strategy"
lang: en
track: testing
kind: module
doc: overview
slug: 15-testing-strategy
part: 3
levels: [1, 2, 3, 4]
tags: [testing-strategy, code-coverage, risk-based-testing, test-pyramid, ci-cd]
versions: "Python 3.15, pytest 9, pytest-cov 7"
status: draft
updated: 2026-12-16
---

# Testing strategy

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A strategy answers **what** to check, with **which** test and **when**. Effort is spread by risk, fast tests run on every commit, slow ones less often. Coverage is a tool for finding gaps, not a goal.

## Key ideas

- Risk decides what to test
- Coverage is a torch, not a goal
- Fast first
- Incidents become tests
- The team is responsible

## Minimal example

```bash
python -m pytest -q -p no:cacheprovider --cov=billing --cov-branch --cov-report=term-missing test_billing.py
```

```text
.                                                                        [100%]
=============================== tests coverage ================================
_______________ coverage: platform win32, python 3.15.2-final-0 _______________

Name         Stmts   Miss Branch BrPart  Cover   Missing
--------------------------------------------------------
billing.py       6      2      4      2    60%   3, 5
--------------------------------------------------------
TOTAL            6      2      4      2    60%
1 passed in 0.68s
```

## When you need this

- **Needed:** a team, several kinds of tests, a long pipeline.
- **Excessive:** a small script.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | coverage and risks |
| [2. Advanced](advanced.en.md) | thresholds, CI stages, metrics |
| [3. Expert](expert.en.md) | pyramid shapes and responsibility |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: testing legacy code](../16-testing-legacy-code/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)
- [Software design](../../../software-design/overview.en.md)
- [Mutation testing](../09-mutation-testing/overview.en.md)
- [Track glossary](../../glossary.en.md)
