---
title: "Exercises: Reuse"
lang: en
track: cicd
kind: module
doc: exercises
slug: 07-reusable-workflows-and-actions
part: 2
tags: [github-actions,reusable-workflows,composite-actions,javascript-actions,docker-actions,workflow]
versions: "GitHub Actions (workflow_call, node24 actions), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Exercises: Reuse

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Run workflows in your own test repository or locally with act.

## 1. 🟢 A reusable test workflow

**Task:** move the tests into a reusable workflow with a `python` input and an optional secret; call it with a 3.12 and 3.13 matrix, and let the next job print the `summary` output.

**Expected result:** two calls (`python=3.12`, `python=3.13`), `summary=python 3.1x ok`.

<details><summary>Hint</summary>

`on.workflow_call` with `inputs`, `secrets`, `outputs`; the calling job has no `runs-on`.

</details>

<details><summary>Solution</summary>

```yaml
name: Reusable tests
on:
  workflow_call:
    inputs:
      python:
        type: string
        default: "3.13"
    secrets:
      api-token:
        required: false
    outputs:
      summary:
        description: Test summary
        value: ${{ jobs.test.outputs.summary }}
jobs:
  test:
    runs-on: ubuntu-latest
    outputs:
      summary: ${{ steps.run.outputs.summary }}
    steps:
      - id: run
        env:
          API_TOKEN: ${{ secrets.api-token }}
          APP: ${{ env.APP }}
        run: |
          echo "python=${{ inputs.python }} token-set=${{ secrets.api-token != '' }} APP='$APP'"
          echo "summary=python ${{ inputs.python }} ok" >> "$GITHUB_OUTPUT"
```

```yaml
name: CI
on: workflow_dispatch
env:
  APP: shop
jobs:
  test:
    strategy:
      matrix:
        python: ["3.12", "3.13"]
    uses: ./.github/workflows/test-python.yml
    with:
      python: ${{ matrix.python }}
    secrets:
      api-token: ${{ secrets.API_TOKEN }}
  report:
    needs: test
    runs-on: ubuntu-latest
    steps:
      - run: echo "summary=${{ needs.test.outputs.summary }}"
```

</details>

## 2. 🟡 A composite action

**Task:** a `greet` action with a `who` input (default `world`) prints a greeting and returns it as the `greeting` output.

**Expected result:** `Hello, Ann!` and `composite output=Hello, Ann!`.

<details><summary>Hint</summary>

`runs.using: composite`, `shell` on every `run`, the output through `value`.

</details>

<details><summary>Solution</summary>

```yaml
name: Greet
description: Print a greeting and return it as an output
inputs:
  who:
    description: Who to greet
    required: false
    default: world
outputs:
  greeting:
    description: The greeting text
    value: ${{ steps.make.outputs.greeting }}
runs:
  using: composite
  steps:
    - id: make
      shell: bash
      env:
        WHO: ${{ inputs.who }}
      run: echo "greeting=Hello, $WHO!" >> "$GITHUB_OUTPUT"
    - shell: bash
      run: echo "${{ steps.make.outputs.greeting }}"
```

</details>

## 3. 🟡 A JavaScript action without dependencies

**Task:** a `node24` action reads the `who` input, prints a greeting with the Node.js version and returns the string length as the `length` output.

**Expected result:** `Hello, Bob! (node v24.…)` and `js output length=27`.

<details><summary>Hint</summary>

`INPUT_WHO`, `fs.appendFileSync(process.env.GITHUB_OUTPUT, …)`.

</details>

<details><summary>Solution</summary>

```yaml
name: Hello JS
description: Greet from a JavaScript action
inputs:
  who:
    description: Who to greet
    default: world
outputs:
  length:
    description: Length of the greeting
runs:
  using: node24
  main: index.js
```

```javascript
// No dependencies: inputs come from INPUT_* variables, outputs go to the GITHUB_OUTPUT file.
const fs = require("node:fs");

const who = process.env["INPUT_WHO"] || "world";
const greeting = `Hello, ${who}! (node ${process.version})`;
console.log(greeting);
fs.appendFileSync(process.env.GITHUB_OUTPUT, `length=${greeting.length}\n`);
```

</details>

## 4. 🔴 A Docker action

**Task:** a Docker action on Alpine gets `who` as an argument and prints a greeting with the Alpine version.

**Expected result:** `Hello, Ann! (from 3.22.x)`.

<details><summary>Hint</summary>

`runs.using: docker`, `image: Dockerfile`, `args: [${{ inputs.who }}]`.

</details>

<details><summary>Solution</summary>

```yaml
name: Hello Docker
description: Greet from a Docker container action
inputs:
  who:
    description: Who to greet
    default: world
runs:
  using: docker
  image: Dockerfile
  args:
    - ${{ inputs.who }}
```

```dockerfile
FROM alpine:3.22
COPY entrypoint.sh /entrypoint.sh
ENTRYPOINT ["/entrypoint.sh"]
```

```sh
#!/bin/sh
echo "Hello, $1! (from $(cat /etc/alpine-release))"
```

Checking without a runner: `docker build -t learn/hello-docker:test .` and `docker run --rm learn/hello-docker:test Ann`. Do not forget `chmod +x entrypoint.sh` and LF line endings.

</details>
