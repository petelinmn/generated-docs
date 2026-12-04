---
title: "Exercises: What is CI/CD"
lang: en
track: cicd
kind: module
doc: exercises
slug: 01-what-is-cicd
part: 1
tags: [ci-cd,ci,continuous-delivery,continuous-deployment,pipeline,artifact,trunk-based-development]
versions: "GitHub Actions (actions/checkout@v7, setup-python@v7), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Exercises: What is CI/CD

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Run workflows in your own test repository or locally with act.

## 1. 🟢 A local pipeline

**Task:** write `ci.sh` for the `calc` project (linter, tests, an archive with the SHA in its name), then introduce a bug into `add` and make sure the script fails.

**Expected result:** `exit=0` with the archive `calc-<sha>.tar.gz`, after the bug — `exit=1`.

<details><summary>Hint</summary>

`set -euo pipefail`, `git rev-parse --short HEAD`.

</details>

<details><summary>Solution</summary>

```bash
#!/usr/bin/env bash
set -euo pipefail
echo "== lint";    python -m py_compile calc.py test_calc.py
echo "== test";    python -m unittest -q
echo "== package"; mkdir -p dist; tar -czf "dist/calc-$(git rev-parse --short HEAD).tar.gz" calc.py
ls dist
```

```console
$ bash ci.sh; echo "exit=$?"
…
OK
== package
calc-b6d1067.tar.gz
exit=0
$ sed -i 's/a + b/a - b/' calc.py; bash ci.sh; echo "exit=$?"
== lint
== test
…
AssertionError: -1 != 5
FAILED (failures=1)
exit=1
```

</details>

## 2. 🟡 A pipeline in GitHub Actions

**Task:** describe the same pipeline in `.github/workflows/ci.yml` for a push to `main` and pull requests, check it with actionlint and run it (on GitHub or with `act push`).

**Expected result:** `actionlint` reports nothing, job `test` is green.

<details><summary>Hint</summary>

`actions/checkout@v7`, `actions/setup-python@v7`.

</details>

<details><summary>Solution</summary>

```yaml
name: CI
on:
  push:
    branches: [main]
  pull_request:
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-python@v7
        with:
          python-version: "3.13"
      - run: python -m py_compile calc.py test_calc.py
      - run: python -m unittest -v
```

</details>

## 3. 🟡 Find the bug

**Task:** a workflow has the test step `python -m unittest -v || true`. Why is a PR with a failing test green, and how to fix it?

**Expected result:** after the fix a job with a failing test is red.

<details><summary>Hint</summary>

What does `command || true` return?

</details>

<details><summary>Solution</summary>

The step `python -m unittest -v || true` always succeeds: `|| true` turns any exit code into 0. Remove it:

```yaml
      - run: python -m unittest -v
```

</details>

## 4. 🔴 Build once

**Task:** make a workflow: job `build` creates the archive and `SHA256SUMS`, jobs `deploy-staging` and `deploy-production` download the artifact in a chain and verify the sum.

**Expected result:** both deployments print `calc-<sha>.tar.gz: OK` for the same file.

<details><summary>Hint</summary>

`needs`, `upload-artifact`/`download-artifact`; compute the sum inside `dist`. In act use `@v4` of these actions and `--artifact-server-path`.

</details>

<details><summary>Solution</summary>

```yaml
name: Release
on:
  push:
    branches: [main]
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - run: python3 -m unittest -q
      - run: |
          mkdir -p dist
          tar -czf "dist/calc-${GITHUB_SHA::7}.tar.gz" calc.py
          cd dist && sha256sum *.tar.gz | tee SHA256SUMS
      - uses: actions/upload-artifact@v7
        with:
          name: calc
          path: dist/
  deploy-staging:
    needs: build
    runs-on: ubuntu-latest
    steps:
      - uses: actions/download-artifact@v8
        with:
          name: calc
      - run: sha256sum -c SHA256SUMS && echo "deploying $(ls *.tar.gz) to staging"
  deploy-production:
    needs: deploy-staging
    runs-on: ubuntu-latest
    steps:
      - uses: actions/download-artifact@v8
        with:
          name: calc
      - run: sha256sum -c SHA256SUMS && echo "deploying $(ls *.tar.gz) to production"
```

</details>
