---
title: "Упражнения: act"
lang: ru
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

# Упражнения: act

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Пропустить публикацию

**Задача:** напишите job с шагом, который локально не выполняется.

**Ожидаемый результат:** в журнале только локальный шаг.

<details><summary>Подсказка</summary>

`env.ACT`.

</details>

<details><summary>Решение</summary>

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
[ex.yml/d]   ✅  Success - Main echo "build" [115.6935ms]
[ex.yml/d] ⭐ Run Complete job
[ex.yml/d]   ✅  Success - Complete job
[ex.yml/d] 🏁  Job succeeded
```

</details>

## 2. Ручной вход

**Задача:** запустите workflow_dispatch со своим значением.

**Ожидаемый результат:** значение в выводе.

<details><summary>Подсказка</summary>

`--input`.

</details>

<details><summary>Решение</summary>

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
[ex.yml/d]   ✅  Success - Main echo "deploy to $TARGET" [131.2699ms]
[ex.yml/d] ⭐ Run Complete job
[ex.yml/d]   ✅  Success - Complete job
[ex.yml/d] 🏁  Job succeeded
```

</details>

## 3. Выход между job

**Задача:** передайте значение из одного job в другой и проверьте локально.

**Ожидаемый результат:** второй job печатает значение.

<details><summary>Подсказка</summary>

`outputs` и `needs`.

</details>

<details><summary>Решение</summary>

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
[ex.yml/a]   ✅  Success - Main echo "v=42" >> "$GITHUB_OUTPUT" [119.5282ms]
[ex.yml/a] ⭐ Run Complete job
[ex.yml/a]   ✅  Success - Complete job
[ex.yml/a] 🏁  Job succeeded
[ex.yml/b] ⭐ Run Set up job
[ex.yml/b]   ✅  Success - Set up job
[ex.yml/b] ⭐ Run Main echo "got $V"
[ex.yml/b]   | got 42
[ex.yml/b]   ✅  Success - Main echo "got $V" [108.1851ms]
[ex.yml/b] ⭐ Run Complete job
[ex.yml/b]   ✅  Success - Complete job
[ex.yml/b] 🏁  Job succeeded
```

</details>
