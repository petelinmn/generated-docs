---
title: "Упражнения: Основы GitHub Actions"
lang: ru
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

# Упражнения: Основы GitHub Actions

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Workflow запускайте в своём тестовом репозитории или локально через act.

## 1. 🟢 Первый workflow

**Задача:** сделайте workflow, который запускается на push в `main` и вручную с параметром `who`, приветствует `who` и печатает событие и ветку.

**Ожидаемый результат:** на push — `Hello, push!`, при ручном запуске с `who=Ann` — `Hello, Ann!`.

<details><summary>Подсказка</summary>

`workflow_dispatch.inputs`, передайте значение через `env`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Граф jobs

**Задача:** `lint` и `test` параллельно, `build` после обоих вычисляет версию `1.4.<номер запуска>`, `deploy` печатает её.

**Ожидаемый результат:** `act -l` показывает стадии 0, 0, 1, 2; `deploy` выводит `deploying 1.4.N`.

<details><summary>Подсказка</summary>

`needs`, `$GITHUB_OUTPUT`, `jobs.<id>.outputs`.

</details>

<details><summary>Решение</summary>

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

## 3. 🟡 Уведомление о падении

**Задача:** добавьте в job с падающими тестами шаг-аннотацию об ошибке, который выполняется только при падении, и шаг уборки, который выполняется всегда.

**Ожидаемый результат:** job красный; выполнились и аннотация `::error::`, и `cleanup`.

<details><summary>Подсказка</summary>

`if: failure()`, `if: always()`.

</details>

<details><summary>Решение</summary>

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

## 4. 🔴 Пайп, который должен падать

**Задача:** шаг `false | tee build.log` должен валить job. Исправьте workflow, не меняя команду.

**Ожидаемый результат:** `Failure - Main false | tee build.log`, `echo "not reached"` не выполняется.

<details><summary>Подсказка</summary>

Какой командой GitHub запускает `run` без `shell`?

</details>

<details><summary>Решение</summary>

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

Без `defaults.run.shell: bash` шаг был бы зелёным: оболочка по умолчанию `bash -e {0}` не включает `pipefail`.

</details>
