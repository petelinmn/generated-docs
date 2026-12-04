---
title: "Упражнения: Переиспользование"
lang: ru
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

# Упражнения: Переиспользование

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Workflow запускайте в своём тестовом репозитории или локально через act.

## 1. 🟢 Reusable workflow тестов

**Задача:** вынесите тесты в reusable workflow с input `python` и необязательным секретом; вызовите его матрицей 3.12 и 3.13, а следующий job пусть печатает output `summary`.

**Ожидаемый результат:** два вызова (`python=3.12`, `python=3.13`), `summary=python 3.1x ok`.

<details><summary>Подсказка</summary>

`on.workflow_call` с `inputs`, `secrets`, `outputs`; у вызывающего job — без `runs-on`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Composite action

**Задача:** action `greet` с input `who` (по умолчанию `world`) печатает приветствие и возвращает его output `greeting`.

**Ожидаемый результат:** `Hello, Ann!` и `composite output=Hello, Ann!`.

<details><summary>Подсказка</summary>

`runs.using: composite`, `shell` у каждого `run`, output через `value`.

</details>

<details><summary>Решение</summary>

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

## 3. 🟡 JavaScript action без зависимостей

**Задача:** action на `node24` читает input `who`, печатает приветствие с версией Node.js и возвращает длину строки output `length`.

**Ожидаемый результат:** `Hello, Bob! (node v24.…)` и `js output length=27`.

<details><summary>Подсказка</summary>

`INPUT_WHO`, `fs.appendFileSync(process.env.GITHUB_OUTPUT, …)`.

</details>

<details><summary>Решение</summary>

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

## 4. 🔴 Docker action

**Задача:** Docker action на Alpine получает `who` аргументом и печатает приветствие с версией Alpine.

**Ожидаемый результат:** `Hello, Ann! (from 3.22.x)`.

<details><summary>Подсказка</summary>

`runs.using: docker`, `image: Dockerfile`, `args: [${{ inputs.who }}]`.

</details>

<details><summary>Решение</summary>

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

Проверка без раннера: `docker build -t learn/hello-docker:test .` и `docker run --rm learn/hello-docker:test Ann`. Не забудьте `chmod +x entrypoint.sh` и LF-переводы строк.

</details>
