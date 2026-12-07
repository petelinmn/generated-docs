---
title: "Упражнения: Автоматические релизы"
lang: ru
track: cicd
kind: recipe
doc: exercises
slug: automated-releases
part: 2
tags: [cicd, releases, semantic-versioning, conventional-commits, changelog, github-actions]
versions: "semantic-release 25.0.9, Node.js 24, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Упражнения: Автоматические релизы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Получить major

**Задача:** подберите сообщения, дающие `2.0.0` в конфигурации по умолчанию.

**Ожидаемый результат:** версия 2.0.0.

<details><summary>Подсказка</summary>

нужен подвал.

</details>

<details><summary>Решение</summary>

```text
refactor: rename options | BREAKING CHANGE: --out renamed to --output
```

```console
The next release version is 2.0.0
```

</details>

## 2. Восклицательный знак

**Задача:** получите `2.0.0` через `!`.

**Ожидаемый результат:** версия 2.0.0 с пресетом conventionalcommits.

<details><summary>Подсказка</summary>

смените пресет.

</details>

<details><summary>Решение</summary>

```text
fix!: reject empty names
```

```console
The next release version is 2.0.0
```

</details>

## 3. Только после тестов

**Задача:** напишите workflow, где релиз зависит от тестов и не отменяется.

**Ожидаемый результат:** actionlint без замечаний.

<details><summary>Подсказка</summary>

`needs` и `concurrency`.

</details>

<details><summary>Решение</summary>

`.github/workflows/release.yml`:

```yaml
on:
  push:
    branches: [main]
concurrency:
  group: release
  cancel-in-progress: false
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - run: echo test
  release:
    needs: test
    runs-on: ubuntu-latest
    permissions:
      contents: write
    steps:
      - run: echo release
```

</details>
