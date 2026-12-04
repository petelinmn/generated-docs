---
title: "Exercises: GitHub Actions basics"
lang: en
track: cicd
kind: module
doc: exercises
slug: 03-github-actions-basics
part: 1
tags: [github-actions,workflow,runner,ci,yaml,github-token]
versions: "GitHub Actions (actions/checkout@v7, setup-python@v7), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Exercises: GitHub Actions basics

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Run workflows in your own test repository or locally with act.

## 1. 🟢 The first workflow

**Task:** make a workflow that runs on a push to `main` and manually with a `who` parameter, greets `who` and prints the event and branch.

**Expected result:** on push — `Hello, push!`, on a manual run with `who=Ann` — `Hello, Ann!`.

<details><summary>Hint</summary>

`workflow_dispatch.inputs`, pass the value through `env`.

</details>

<details><summary>Solution</summary>

```yaml
name: Hello
on:
  push:
    branches: [main]
  workflow_dispatch:
    inputs:
      who:
        description: Who to greet
        type: string
        default: world
jobs:
  greet:
    runs-on: ubuntu-latest
    steps:
      - name: Greet
        env:
          WHO: ${{ inputs.who }}
        run: echo "Hello, ${WHO:-push}!"
      - name: Show context
        run: |
          echo "event=$GITHUB_EVENT_NAME ref=$GITHUB_REF_NAME"
          echo "os=$RUNNER_OS ci=$CI"
```

</details>

## 2. 🟡 A job graph

**Task:** `lint` and `test` in parallel, `build` after both computes the version `1.4.<run number>`, `deploy` prints it.

**Expected result:** `act -l` shows stages 0, 0, 1, 2; `deploy` prints `deploying 1.4.N`.

<details><summary>Hint</summary>

`needs`, `$GITHUB_OUTPUT`, `jobs.<id>.outputs`.

</details>

<details><summary>Solution</summary>

```yaml
name: Graph
on: workflow_dispatch
jobs:
  lint:
    runs-on: ubuntu-latest
    steps:
      - run: echo lint
  test:
    runs-on: ubuntu-latest
    steps:
      - run: echo test
  build:
    needs: [lint, test]
    runs-on: ubuntu-latest
    outputs:
      version: ${{ steps.ver.outputs.version }}
    steps:
      - id: ver
        run: echo "version=1.4.$GITHUB_RUN_NUMBER" >> "$GITHUB_OUTPUT"
      - run: echo "built ${{ steps.ver.outputs.version }}"
  deploy:
    needs: build
    runs-on: ubuntu-latest
    steps:
      - run: echo "deploying ${{ needs.build.outputs.version }}"
```

</details>

## 3. 🟡 A failure notification

**Task:** add to a job with failing tests an error annotation step that runs only on failure and a cleanup step that always runs.

**Expected result:** the job is red; both the `::error::` annotation and `cleanup` ran.

<details><summary>Hint</summary>

`if: failure()`, `if: always()`.

</details>

<details><summary>Solution</summary>

```yaml
name: Notify
on: workflow_dispatch
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - run: echo "running tests" && exit 1
      - if: failure()
        run: echo "::error::Tests failed on $GITHUB_REF_NAME"
      - if: always()
        run: echo "cleanup"
```

</details>

## 4. 🔴 A pipe that must fail

**Task:** the step `false | tee build.log` must fail the job. Fix the workflow without changing the command.

**Expected result:** `Failure - Main false | tee build.log`, `echo "not reached"` does not run.

<details><summary>Hint</summary>

What command does GitHub use to run `run` without `shell`?

</details>

<details><summary>Solution</summary>

```yaml
name: Shell fixed
on: workflow_dispatch
defaults:
  run:
    shell: bash
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - run: |
          false | tee build.log
          echo "not reached"
```

Without `defaults.run.shell: bash` the step would be green: the default shell `bash -e {0}` does not enable `pipefail`.

</details>
