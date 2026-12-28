---
title: "Practicum: build and test"
lang: en
track: cicd
kind: module
doc: practice
slug: 04-build-and-test
part: 1
tags: [ci,github-actions,matrix,caching,artifacts,test-reports,pytest]
versions: "GitHub Actions (setup-python@v7, cache@v6, upload-artifact@v7, download-artifact@v8), Python 3.12–3.14, pytest 9.2, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Practicum: build and test

🌐 [Русский](practice.ru.md) · **English**

A matrix of Python versions, tests with a report, coverage and artifacts. A local artifact server replaces the GitHub storage. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Docker, Git, [act](https://github.com/nektos/act) (runs workflows locally in containers) and [actionlint](https://github.com/rhysd/actionlint) (checks the YAML) are required. The first act run downloads a runner image of several gigabytes. Everything happens in a new folder; nothing is sent to GitHub.

```bash
winget install nektos.act rhysd.actionlint     # Windows; macOS: brew install act actionlint
```

```bash
act --version; actionlint -version | head -1
mkdir learn-ci04 && cd learn-ci04
export GIT_CONFIG_GLOBAL="$PWD/../gitconfig04" GIT_CONFIG_NOSYSTEM=1      # an isolated Git configuration
git config --global user.name "Ann Dev"; git config --global user.email ann@example.com
git config --global init.defaultBranch main; git config --global core.autocrlf false
git init -q shop && cd shop
printf '%s\n' '-P ubuntu-latest=catthehacker/ubuntu:act-latest' '--container-daemon-socket -' '--rm' > .actrc    # act settings; --rm removes containers of failed jobs too
```

```text
act version 0.2.99
v1.7.12
```

## Part 1. The project

```bash
mkdir -p tests .github/workflows
cat > price.py <<'EOF'
def total(items, discount=0.0):
    """Sum price * qty for (price, qty) pairs and apply a discount."""
    subtotal = sum(price * qty for price, qty in items)
    return round(subtotal * (1 - discount), 2)
EOF
cat > tests/test_price.py <<'EOF'
import pytest
from price import total


@pytest.mark.parametrize("items, discount, expected", [
    ([(10.0, 2)], 0.0, 20.0),
    ([(10.0, 2), (5.5, 1)], 0.1, 22.95),
    ([], 0.0, 0.0),
])
def test_total(items, discount, expected):
    assert total(items, discount) == expected
EOF
printf '[pytest]\npythonpath = .\n' > pytest.ini
printf 'pytest\npytest-cov\n' > requirements-dev.txt
```

## Part 2. A workflow with a matrix

```bash
cat > .github/workflows/build.yml <<'EOF'
name: Build and test
on:
  push:
    branches: [main]
  pull_request:
defaults:
  run:
    shell: bash
jobs:
  test:
    runs-on: ubuntu-latest
    timeout-minutes: 15
    strategy:
      fail-fast: false
      matrix:
        python: ["3.12", "3.13"]
        include:
          - python: "3.13"
            coverage: true
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-python@v7
        with:
          python-version: ${{ matrix.python }}
          cache: pip
          cache-dependency-path: requirements-dev.txt
      - run: pip install -q -r requirements-dev.txt
      - run: pytest -q --junitxml=report-${{ matrix.python }}.xml
      - if: matrix.coverage
        run: pytest -q --cov=price --cov-report=term
      - if: always()
        uses: actions/upload-artifact@v7
        with:
          name: report-${{ matrix.python }}
          path: report-${{ matrix.python }}.xml
          retention-days: 7
EOF
actionlint && echo "workflow is valid"
sed -i 's/upload-artifact@v7/upload-artifact@v4/' .github/workflows/build.yml     # only for act: it cannot serve newer versions, keep @v7 on GitHub
git add . && git commit -qm "Add price and CI"
```

```text
workflow is valid
```

## Part 3. Running and artifacts

```bash
act push --artifact-server-path ../artifacts 2>&1 | grep -E 'Job |Failure|passed|failed|TOTAL|^\S+ +\| price'
find ../artifacts -type f | sed 's|^\.\./artifacts/||' | sort
```

```text
[Build and test/test-2]   | 3 passed in 0.02s
[Build and test/test-2]   | TOTAL          3      0   100%
[Build and test/test-2]   | 3 passed in 0.05s
[Build and test/test-2] 🏁  Job succeeded
[Build and test/test-1]   | 3 passed in 0.02s
[Build and test/test-1] 🏁  Job succeeded
1/report-3.12/report-3.12.zip
1/report-3.13/report-3.13.zip
```

## Part 4. A failing test

```bash
sed -i 's/(1 - discount)/(1 + discount)/' price.py && git commit -qam "Break the discount"
act push --artifact-server-path ../artifacts 2>&1 | grep -E 'Job |passed|failed|^\S+ +\| (E |FAILED)'
git revert --no-edit HEAD > /dev/null
```

```text
[Build and test/test-1]   | 1 failed, 2 passed in 0.04s
[Build and test/test-1] 🏁  Job failed
[Build and test/test-2]   | 1 failed, 2 passed in 0.03s
[Build and test/test-2] 🏁  Job failed
Error: Job 'test' failed
```

**Check:** with `fail-fast: false` both matrix versions run to the end, and the report is uploaded even when tests fail thanks to `if: always()`.

## Cleaning up

```bash
cd ../.. && rm -rf learn-ci04 gitconfig04
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
