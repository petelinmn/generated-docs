---
title: "Exercises: testing strategy"
lang: en
track: testing
kind: module
doc: exercises
slug: 15-testing-strategy
part: 3
tags: [testing-strategy, code-coverage, risk-based-testing, test-pyramid, ci-cd]
status: draft
updated: 2026-12-16
---

# Exercises: testing strategy

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Gaps

Finish the `billing` tests up to 100% of branches.

<details><summary>Hint</summary>

Two branches.

</details>

<details><summary>Solution</summary>

```python
def test_unsupported_currency():
    with pytest.raises(ValueError):
        charge(10, "GBP")


def test_needs_approval():
    assert charge(10_001, "EUR") == "needs approval"
```

</details>

## 2. Risks

Rate three areas of your project.

<details><summary>Hint</summary>

Likelihood × impact.

</details>

<details><summary>Solution</summary>

Make a table as in `risk.py` and name the test types and CI stage for every area.

</details>

## 3. Stages

Spread the tests of your project over stages.

<details><summary>Hint</summary>

The table from advanced.

</details>

<details><summary>Solution</summary>

Fast ones on a PR, E2E and load on main or on a schedule; the PR time goal is at most 10 minutes.

</details>
