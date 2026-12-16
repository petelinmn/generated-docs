---
title: "Testing strategy: advanced theory"
lang: en
track: testing
kind: module
doc: advanced
slug: 15-testing-strategy
part: 3
tags: [testing-strategy, code-coverage, risk-based-testing, test-pyramid, ci-cd]
versions: "Python 3.15, pytest 9, pytest-cov 7"
status: draft
updated: 2026-12-16
---

# Testing strategy: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## A coverage threshold

```bash
python -m pytest -q -p no:cacheprovider --cov=billing --cov-branch --cov-fail-under=90 test_billing.py | tail -3
```

```text
TOTAL            6      2      4      2    60%
FAIL Required test coverage of 90% not reached. Total coverage: 60.00%
1 passed in 0.75s
```

A threshold set as a goal leads to tests without checks. It is better to require coverage of the **changed** code and watch that the total does not fall.

## Stages in CI

| Stage | Tests | Time |
|---|---|---|
| file save | unit tests of the changed | seconds |
| commit / PR | unit, integration, linters | up to 10 minutes |
| merge to main | + contract, smoke E2E | tens of minutes |
| on a schedule | load, mutation, soak | hours |
| after deployment | synthetic, canary | constantly |

## Suite metrics

| Metric | What it says |
|---|---|
| feedback time | whether people will run it |
| share of flaky | whether the result is trusted |
| bugs escaped to production | gaps of the strategy |
| time to restore | the price of a missed bug |

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [coverage.py: Branch coverage](https://coverage.readthedocs.io/en/latest/branch.html)
- [Martin Fowler: Test Coverage](https://martinfowler.com/bliki/TestCoverage.html)
- [Martin Fowler: The Practical Test Pyramid](https://martinfowler.com/articles/practical-test-pyramid.html)
- [DORA: Test automation](https://dora.dev/capabilities/test-automation/)
