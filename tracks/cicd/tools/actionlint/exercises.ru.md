---
title: "Упражнения: actionlint"
lang: ru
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

# Упражнения: actionlint

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Найти опечатку

**Задача:** в workflow написано `step:` вместо `steps:`. Прочитайте сообщения.

**Ожидаемый результат:** неизвестный ключ и отсутствие `steps`.

<details><summary>Подсказка</summary>

две ошибки от одной причины.

</details>

<details><summary>Решение</summary>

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

## 2. Исправить условие

**Задача:** напишите шаг, выполняющийся только на `main`, без замечаний.

**Ожидаемый результат:** пустой вывод.

<details><summary>Подсказка</summary>

без `${{ }}`.

</details>

<details><summary>Решение</summary>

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

## 3. Передать выход

**Задача:** свяжите два job через output без замечаний.

**Ожидаемый результат:** пустой вывод.

<details><summary>Подсказка</summary>

`id`, `outputs`, `needs`.

</details>

<details><summary>Решение</summary>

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
