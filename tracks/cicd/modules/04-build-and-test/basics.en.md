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
updated: 2026-12-28
---

# Build and test in CI: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [03 · GitHub Actions basics](../03-github-actions-basics/basics.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`.

## What this module is about

A library checked on only one Python version and one OS breaks for users on others; and installing dependencies on every run wastes minutes. The module shows a typical CI job for a Python project, a version matrix and a dependency cache; the through scenario models matrix expansion (`include`, `exclude`), a cache key by the hash of the dependency file and the behavior of `fail-fast`. It builds on [module 03](../03-github-actions-basics/basics.en.md) (workflow, jobs, steps, runners).

By the end of the module the reader can:

- write a job that installs dependencies and runs tests;
- set a matrix of versions and OS with exclusions and additions;
- choose a cache key that changes only when dependencies change;
- explain what `fail-fast` does.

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

## An analogy: testing a product on different stands

A kettle is checked on different sockets and voltages: each combination is a separate stand (a matrix). Not all combinations are needed: for some countries the kettle is not sold (`exclude`) and one experimental stand is added separately (`include`). A prepared set of tools lies in a warehouse (a cache) and is taken as long as the list has not changed.

```mermaid
flowchart TD
  M[matrix: os x python] --> J1[ubuntu 3.12]
  M --> J2[ubuntu 3.13]
  M --> J3[windows 3.13]
  J1 --> C{cache key hit?}
  C -->|yes| R[restore]
  C -->|no| I[install + save]
```

## A scenario: a matrix and a cache

`expand` expands a matrix as a Cartesian product, removes combinations from `exclude` and adds `include`. The function `restore_or_install` builds a key from the hash of the dependency file and imitates a cache hit or miss. `run_matrix` shows `fail-fast` in a simplified sequential model: on real GitHub jobs run in parallel and on a failure the others are cancelled. The script `matrix.py` uses only the standard library (Python 3.13):

```python
import hashlib
from itertools import product

def expand(matrix, exclude=(), include=()):
    """Expand a build matrix like GitHub Actions: product, minus exclude, plus include."""
    keys = list(matrix)
    jobs = [dict(zip(keys, combo)) for combo in product(*matrix.values())]
    jobs = [j for j in jobs if not any(all(j.get(k) == v for k, v in e.items()) for e in exclude)]
    return jobs + list(include)

m = {"os": ["ubuntu", "windows"], "python": ["3.12", "3.13", "3.14"]}
jobs = expand(m, exclude=[{"os": "windows", "python": "3.12"}], include=[{"os": "ubuntu", "python": "3.15", "experimental": True}])
print(len(jobs), "jobs:")
for j in jobs: print(" ", j)

# Cache: the key is a hash of the lock file, so it changes only when dependencies change.
cache = {}
def restore_or_install(lockfile_text, os_name):
    key = f"{os_name}-pip-" + hashlib.sha256(lockfile_text.encode()).hexdigest()[:8]
    if key in cache:
        return key, "hit (install skipped)"
    cache[key] = "installed packages"
    return key, "miss (install, then save)"
req = "pytest==8.3.0\npytest-cov==5.0.0\n"
for text in (req, req, req + "ruff==0.6.0\n"):
    print(restore_or_install(text, "ubuntu"))
print("other OS:", restore_or_install(req, "windows"))

# fail-fast: stop the rest of the matrix on first failure (default true)
def run_matrix(jobs, broken, fail_fast):
    done, cancelled = [], []
    failed = False
    for j in jobs:
        if failed and fail_fast:
            cancelled.append((j["os"], j["python"])); continue
        ok = (j["os"], j["python"]) != broken
        done.append(((j["os"], j["python"]), "ok" if ok else "FAIL"))
        failed = failed or not ok
    return len(done), len(cancelled)
print("fail-fast true:", run_matrix(jobs, ("ubuntu", "3.13"), True), "| false:", run_matrix(jobs, ("ubuntu", "3.13"), False))
```

```text
6 jobs:
  {'os': 'ubuntu', 'python': '3.12'}
  {'os': 'ubuntu', 'python': '3.13'}
  {'os': 'ubuntu', 'python': '3.14'}
  {'os': 'windows', 'python': '3.13'}
  {'os': 'windows', 'python': '3.14'}
  {'os': 'ubuntu', 'python': '3.15', 'experimental': True}
('ubuntu-pip-962e2145', 'miss (install, then save)')
('ubuntu-pip-962e2145', 'hit (install skipped)')
('ubuntu-pip-5dc4a34c', 'miss (install, then save)')
other OS: ('windows-pip-962e2145', 'miss (install, then save)')
fail-fast true: (2, 4) | false: (6, 0)
```

### Walkthrough

- The matrix: 2 OS × 3 versions = 6 combinations, minus the excluded pair `windows`/`3.12` makes 5, plus the added experimental one makes 6 jobs. The `include` entry may add its own fields (`experimental`) that other jobs lack.
- The cache: the first run is a miss and an install, the second with the same file is a hit (`hit`) and adding `ruff` changes the hash and the key (`5dc4a34c`) so the cache is updated. The key includes the OS: on Windows the same file does not use the Ubuntu cache (`miss`) because binary packages differ.
- `fail-fast`: when enabled after the first error the other 4 jobs are cancelled (`(2, 4)`), when disabled all 6 are executed (`(6, 0)`). Disabling is useful when the whole list of failures by version is needed.

## When to use what

| Technique | Suits | Does not suit, better |
|---|---|---|
| a version matrix | a library for several language versions and OS | an application that runs in one container |
| `exclude` / `include` | remove the impossible, add the experimental | many exclusions: simplify the matrix |
| a dependency cache | installation takes noticeable time | dependencies install in seconds |
| `fail-fast: false` | a full report on the matrix is needed | saving minutes matters more |

Comparison: a cache reduces time but does not guarantee reproducibility; pinned versions (a lock file) and a build container give accuracy and a cache gives speed. More on containers is in [module 08](../08-containers-in-ci/basics.en.md) and on speed in [module 17](../17-performance-and-monorepos/basics.en.md).

## Try it yourself

1. Add `ubuntu`/`3.14` to `exclude` as well. How many jobs remain?
2. What happens to the cache if the key does not include the hash of the dependency file?
3. When is `fail-fast: false` justified?

<details>
<summary>Answers</summary>

1. Five: 6 minus one more combination.
2. The key does not change when dependencies change so the cache keeps a stale set of packages and the build uses old versions until the cache is cleared.
3. When one failure does not allow judging the others (different OS, versions): a full list of problematic combinations is needed.

</details>

## Summary

- A matrix checks a project on several OS and versions with one description.
- `exclude` removes impossible combinations and `include` adds special ones.
- A cache key is built from the hash of the dependency file and the OS.
- `fail-fast` cancels the other jobs after the first failure.

**Next:** step syntax has been used minimally so far; expressions, contexts and environment variables are in the module [Workflow syntax](../05-workflow-syntax/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [03 · GitHub Actions basics](../03-github-actions-basics/overview.en.md)

## Sources

- [GitHub Docs: Building and testing Python](https://docs.github.com/en/actions/tutorials/build-and-test-code/python)
- [GitHub Docs: Running variations of jobs in a workflow](https://docs.github.com/en/actions/how-tos/write-workflows/choose-what-workflows-do/run-job-variations)
- [GitHub Docs: Workflow artifacts](https://docs.github.com/en/actions/concepts/workflows-and-actions/workflow-artifacts)
- [actions/setup-python: caching packages](https://github.com/actions/setup-python#caching-packages-dependencies)
- [actions/upload-artifact](https://github.com/actions/upload-artifact)
