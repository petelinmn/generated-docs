---
title: "Exercises: Quality gates"
lang: en
track: cicd
kind: module
doc: exercises
slug: 09-quality-gates
part: 2
tags: [ci,quality-gates,linting,code-coverage,sast,codeql,dependabot,dependency-scanning]
versions: "GitHub Actions, ruff 0.17.6, pytest-cov 7.1, codeql-action@v4, dependency-review-action@v5, act 0.2.99"
status: draft
updated: 2026-12-04
---

# Exercises: Quality gates

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Run workflows in your own test repository or locally with act.

## 1. 🟢 Linter, formatter, tests

**Task:** a workflow with two jobs: `lint` (ruff check with annotations and ruff format in check mode, a pinned version) and `test` (pytest with a 90% coverage threshold).

**Expected result:** on the original `shop` code with the extra import — a red `lint`; with 83% coverage — a red `test`.

<details><summary>Hint</summary>

`--output-format=github`, `--check`, `--cov-fail-under`.

</details>

<details><summary>Solution</summary>

```yaml
name: Quality gates
on:
  push:
    branches: [main]
  pull_request:
permissions:
  contents: read
jobs:
  lint:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-python@v7
        with:
          python-version: "3.13"
      - run: pip install ruff==0.17.6
      - run: ruff check --output-format=github .
      - run: ruff format --check .
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-python@v7
        with:
          python-version: "3.13"
      - run: pip install -r requirements-dev.txt
      - run: pytest -q --cov=price --cov-report=term-missing --cov-fail-under=90
```

</details>

## 2. 🟡 Reach the coverage

**Task:** add a test so that the `raise ValueError` branch is covered and `ruff format --check` passes.

**Expected result:** `Required test coverage of 90% reached. Total coverage: 100.00%`, `2 files already formatted`.

<details><summary>Hint</summary>

`pytest.raises(ValueError)`; the parameter list in ruff's format.

</details>

<details><summary>Solution</summary>

```python
import pytest

from price import total


@pytest.mark.parametrize(
    "items, discount, expected",
    [
        ([(10.0, 2)], 0.0, 20.0),
        ([(10.0, 2), (5.5, 1)], 0.1, 22.95),
        ([], 0.0, 0.0),
    ],
)
def test_total(items, discount, expected):
    assert total(items, discount) == expected


def test_discount_out_of_range():
    with pytest.raises(ValueError):
        total([(10.0, 1)], 1.5)
```

</details>

## 3. 🟡 Security in PRs

**Task:** add CodeQL for Python (on PRs, pushes to `main` and weekly) and a dependency review in PRs that fails on high-severity vulnerabilities and licenses outside MIT, Apache-2.0, BSD-3-Clause and comments only on failure.

**Expected result:** no actionlint findings; minimal permissions in each workflow.

<details><summary>Hint</summary>

`security-events: write`; `fail-on-severity`, `allow-licenses`, `comment-summary-in-pr: on-failure`, `pull-requests: write`.

</details>

<details><summary>Solution</summary>

```yaml
name: CodeQL
on:
  push:
    branches: [main]
  pull_request:
  schedule:
    - cron: "0 4 * * 1"
jobs:
  analyze:
    runs-on: ubuntu-latest
    permissions:
      contents: read
      security-events: write
    steps:
      - uses: actions/checkout@v7
      - uses: github/codeql-action/init@v4
        with:
          languages: python
      - uses: github/codeql-action/analyze@v4
```

```yaml
name: Dependency review
on: pull_request
permissions:
  contents: read
  pull-requests: write
jobs:
  review:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: actions/dependency-review-action@v5
        with:
          fail-on-severity: high
          allow-licenses: MIT, Apache-2.0, BSD-3-Clause
          comment-summary-in-pr: on-failure
```

</details>

## 4. 🔴 Dependabot

**Task:** set up weekly pip updates (test tools and the linter in one PR) and actions updates (versions at least 7 days old).

**Expected result:** a `.github/dependabot.yml` file with two `updates` entries.

<details><summary>Hint</summary>

`groups.<name>.patterns`, `cooldown.default-days`.

</details>

<details><summary>Solution</summary>

```yaml
version: 2
updates:
  - package-ecosystem: pip
    directory: "/"
    schedule:
      interval: weekly
    groups:
      dev-tools:
        patterns: ["pytest*", "ruff"]
  - package-ecosystem: github-actions
    directory: "/"
    schedule:
      interval: weekly
    cooldown:
      default-days: 7
```

</details>
