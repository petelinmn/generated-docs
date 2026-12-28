---
title: "Практикум: переиспользуемые workflow и actions"
lang: ru
track: cicd
kind: module
doc: practice
slug: 07-reusable-workflows-and-actions
part: 2
tags: [github-actions,reusable-workflows,composite-actions,javascript-actions,docker-actions,workflow]
versions: "GitHub Actions (workflow_call, node24 actions), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Практикум: переиспользуемые workflow и actions

🌐 **Русский** · [English](practice.en.md)

Переиспользуемый workflow с входами и outputs, composite action и JavaScript action в своём репозитории. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны Docker, Git, [act](https://github.com/nektos/act) (запускает workflow локально в контейнерах) и [actionlint](https://github.com/rhysd/actionlint) (проверяет YAML). Первый запуск act скачивает образ раннера в несколько гигабайт. Всё происходит в новой папке; на GitHub ничего не отправляется.

```bash
winget install nektos.act rhysd.actionlint     # Windows; macOS: brew install act actionlint
```

```bash
act --version; actionlint -version | head -1
mkdir learn-ci07 && cd learn-ci07
export GIT_CONFIG_GLOBAL="$PWD/../gitconfig07" GIT_CONFIG_NOSYSTEM=1      # an isolated Git configuration
git config --global user.name "Ann Dev"; git config --global user.email ann@example.com
git config --global init.defaultBranch main; git config --global core.autocrlf false
git init -q shop && cd shop
printf '%s\n' '-P ubuntu-latest=catthehacker/ubuntu:act-latest' '--container-daemon-socket -' '--rm' > .actrc    # act settings; --rm removes containers of failed jobs too
```

```text
act version 0.2.99
v1.7.12
```

## Часть 1. Переиспользуемый workflow

```bash
mkdir -p .github/workflows
cat > .github/workflows/test-python.yml <<'EOF'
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
          APP: ${{ env.APP }}
        run: |
          echo "python=${{ inputs.python }} token-set=${{ secrets.api-token != '' }} APP='$APP'"
          echo "summary=python ${{ inputs.python }} ok" >> "$GITHUB_OUTPUT"
EOF
cat > .github/workflows/ci.yml <<'EOF'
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
EOF
actionlint && echo "valid"
git add . && git commit -qm "Add reusable workflow"
act workflow_dispatch -W .github/workflows/ci.yml --secret API_TOKEN=s3cr3t-value 2>&1 | grep -E 'Job |\| '
```

```text
valid
[test-1/Reusable tests/test]   | python=3.12 token-set=true APP=''
[test-2/Reusable tests/test]   | python=3.13 token-set=true APP=''
[test-2/Reusable tests/test] 🏁  Job succeeded
[test-1/Reusable tests/test] 🏁  Job succeeded
[CI/report]   | summary=python 3.12 ok
[CI/report] 🏁  Job succeeded
```

**Проверка:** `APP` в вызванном workflow пуст: `env` вызывающего туда не передаётся.

## Часть 2. Composite и JavaScript actions

```bash
mkdir -p .github/actions/greet .github/actions/hello-js
cat > .github/actions/greet/action.yml <<'EOF'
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
EOF
cat > .github/actions/hello-js/action.yml <<'EOF'
name: Hello JS
description: Greet from JavaScript and return the length of the greeting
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
EOF
cat > .github/actions/hello-js/index.js <<'EOF'
const fs = require("node:fs");
const greeting = `Hello from JS, ${process.env.INPUT_WHO}!`;
console.log(greeting);
fs.appendFileSync(process.env.GITHUB_OUTPUT, `length=${greeting.length}\n`);
EOF
cat > .github/workflows/actions.yml <<'EOF'
name: Actions
on: workflow_dispatch
jobs:
  demo:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - id: greet
        uses: ./.github/actions/greet
        with:
          who: Ann
      - run: echo "composite output=${{ steps.greet.outputs.greeting }}"
      - id: js
        uses: ./.github/actions/hello-js
        with:
          who: Bob
      - run: echo "js output length=${{ steps.js.outputs.length }}"
EOF
actionlint && echo "valid"
git add . && git commit -qm "Add local actions"
act workflow_dispatch -W .github/workflows/actions.yml 2>&1 | grep -E 'Job |Failure|\| '
```

```text
valid
[Actions/demo]   | Hello, Ann!
[Actions/demo]   | composite output=Hello, Ann!
[Actions/demo]   | Hello from JS, Bob!
[Actions/demo]   | js output length=19
[Actions/demo] 🏁  Job succeeded
```

## Убрать за собой

```bash
cd ../.. && rm -rf learn-ci07 gitconfig07
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
