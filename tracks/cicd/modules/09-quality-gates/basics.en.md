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
updated: 2026-12-28
---

# Quality gates: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [04 · Build and test in CI](../04-build-and-test/basics.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`. The example is the `shop` project from module 04 with deliberate problems.

## What this module is about

A green pipeline must mean more than "the code runs": style, obvious errors and test coverage are checked automatically and without arguments in review. Such a check that blocks a merge is called a quality gate. The module explains a linter and a formatter, a coverage threshold, the order of checks in a PR and required checks of a protected branch; the through scenario implements small versions of these checks in Python. It builds on [module 04](../04-build-and-test/basics.en.md) (a job with tests) and [module 02](../02-git-workflows/basics.en.md) (a protected branch and required checks).

By the end of the module the reader can:

- tell a linter from a formatter;
- set a coverage threshold and a "ratchet" that does not let quality fall;
- arrange checks from cheap to expensive;
- make a check required for merging.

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

## An analogy: inspection at the entrance of a workshop

An inspector at the entrance checks a pass (quick), work clothes (quick) and only then sends to a medical exam (long). If there is no pass the exam is not needed. A threshold is "not less than 80% of instructions read"; a ratchet is "not less than yesterday" so that the level only grows.

```mermaid
flowchart LR
  P[PR] --> F[format check: seconds]
  F --> L[lint: seconds]
  L --> U[unit tests: minutes]
  U --> I[integration: long]
  I --> M[merge allowed]
```

## A scenario: three checks and their order

`lint_unused_imports` parses the code through `ast` and finds unused imports — this is the work of a linter. `format_long_lines` checks line length — a simplified formatter. `coverage_gate` applies a threshold and a ratchet. `pipeline_minutes` compares the time to finding an error with a different order of checks. The script `gates.py` uses only the standard library (Python 3.13); real checks are performed by `ruff` and `coverage.py`:

```python
import ast

SOURCE = (
    "import os\n"
    "import sys\n"
    "\n"
    "def total(items):\n"
    "    return sum(items)  # " + "x" * 80 + "\n"
)

def lint_unused_imports(src):
    tree = ast.parse(src)
    imported = {a.asname or a.name for n in ast.walk(tree) if isinstance(n, ast.Import) for a in n.names}
    used = {n.id for n in ast.walk(tree) if isinstance(n, ast.Name)}
    return sorted(imported - used)

def format_long_lines(src, limit=88):
    return [i for i, line in enumerate(src.splitlines(), 1) if len(line) > limit]

def coverage_gate(percent, threshold, baseline=None):
    if percent < threshold:
        return f"FAIL: {percent}% < threshold {threshold}%"
    if baseline is not None and percent < baseline:
        return f"FAIL: {percent}% fell below the baseline {baseline}% (ratchet)"
    return "ok"

print("unused imports:", lint_unused_imports(SOURCE))
print("long lines:", format_long_lines(SOURCE))
print("coverage 79 / threshold 80:", coverage_gate(79, 80))
print("coverage 85 / baseline 90 :", coverage_gate(85, 80, baseline=90))
print("coverage 91 / baseline 90 :", coverage_gate(91, 80, baseline=90))

# Ordering: cheap checks first give feedback sooner and waste fewer minutes.
def pipeline_minutes(gates, failing):
    spent = 0
    for name, minutes in gates:
        spent += minutes
        if name == failing:
            return spent
    return spent
slow_first = [("integration", 12), ("tests", 4), ("lint", 1)]
fast_first = [("lint", 1), ("tests", 4), ("integration", 12)]
print("lint fails, slow first:", pipeline_minutes(slow_first, "lint"), "min | fast first:", pipeline_minutes(fast_first, "lint"), "min")
```

```text
unused imports: ['os', 'sys']
long lines: [5]
coverage 79 / threshold 80: FAIL: 79% < threshold 80%
coverage 85 / baseline 90 : FAIL: 85% fell below the baseline 90% (ratchet)
coverage 91 / baseline 90 : ok
lint fails, slow first: 17 min | fast first: 1 min
```

### Walkthrough

- The linter found `os` and `sys`: they are imported but not used. A linter looks for probable errors and bad practices while a formatter only brings the look to one form: the found fifth line is longer than 88 characters.
- Coverage: 79% with a threshold of 80% is a failure. The second case is more interesting: 85% is above the threshold of 80% but below the achieved 90% — the ratchet rejects the change because coverage fell. So the threshold grows with time by itself and does not stay at the level chosen at introduction.
- Order: if the check `lint` failed then with the order "expensive first" 17 minutes pass before the answer (12 + 4 + 1) and with "cheap first" one. Quick feedback saves both the developer's time and runner resources.

## When to use what

| Check | Suits | Does not suit, better |
|---|---|---|
| a formatter in CI (`--check`) | one style without arguments | formats locally: a pre-commit hook suffices |
| a linter | typical errors, unused names | design decisions: human review |
| a coverage threshold | protection from falling tests | a "100%" goal: it encourages empty tests |
| a coverage ratchet | gradual growth in an old project | a new project with a high threshold at once |

Comparison: coverage measures which lines were executed and not checked so it complements but does not replace good tests; mutation testing is used to evaluate the quality of tests. Security check sets are in [pipeline security](../14-pipeline-security/basics.en.md).

## Try it yourself

1. Change the threshold in `coverage_gate(79, 70)`. What is returned?
2. Remove the import `sys` from `SOURCE`. What will the linter find?
3. Why is "100% coverage" a bad goal?

<details>
<summary>Answers</summary>

1. `ok`: 79% is not below the threshold of 70% and the ratchet is not set.
2. Only `['os']`.
3. Coverage can be gained with tests without checks (`assert`): lines are executed but errors are not caught. A metric that has become a goal stops reflecting quality.

</details>

## Summary

- A quality gate is an automatic check that blocks a merge.
- A formatter brings the look to one form and a linter looks for probable errors.
- A coverage threshold protects from a fall and a ratchet from slow worsening.
- Cheap checks go first so that an error is found quickly.

**Next:** the change is accepted; how to mark a version and release it with a clear number is in the module [Releases and versioning](../10-releases-and-versioning/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Tests and the matrix: [04 · Build and test in CI](../04-build-and-test/overview.en.md)
- Annotations and workflow commands: [03 · GitHub Actions basics](../03-github-actions-basics/advanced.en.md#workflow-commands)

## Sources

- [Ruff: The Ruff Linter](https://docs.astral.sh/ruff/linter/)
- [Ruff: The Ruff Formatter](https://docs.astral.sh/ruff/formatter/)
- [pytest-cov: configuration](https://pytest-cov.readthedocs.io/en/latest/config.html)
- [GitHub Docs: About protected branches — required status checks](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-protected-branches/about-protected-branches#require-status-checks-before-merging)
