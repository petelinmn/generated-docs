---
title: "Упражнения: Синтаксис workflow"
lang: ru
track: cicd
kind: module
doc: exercises
slug: 05-workflow-syntax
part: 1
tags: [github-actions,expressions,contexts,concurrency,path-filters,workflow]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Упражнения: Синтаксис workflow

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Workflow запускайте в своём тестовом репозитории или локально через act.

## 1. 🟢 Уровни env и тернарная идиома

**Задача:** задайте `LEVEL` на трёх уровнях; первый шаг перекрывает его, второй нет. Третий шаг печатает `branch`, если запуск идёт по ветке, иначе `not a branch`.

**Ожидаемый результат:** `LEVEL=step`, `LEVEL=job`, `branch`.

<details><summary>Подсказка</summary>

`startsWith(github.ref, 'refs/heads/')`, идиома `&& … || …`.

</details>

<details><summary>Решение</summary>

```yaml
name: Env levels
on: workflow_dispatch
env:
  LEVEL: workflow
jobs:
  demo:
    runs-on: ubuntu-latest
    env:
      LEVEL: job
    steps:
      - env:
          LEVEL: step
        run: echo "LEVEL=$LEVEL"
      - run: echo "LEVEL=$LEVEL"
      - run: echo "${{ startsWith(github.ref, 'refs/heads/') && 'branch' || 'not a branch' }}"
```

</details>

## 2. 🟡 План, тесты, отчёт

**Задача:** job `plan` вычисляет список шардов `unit`, `api`, `ui`; `test` запускает матрицу по нему без fail-fast; `report` выполняется всегда, кроме отмены, и печатает результаты `plan` и `test`; `deploy` — только на `main` и при успехе тестов.

**Ожидаемый результат:** при падении шарда `ui`: `plan=success test=failure`, `deploy` пропущен.

<details><summary>Подсказка</summary>

`$GITHUB_OUTPUT`, `fromJSON`, `${{ !cancelled() }}`, `needs.<id>.result`.

</details>

<details><summary>Решение</summary>

```yaml
name: Pipeline
on: workflow_dispatch
jobs:
  plan:
    runs-on: ubuntu-latest
    outputs:
      shards: ${{ steps.plan.outputs.shards }}
    steps:
      - id: plan
        run: echo 'shards=["unit", "api", "ui"]' >> "$GITHUB_OUTPUT"
  test:
    needs: plan
    runs-on: ubuntu-latest
    strategy:
      fail-fast: false
      matrix:
        shard: ${{ fromJSON(needs.plan.outputs.shards) }}
    steps:
      - run: |
          echo "testing ${{ matrix.shard }}"
          if [ "${{ matrix.shard }}" = ui ]; then exit 1; fi
  report:
    needs: [plan, test]
    if: ${{ !cancelled() }}
    runs-on: ubuntu-latest
    steps:
      - run: echo "plan=${{ needs.plan.result }} test=${{ needs.test.result }}"
  deploy:
    needs: test
    if: github.ref == 'refs/heads/main'
    runs-on: ubuntu-latest
    steps:
      - run: echo "deploying"
```

</details>

## 3. 🟡 Фильтры и отмена устаревших запусков

**Задача:** workflow запускается на push в `main`, `releases/**` (кроме `-alpha`) и теги `v*`, игнорирует изменения только документации; на PR — только при изменении кода, тестов или зависимостей. Новый push в PR отменяет старый запуск, push в `main` — нет.

**Ожидаемый результат:** actionlint без замечаний; `cancel-in-progress` истинно только для `pull_request`.

<details><summary>Подсказка</summary>

`!`-шаблон после положительного, `cancel-in-progress` с выражением, `github.workflow` в группе.

</details>

<details><summary>Решение</summary>

```yaml
name: Triggers
on:
  push:
    branches: [main, "releases/**", "!releases/**-alpha"]
    tags: ["v*"]
    paths-ignore: ["docs/**", "**.md"]
  pull_request:
    paths: ["src/**", "tests/**", "requirements*.txt"]
concurrency:
  group: ${{ github.workflow }}-${{ github.ref }}
  cancel-in-progress: ${{ github.event_name == 'pull_request' }}
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - run: echo "ref=$GITHUB_REF"
```

</details>

## 4. 🔴 Два флага без ловушек

**Задача:** boolean-параметр `dry-run`: при `true` печатать `dry run`, при `false` — `real run`, двумя шагами с `if`.

**Ожидаемый результат:** `--input dry-run=false` → только `real run`; `--input dry-run=true` → только `dry run`.

<details><summary>Подсказка</summary>

Контекст `inputs`, а не `github.event.inputs`; отрицание — внутри `${{ }}`.

</details>

<details><summary>Решение</summary>

```yaml
name: Flags
on:
  workflow_dispatch:
    inputs:
      dry-run:
        type: boolean
        default: true
jobs:
  demo:
    runs-on: ubuntu-latest
    steps:
      - if: inputs.dry-run
        run: echo "dry run"
      - if: ${{ !inputs.dry-run }}
        run: echo "real run"
```

</details>
