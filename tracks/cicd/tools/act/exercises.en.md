---
title: "Exercises: act"
lang: en
track: cicd
kind: library
doc: exercises
slug: act
part: 2
tags: [cicd, act, github-actions, local-testing, docker]
versions: "act 0.2.99"
status: draft
updated: 2026-12-07
---

# Exercises: act

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Skip publishing

**Task:** write a job with a step that does not run locally.

**Expected result:** the log shows only the local step.

<details><summary>Hint</summary>

`env.ACT`.

</details>

<details><summary>Solution</summary>

`.github/workflows/ex.yml`:

```yaml
on: push
jobs:
  d:
    runs-on: ubuntu-latest
    steps:
      - run: echo "build"
      - run: echo "upload"
        if: ${{ !env.ACT }}
```

```console
$ act push
[ex.yml/d] ⭐ Run Set up job
[ex.yml/d]   ✅  Success - Set up job
[ex.yml/d] ⭐ Run Main echo "build"
[ex.yml/d]   | build
[ex.yml/d]   ✅  Success - Main echo "build" [134.0726ms]
[ex.yml/d] ⭐ Run Complete job
[ex.yml/d]   ✅  Success - Complete job
[ex.yml/d] 🏁  Job succeeded
```

</details>

## 2. A manual input

**Task:** run workflow_dispatch with your value.

**Expected result:** the value in the output.

<details><summary>Hint</summary>

`--input`.

</details>

<details><summary>Solution</summary>

`.github/workflows/ex.yml`:

```yaml
on:
  workflow_dispatch:
    inputs:
      env:
        type: string
        default: dev
jobs:
  d:
    runs-on: ubuntu-latest
    steps:
      - run: echo "deploy to $TARGET"
        env:
          TARGET: ${{ inputs.env }}
```

```console
$ act workflow_dispatch --input env=staging
[ex.yml/d] ⭐ Run Set up job
[ex.yml/d]   ✅  Success - Set up job
[ex.yml/d] ⭐ Run Main echo "deploy to $TARGET"
[ex.yml/d]   | deploy to staging
[ex.yml/d]   ✅  Success - Main echo "deploy to $TARGET" [131.3506ms]
[ex.yml/d] ⭐ Run Complete job
[ex.yml/d]   ✅  Success - Complete job
[ex.yml/d] 🏁  Job succeeded
```

</details>

## 3. Output between jobs

**Task:** pass a value from one job to another and check locally.

**Expected result:** the second job prints it.

<details><summary>Hint</summary>

`outputs` and `needs`.

</details>

<details><summary>Solution</summary>

`.github/workflows/ex.yml`:

```yaml
on: push
jobs:
  a:
    runs-on: ubuntu-latest
    outputs:
      v: ${{ steps.s.outputs.v }}
    steps:
      - id: s
        run: echo "v=42" >> "$GITHUB_OUTPUT"
  b:
    needs: a
    runs-on: ubuntu-latest
    steps:
      - run: echo "got $V"
        env:
          V: ${{ needs.a.outputs.v }}
```

```console
$ act push
[ex.yml/a] ⭐ Run Set up job
[ex.yml/a]   ✅  Success - Set up job
[ex.yml/a] ⭐ Run Main echo "v=42" >> "$GITHUB_OUTPUT"
[ex.yml/a]   ✅  Success - Main echo "v=42" >> "$GITHUB_OUTPUT" [135.0169ms]
[ex.yml/a] ⭐ Run Complete job
[ex.yml/a]   ✅  Success - Complete job
[ex.yml/a] 🏁  Job succeeded
[ex.yml/b] ⭐ Run Set up job
[ex.yml/b]   ✅  Success - Set up job
[ex.yml/b] ⭐ Run Main echo "got $V"
[ex.yml/b]   | got 42
[ex.yml/b]   ✅  Success - Main echo "got $V" [126.2857ms]
[ex.yml/b] ⭐ Run Complete job
[ex.yml/b]   ✅  Success - Complete job
[ex.yml/b] 🏁  Job succeeded
```

</details>
