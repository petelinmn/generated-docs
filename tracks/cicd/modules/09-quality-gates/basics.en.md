---
title: "Quality gates: basics"
lang: en
track: cicd
kind: module
doc: basics
slug: 09-quality-gates
part: 2
tags: [ci,quality-gates,linting,code-coverage,sast,codeql,dependabot,dependency-scanning]
versions: "GitHub Actions, ruff 0.17.6, pytest-cov 7.1, codeql-action@v4, dependency-review-action@v5, act 0.2.99"
status: draft
updated: 2026-12-04
---

# Quality gates: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [04 · Build and test in CI](../04-build-and-test/basics.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`. The example is the `shop` project from module 04 with deliberate problems.

## What a quality gate is

A gate is a job that fails if a change does not meet a rule. A red job by itself forbids nothing: blocking comes from a **required status check** in branch protection or a ruleset ([02 · Git for CI/CD](../02-git-workflows/advanced.en.md#branch-protection)). The name of the required check is the job name (`lint`, `test`).

## A linter and a formatter

The starting state: `price.py` has an extra import, the tests lack a blank line between third-party and own imports, coverage falls short.

```python
# price.py
import os


def total(items, discount=0.0):
    """Sum price * qty for (price, qty) pairs and apply a discount."""
    if not 0 <= discount < 1:
        raise ValueError("discount must be in [0, 1)")
    subtotal = sum(price * qty for price, qty in items)
    return round(subtotal * (1 - discount), 2)
```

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

```console
$ act push -W .github/workflows/gates.yml        # run 1
[Quality gates/lint]   ❗  ::error title=ruff (F401),file=…/price.py,line=1,col=8,endLine=1,endColumn=10::price.py:1:8: F401 `os` imported but unused%0A  help: Remove unused import: `os`
[Quality gates/lint]   ❗  ::error title=ruff (I001),file=…/tests/test_price.py,line=1,endLine=2::tests/test_price.py:1:1: I001 Import block is un-sorted or un-formatted%0A  help: Organize imports
[Quality gates/lint]   ❌  Failure - Main ruff check --output-format=github .
[Quality gates/test]   | Name       Stmts   Miss  Cover   Missing
[Quality gates/test]   | ----------------------------------------
[Quality gates/test]   | price.py       6      1    83%   7
[Quality gates/test]   | ----------------------------------------
[Quality gates/test]   | TOTAL          6      1    83%
[Quality gates/test]   | FAIL Required test coverage of 90% not reached. Total coverage: 83.33%
[Quality gates/test]   | 3 passed in 0.03s
[Quality gates/test]   ❌  Failure - Main pytest -q --cov=price --cov-report=term-missing --cov-fail-under=90
```

- `ruff check` is the linter: F401 (an unused import) and I001 (import order).
- `--output-format=github` prints errors as `::error file=…,line=…::` commands — on GitHub they become annotations in the PR diff.
- The ruff version is pinned: a new linter version with new rules must not suddenly break CI.

## A coverage threshold

`--cov-fail-under=90` makes the exit code non-zero if coverage is below 90%. In the first run line 7 is not covered — the `raise ValueError` branch. After removing the import and adding a test for an invalid discount:

```python
# tests/test_price.py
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

```console
$ act push -W .github/workflows/gates.yml        # run 2
[Quality gates/lint]   | 5  |
[Quality gates/lint]   |    - @pytest.mark.parametrize("items, discount, expected", [
[Quality gates/lint]   |    -     ([(10.0, 2)], 0.0, 20.0),
[Quality gates/lint]   |    -     ([(10.0, 2), (5.5, 1)], 0.1, 22.95),
[Quality gates/lint]   |    -     ([], 0.0, 0.0),
[Quality gates/lint]   |    - ])
[Quality gates/lint]   | 6  + @pytest.mark.parametrize(
[Quality gates/lint]   | 7  +     "items, discount, expected",
[Quality gates/lint]   | 8  +     [
[Quality gates/lint]   | 9  +         ([(10.0, 2)], 0.0, 20.0),
[Quality gates/lint]   | 10 +         ([(10.0, 2), (5.5, 1)], 0.1, 22.95),
[Quality gates/lint]   | 11 +         ([], 0.0, 0.0),
[Quality gates/lint]   | 12 +     ],
[Quality gates/lint]   | 13 + )
[Quality gates/lint]   | 1 file would be reformatted, 1 file already formatted
[Quality gates/lint]   ❌  Failure - Main ruff format --check .
[Quality gates/test]   | Required test coverage of 90% reached. Total coverage: 100.00%
[Quality gates/test]   | 4 passed in 0.03s
[Quality gates/test] 🏁  Job succeeded
```

The tests passed with 100% coverage, but the formatter failed: `ruff format --check` does not change files, it shows a diff and fails. That was in the tests — a hand-formatted list. After formatting (the file above is already in the right shape):

```console
$ act push -W .github/workflows/gates.yml        # run 3
[Quality gates/test]   | price.py       5      0   100%
[Quality gates/test]   | Required test coverage of 90% reached. Total coverage: 100.00%
[Quality gates/test]   | 4 passed in 0.04s
[Quality gates/test] 🏁  Job succeeded
[Quality gates/lint]   | 2 files already formatted
[Quality gates/lint] 🏁  Job succeeded
```

## The order of gates in a PR

| Check | Fast? | On every PR |
|---|---|---|
| Formatter, linter | seconds | yes |
| Unit tests + coverage | seconds to minutes | yes |
| Image build | minutes | yes, without publishing ([08 · Containers in CI](../08-containers-in-ci/basics.en.md#publishing-to-ghcr)) |
| CodeQL, dependency audit | minutes | yes + on a schedule |

## Common beginner mistakes

- ❌ The gate is not marked as required → ✅ a required status check with the job name.
- ❌ An unpinned linter version → ✅ `ruff==0.17.6` or a lock file.
- ❌ A 100% coverage threshold → ✅ slightly below the current level, raised gradually.
- ❌ `ruff format` in CI (changes files and "passes") → ✅ `ruff format --check`.
- ❌ Everything in one job → ✅ separate `lint` and `test`: you see exactly what failed.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Tests and the matrix: [04 · Build and test in CI](../04-build-and-test/overview.en.md)
- Annotations and workflow commands: [03 · GitHub Actions basics](../03-github-actions-basics/advanced.en.md#workflow-commands)

## Sources

- [Ruff: The Ruff Linter](https://docs.astral.sh/ruff/linter/)
- [Ruff: The Ruff Formatter](https://docs.astral.sh/ruff/formatter/)
- [pytest-cov: configuration](https://pytest-cov.readthedocs.io/en/latest/config.html)
- [GitHub Docs: About protected branches — required status checks](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-protected-branches/about-protected-branches#require-status-checks-before-merging)
