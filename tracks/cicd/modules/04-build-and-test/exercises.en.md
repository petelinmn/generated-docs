---
title: "Exercises: Build and test in CI"
lang: en
track: cicd
kind: module
doc: exercises
slug: 04-build-and-test
part: 1
tags: [ci,github-actions,matrix,caching,artifacts,test-reports,pytest]
versions: "GitHub Actions (setup-python@v7, cache@v6, upload-artifact@v7, download-artifact@v8), Python 3.12–3.14, pytest 9.2, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Exercises: Build and test in CI

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Run workflows in your own test repository or locally with act.

## 1. 🟢 CI for a pytest project

**Task:** write a workflow for the `shop` project: Python 3.12 and 3.13, a pip cache, tests with a JUnit report, coverage only on 3.13, the report saved as an artifact even when tests fail.

**Expected result:** two jobs, `3 passed` in both, a coverage table only in 3.13, artifacts `report-3.12` and `report-3.13`.

<details><summary>Hint</summary>

`include` with a `coverage` flag, `if: always()` on the upload.

</details>

<details><summary>Solution</summary>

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

For act replace `upload-artifact@v7` with `@v4` and run with `--artifact-server-path`.

</details>

## 2. 🟡 A matrix with exclusions

**Task:** a `python × db` matrix (3.12, 3.13 × sqlite, postgres) without `3.12 + postgres`; the `3.13 + postgres` combination is marked experimental and may fail; add a separate `3.14 + sqlite` combination.

**Expected result:** four jobs: `3.12 sqlite`, `3.13 sqlite`, `3.13 postgres experimental=true`, `3.14 sqlite`.

<details><summary>Hint</summary>

`exclude`, `include`, `continue-on-error` with an expression.

</details>

<details><summary>Solution</summary>

```yaml
name: Matrix
on: workflow_dispatch
jobs:
  test:
    runs-on: ubuntu-latest
    strategy:
      matrix:
        python: ["3.12", "3.13"]
        db: [sqlite, postgres]
        exclude:
          - python: "3.12"
            db: postgres
        include:
          - python: "3.13"
            db: postgres
            experimental: true
          - python: "3.14"
            db: sqlite
    continue-on-error: ${{ matrix.experimental == true }}
    steps:
      - run: echo "python=${{ matrix.python }} db=${{ matrix.db }} experimental=${{ matrix.experimental }}"
```

</details>

## 3. 🟡 A cache with partial restore

**Task:** cache the `~/.cache/demo` folder by the hash of `requirements-dev.txt` with a fallback prefix; the cache fill step must run on a miss and on a partial restore.

**Expected result:** run 1 — `cache-hit=` and `filled cache`; run 2 — `cache-hit=true`, the step is skipped; after changing the file — `cache-hit=false` and `filled cache`.

<details><summary>Hint</summary>

Compare with `'true'`, not with `'false'`.

</details>

<details><summary>Solution</summary>

```yaml
name: Cache
on: workflow_dispatch
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - id: cache
        uses: actions/cache@v6
        with:
          path: ~/.cache/demo
          key: deps-${{ runner.os }}-${{ hashFiles('requirements-dev.txt') }}
          restore-keys: |
            deps-${{ runner.os }}-
      - run: echo "cache-hit=${{ steps.cache.outputs.cache-hit }}"
      - if: steps.cache.outputs.cache-hit != 'true'
        run: mkdir -p ~/.cache/demo && date -u +%s > ~/.cache/demo/stamp && echo "filled cache"
```

</details>

## 4. 🔴 Build and verify in different jobs

**Task:** job `build` creates `dist/app.txt`, job `verify` on another machine prints its contents.

**Expected result:** `verify` prints `app v1`.

<details><summary>Hint</summary>

`needs`, `upload-artifact`, `download-artifact` with the same `name`.

</details>

<details><summary>Solution</summary>

```yaml
name: Pass
on: workflow_dispatch
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - run: mkdir -p dist && echo "app v1" > dist/app.txt
      - uses: actions/upload-artifact@v7
        with:
          name: dist
          path: dist/
  verify:
    needs: build
    runs-on: ubuntu-latest
    steps:
      - uses: actions/download-artifact@v8
        with:
          name: dist
          path: dist
      - run: cat dist/app.txt
```

</details>
