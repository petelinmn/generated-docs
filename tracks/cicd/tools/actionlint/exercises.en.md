---
title: "Exercises: actionlint"
lang: en
track: cicd
kind: library
doc: exercises
slug: actionlint
part: 2
tags: [cicd, actionlint, github-actions, static-analysis, linting]
versions: "actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Exercises: actionlint

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Find the typo

**Task:** the workflow says `step:` instead of `steps:`. Read the messages.

**Expected result:** an unknown key and missing `steps`.

<details><summary>Hint</summary>

two errors from one cause.

</details>

<details><summary>Solution</summary>

`.github/workflows/ci.yml`:

```yaml
on: push
jobs:
  build:
    runs-on: ubuntu-latest
    step:
      - run: echo
```

```console
$ actionlint
.github/workflows/ci.yml:3:3: "steps" section is missing in job "build" [syntax-check]
  |
3 |   build:
  |   ^~~~~~
.github/workflows/ci.yml:5:5: unexpected key "step" for "job" section. expected one of "concurrency", "container", "continue-on-error", "defaults", "env", "environment", "if", "name", "needs", "outputs", "permissions", "runs-on", "secrets", "services", "snapshot", "steps", "strategy", "timeout-minutes", "uses", "with" [syntax-check]
  |
5 |     step:
  |     ^~~~~
```

</details>

## 2. Fix the condition

**Task:** write a step that runs only on `main`, with no findings.

**Expected result:** empty output.

<details><summary>Hint</summary>

without `${{ }}`.

</details>

<details><summary>Solution</summary>

`.github/workflows/ci.yml`:

```yaml
on: push
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - run: echo release
        if: github.ref == 'refs/heads/main'
```

```console
$ actionlint
```

</details>

## 3. Pass an output

**Task:** connect two jobs through an output with no findings.

**Expected result:** empty output.

<details><summary>Hint</summary>

`id`, `outputs`, `needs`.

</details>

<details><summary>Solution</summary>

`.github/workflows/ci.yml`:

```yaml
on: push
jobs:
  build:
    runs-on: ubuntu-latest
    outputs:
      version: ${{ steps.v.outputs.version }}
    steps:
      - id: v
        run: echo "version=1.0" >> "$GITHUB_OUTPUT"
  deploy:
    needs: build
    runs-on: ubuntu-latest
    steps:
      - run: echo "$VERSION"
        env:
          VERSION: ${{ needs.build.outputs.version }}
```

```console
$ actionlint
```

</details>
