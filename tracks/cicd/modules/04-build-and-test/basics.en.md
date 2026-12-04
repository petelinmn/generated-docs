---
title: "Build and test in CI: basics"
lang: en
track: cicd
kind: module
doc: basics
slug: 04-build-and-test
part: 1
tags: [ci,github-actions,matrix,caching,artifacts,test-reports,pytest]
versions: "GitHub Actions (setup-python@v7, cache@v6, upload-artifact@v7, download-artifact@v8), Python 3.12–3.14, pytest 9.2, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Build and test in CI: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [03 · GitHub Actions basics](../03-github-actions-basics/basics.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`.

## The example project

A small Python project with an order total function and pytest tests:

```text
shop/
├── .github/workflows/build.yml
├── price.py
├── pytest.ini              # [pytest] pythonpath = .
├── requirements-dev.txt    # pytest, pytest-cov
└── tests/test_price.py
```

```python
# price.py
def total(items, discount=0.0):
    """Sum price * qty for (price, qty) pairs and apply a discount."""
    subtotal = sum(price * qty for price, qty in items)
    return round(subtotal * (1 - discount), 2)
```

```python
# tests/test_price.py
import pytest
from price import total


@pytest.mark.parametrize("items, discount, expected", [
    ([(10.0, 2)], 0.0, 20.0),
    ([(10.0, 2), (5.5, 1)], 0.1, 22.95),
    ([], 0.0, 0.0),
])
def test_total(items, discount, expected):
    assert total(items, discount) == expected
```

## A typical CI job

```yaml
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
      - run: pip install -r requirements-dev.txt
      - run: pytest -q --junitxml=report-${{ matrix.python }}.xml
      - if: matrix.coverage
        run: pytest -q --cov=price --cov-report=term
      - if: always()
        uses: actions/upload-artifact@v7
        with:
          name: report-${{ matrix.python }}
          path: report-${{ matrix.python }}.xml
          retention-days: 7
```

| Step | Why |
|---|---|
| `actions/checkout@v7` | the repository code in the working folder |
| `actions/setup-python@v7` | the needed Python version; `cache: pip` caches downloaded packages by the hash of `cache-dependency-path` |
| `pip install -r requirements-dev.txt` | dependencies come from a file in the repository, not "whatever is on the machine" |
| `pytest -q --junitxml=…` | tests and a report in JUnit XML format |
| `if: matrix.coverage` | coverage is computed only in one matrix combination |
| `if: always()` + `upload-artifact` | the report is saved even when tests fail |

Two more job-level settings:

- `timeout-minutes: 15` — a hung test will not hold the runner for 6 hours (the default limit is 360 minutes).
- `defaults.run.shell: bash` — enables `pipefail` (see [03 · GitHub Actions basics](../03-github-actions-basics/expert.en.md#gotchas)).

```console
$ act push -W .github/workflows/build.yml --artifact-server-path ../artifacts
[Build and test/test-2]   | Successfully set up CPython (3.13.18)
[Build and test/test-2]   | Cache restored from key: setup-python-linux-x64-26.04-ubuntu-python-3.13.18-pip-5529…
[Build and test/test-2]   | 3 passed in 0.02s
[Build and test/test-2]   ✅  Success - Main pytest -q --junitxml=report-3.13.xml
[Build and test/test-2]   | Name       Stmts   Miss  Cover
[Build and test/test-2]   | ------------------------------
[Build and test/test-2]   | price.py       3      0   100%
[Build and test/test-2]   | ------------------------------
[Build and test/test-2]   | TOTAL          3      0   100%
[Build and test/test-2]   | Artifact report-3.13 has been successfully uploaded! Final size is 377 bytes. …
[Build and test/test-1]   | Successfully set up CPython (3.12.16)
[Build and test/test-1]   | 3 passed in 0.02s
[Build and test/test-1] 🏁  Job succeeded
[Build and test/test-2] 🏁  Job succeeded
```

In the log: version 3.12 was downloaded, 3.13 came from the tool cache, the pip cache was restored, the tests passed, coverage was computed only for 3.13. For the act run `upload-artifact@v7` was replaced with `@v4` and the `--artifact-server-path` flag: newer versions do not work in act 0.2.99 (see [01 · What is CI/CD](../01-what-is-cicd/expert.en.md#gotchas)).

## A version matrix

```yaml
strategy:
  matrix:
    python: ["3.12", "3.13"]
```

- Each value creates a separate job: `test (3.12)` and `test (3.13)` in the UI.
- The value is available as `${{ matrix.python }}` in `with`, `run`, `if`, the artifact name.
- Several keys give a Cartesian product: 2 versions × 2 OSes = 4 jobs.
- Versions as strings: YAML turns an unquoted `3.10` into `3.1` (see [03 · GitHub Actions basics](../03-github-actions-basics/expert.en.md#310-becomes-31)).

## A dependency cache

The simplest way is the cache built into `setup-*`:

| Action | Parameter | What is cached |
|---|---|---|
| `actions/setup-python@v7` | `cache: pip` (or `pipenv`, `poetry`) | the pip download cache |
| `actions/setup-node@v7` | `cache: npm` (or `yarn`, `pnpm`) | the package manager cache |
| `actions/setup-dotnet@v6` | `cache: true` | NuGet packages |

The first run reports `pip cache is not found` and saves the cache at the end of the job, later ones — `Cache restored from key: …`. The key includes the OS, the Python version and the dependency file hash: change `requirements-dev.txt` — get a new cache.

## Artifacts

An artifact is files saved by a run: test reports, a built package, logs. They are downloaded from the run page or passed to the next job.

| `upload-artifact@v7` parameter | Meaning |
|---|---|
| `name` | the artifact name; unique within a run |
| `path` | files, a folder or glob patterns |
| `retention-days` | how many days to keep it (1–90, default 90) |
| `if-no-files-found` | `warn` (default), `error` or `ignore` |

A cache and an artifact are easy to confuse:

| | Cache | Artifact |
|---|---|---|
| What for | to speed up future runs | to keep this run's result |
| What is inside | dependencies, intermediate files | builds, reports, logs |
| Guarantee | none: it may be evicted | kept for the set period |
| Who reads it | future runs | people and other jobs |

## Reproducible dependency installation

- Python: `pip install -r requirements.txt` with pinned versions or a lock file (`uv.lock`, `poetry.lock`).
- Node.js: `npm ci` — strictly from `package-lock.json`, fails if it disagrees with `package.json`.
- .NET: `dotnet restore` with `packages.lock.json` and `--locked-mode`.

Without pinned versions today's green run can turn red tomorrow without a single change in the code.

## Common beginner mistakes

- ❌ A matrix of unquoted versions `[3.10, 3.11]` → ✅ `["3.10", "3.11"]`.
- ❌ Uploading a report without `if: always()` → ✅ the report is lost exactly on failure.
- ❌ One artifact name in all matrix jobs → ✅ `report-${{ matrix.python }}`.
- ❌ Caching the whole `node_modules`/`.venv` under a key without the lock-file hash → ✅ the package manager cache with the hash in the key.
- ❌ No `timeout-minutes` → ✅ a hang costs up to 6 hours of runner minutes.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [03 · GitHub Actions basics](../03-github-actions-basics/overview.en.md)

## Sources

- [GitHub Docs: Building and testing Python](https://docs.github.com/en/actions/tutorials/build-and-test-code/python)
- [GitHub Docs: Running variations of jobs in a workflow](https://docs.github.com/en/actions/how-tos/write-workflows/choose-what-workflows-do/run-job-variations)
- [GitHub Docs: Workflow artifacts](https://docs.github.com/en/actions/concepts/workflows-and-actions/workflow-artifacts)
- [actions/setup-python: caching packages](https://github.com/actions/setup-python#caching-packages-dependencies)
- [actions/upload-artifact](https://github.com/actions/upload-artifact)
