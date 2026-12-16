---
title: "Testing strategy: basics"
lang: en
track: testing
kind: module
doc: basics
slug: 15-testing-strategy
part: 3
tags: [testing-strategy, code-coverage, risk-based-testing, test-pyramid, ci-cd]
versions: "Python 3.15, pytest 9, pytest-cov 7"
status: draft
updated: 2026-12-16
---

# Testing strategy: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Testing fundamentals](../01-testing-basics/overview.en.md), [Integration tests](../06-integration-tests/overview.en.md) · **Time:** ~2 h

The module is about turning a set of techniques into a plan for a project. The output is copied from a run: pytest 9 and pytest-cov 7 on Python 3.15.

## Coverage shows the gaps

`billing.py`:

```python
def charge(amount: int, currency: str) -> str:
    if currency not in ("EUR", "USD"):
        raise ValueError("unsupported currency")
    if amount > 10_000:
        return "needs approval"
    return "charged"
```

```python
from billing import charge


def test_charged():
    assert charge(10, "EUR") == "charged"
```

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

The refusal and approval lines are not executed. These are what to write next: they are the most dangerous branches.

## Spreading by risk

```python
# likelihood and impact from 1 to 5, agreed by the team
AREAS = {"payments": (3, 5), "search": (4, 2), "profile page": (2, 1), "import": (5, 4)}

for name, (likelihood, impact) in sorted(AREAS.items(), key=lambda a: -a[1][0] * a[1][1]):
    score = likelihood * impact
    level = "unit + integration + e2e" if score >= 15 else "unit + integration" if score >= 8 else "unit"
    print(f"{name:13} {score:2}  {level}")
```

```text
import        20  unit + integration + e2e
payments      15  unit + integration + e2e
search         8  unit + integration
profile page   2  unit
```

## What to remember

- Risk decides what to test
- Coverage is a torch, not a goal
- Fast first
- Incidents become tests
- The team is responsible

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [coverage.py: Branch coverage](https://coverage.readthedocs.io/en/latest/branch.html)
- [Martin Fowler: Test Coverage](https://martinfowler.com/bliki/TestCoverage.html)
- [Martin Fowler: The Practical Test Pyramid](https://martinfowler.com/articles/practical-test-pyramid.html)
- [DORA: Test automation](https://dora.dev/capabilities/test-automation/)
