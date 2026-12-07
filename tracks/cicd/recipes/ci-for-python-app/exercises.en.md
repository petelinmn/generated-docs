---
title: "Exercises: CI for a Python project"
lang: en
track: cicd
kind: recipe
doc: exercises
slug: ci-for-python-app
part: 2
tags: [cicd, github-actions, python, uv, pytest, ruff]
versions: "uv 0.13.13, Python 3.15 and 3.14, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Exercises: CI for a Python project

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. A coverage threshold

**Task:** make the run fail at a 100% threshold.

**Expected result:** exit code 1 and a threshold message.

<details><summary>Hint</summary>

`--cov-fail-under`.

</details>

<details><summary>Solution</summary>

```console
$ uv run pytest -q --cov=pricing --cov-fail-under=100
TOTAL                         4      1      2      1    67%
FAIL Required test coverage of 100% not reached. Total coverage: 66.67%
2 passed in 0.07s
$ echo $?
1
```

</details>

## 2. An empty selection

**Task:** run pytest with a filter that matches nothing.

**Expected result:** exit code 5.

<details><summary>Hint</summary>

`-k`.

</details>

<details><summary>Solution</summary>

```console
$ uv run pytest -q -k absent
2 deselected in 0.01s
$ echo $?
5
```

</details>

## 3. Three versions

**Task:** a workflow with a three-version matrix that does not cancel the others when one fails.

**Expected result:** no actionlint findings.

<details><summary>Hint</summary>

`fail-fast`.

</details>

<details><summary>Solution</summary>

`.github/workflows/ci.yml`:

```yaml
on: pull_request
jobs:
  test:
    strategy:
      fail-fast: false
      matrix:
        python: ['3.13', '3.14', '3.15']
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: astral-sh/setup-uv@v10.4.2
        with:
          python-version: ${{ matrix.python }}
      - run: uv run --locked pytest
```

</details>
