---
title: "Practicum: quality gates"
lang: en
track: cicd
kind: module
doc: practice
slug: 09-quality-gates
part: 2
tags: [ci,quality-gates,linting,code-coverage,sast,codeql,dependabot,dependency-scanning]
versions: "GitHub Actions, ruff 0.17.6, pytest-cov 7.1, codeql-action@v4, dependency-review-action@v5, act 0.2.99"
status: draft
updated: 2026-12-28
---

# Practicum: quality gates

🌐 [Русский](practice.ru.md) · **English**

A linter, a format check and a coverage threshold as mandatory steps, and what happens when they fail. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Docker, Git, [act](https://github.com/nektos/act) (runs workflows locally in containers) and [actionlint](https://github.com/rhysd/actionlint) (checks the YAML) are required. The first act run downloads a runner image of several gigabytes. Everything happens in a new folder; nothing is sent to GitHub.

```bash
winget install nektos.act rhysd.actionlint     # Windows; macOS: brew install act actionlint
```

```bash
act --version; actionlint -version | head -1
mkdir learn-ci09 && cd learn-ci09
export GIT_CONFIG_GLOBAL="$PWD/../gitconfig09" GIT_CONFIG_NOSYSTEM=1      # an isolated Git configuration
git config --global user.name "Ann Dev"; git config --global user.email ann@example.com
git config --global init.defaultBranch main; git config --global core.autocrlf false
git init -q shop && cd shop
printf '%s\n' '-P ubuntu-latest=catthehacker/ubuntu:act-latest' '--container-daemon-socket -' '--rm' > .actrc    # act settings; --rm removes containers of failed jobs too
```

```text
act version 0.2.99
v1.7.12
```

## Part 1. A project with flaws

```bash
mkdir -p tests .github/workflows
cat > price.py <<'EOF'
import os


def total(items, discount=0.0):
    subtotal = sum(price * qty for price, qty in items)
    return round(subtotal * (1 - discount), 2)


def shipping(amount):
    if amount >= 50:
        return 0.0
    return 4.9
EOF
cat > tests/test_price.py <<'EOF'
from price import total


def test_total():
    assert total([(10.0, 2)]) == 20.0
EOF
printf '[pytest]\npythonpath = .\n' > pytest.ini
printf 'pytest\npytest-cov\n' > requirements-dev.txt
```

## Part 2. A workflow with two gates

```bash
cat > .github/workflows/gates.yml <<'EOF'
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
      - run: pip install -q ruff==0.17.6
      - run: ruff check --output-format=concise .
      - run: ruff format --check .
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-python@v7
        with:
          python-version: "3.13"
      - run: pip install -q -r requirements-dev.txt
      - run: pytest -q --cov=price --cov-report=term-missing --cov-fail-under=90
EOF
actionlint && echo "workflow is valid"
git add . && git commit -qm "Add price and gates"
```

```text
workflow is valid
```

## Part 3. Run 1: the linter and coverage fail

```bash
act push -W .github/workflows/gates.yml 2>&1 | grep -E 'Job |Failure|F401|price\.py|TOTAL|Required|passed'
```

```text
[Quality gates/test]   | price.py       8      3    62%   10-12
[Quality gates/test]   | TOTAL          8      3    62%
[Quality gates/test]   | FAIL Required test coverage of 90% not reached. Total coverage: 62.50%
[Quality gates/test]   | 1 passed in 0.04s
[Quality gates/test]   ❌  Failure - Main pytest -q --cov=price --cov-report=term-missing --cov-fail-under=90 [1.0258595s]
[Quality gates/test] 🏁  Job failed
[Quality gates/lint]   | price.py:1:8: F401 [*] `os` imported but unused
[Quality gates/lint]   ❌  Failure - Main ruff check --output-format=concise . [451.6713ms]
[Quality gates/lint] 🏁  Job failed
Error: Job 'lint' failed
```

## Part 4. Run 2: the fixes

```bash
sed -i '1,3{/^import os$/d;/^$/d}' price.py
cat >> tests/test_price.py <<'EOF'


def test_shipping():
    from price import shipping

    assert shipping(50) == 0.0
    assert shipping(10) == 4.9
EOF
git commit -qam "Fix lint and cover shipping"
act push -W .github/workflows/gates.yml 2>&1 | grep -E 'Job |Failure|All checks|already formatted|TOTAL|passed'
```

```text
[Quality gates/test]   | TOTAL          7      0   100%
[Quality gates/test]   | 2 passed in 0.06s
[Quality gates/test] 🏁  Job succeeded
[Quality gates/lint]   | All checks passed!
[Quality gates/lint]   | 2 files already formatted
[Quality gates/lint] 🏁  Job succeeded
```

**Check:** both jobs are green. For this to block merging on GitHub, add the job names `lint` and `test` to the required checks of the branch rule.

## Cleaning up

```bash
cd ../.. && rm -rf learn-ci09 gitconfig09
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
