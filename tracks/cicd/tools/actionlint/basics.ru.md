---
title: "actionlint: базовая теория"
lang: ru
track: cicd
kind: library
doc: basics
slug: actionlint
part: 2
tags: [cicd, actionlint, github-actions, static-analysis, linting]
versions: "actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# actionlint: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Ставится через `go install`, пакетный менеджер или готовым бинарным файлом из релиза. Без аргументов проверяет все файлы в `.github/workflows` текущего репозитория.

## Чистый запуск

`.github/workflows/ci.yml`:

```yaml
on: push
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - run: echo done
```

```console
$ actionlint
```

Нет вывода и код возврата 0 — замечаний нет.

## Опечатки

`.github/workflows/ci.yml`:

```yaml
on:
  push:
    branch: [main]
jobs:
  build:
    runs-on: ubuntu-latst
    steps:
      - uses: actions/checkout
      - run: echo done
        shell: bsh
```

```console
$ actionlint
.github/workflows/ci.yml:3:5: unexpected key "branch" for "push" section. expected one of "branches", "branches-ignore", "paths", "paths-ignore", "tags", "tags-ignore", "types", "workflows" [syntax-check]
  |
3 |     branch: [main]
  |     ^~~~~~~
.github/workflows/ci.yml:6:14: label "ubuntu-latst" is unknown. available labels are "windows-latest", "windows-latest-8-cores", "windows-2025", "windows-2025-vs2026", "windows-2022", "windows-11-arm", "ubuntu-slim", "ubuntu-latest", "ubuntu-latest-4-cores", "ubuntu-latest-8-cores", "ubuntu-latest-16-cores", "ubuntu-24.04", "ubuntu-24.04-arm", "ubuntu-22.04", "ubuntu-22.04-arm", "macos-latest", "macos-latest-xlarge", "macos-latest-large", "macos-26-intel", "macos-26-xlarge", "macos-26-large", "macos-26", "macos-15-intel", "macos-15-xlarge", "macos-15-large", "macos-15", "macos-14-xlarge", "macos-14-large", "macos-14", "self-hosted", "x64", "arm", "arm64", "linux", "macos", "windows". if it is a custom label for self-hosted runner, set list of labels in actionlint.yaml config file [runner-label]
  |
6 |     runs-on: ubuntu-latst
  |              ^~~~~~~~~~~~
.github/workflows/ci.yml:8:15: specifying action "actions/checkout" in invalid format because ref is missing. available formats are "{owner}/{repo}@{ref}" or "{owner}/{repo}/{path}@{ref}" [action]
  |
8 |       - uses: actions/checkout
  |               ^~~~~~~~~~~~~~~~
.github/workflows/ci.yml:10:16: shell name "bsh" is invalid. available names are "bash", "pwsh", "python", "sh" [shell-name]
   |
10 |         shell: bsh
   |                ^~~
```

Формат сообщения: `файл:строка:колонка: текст [вид проверки]`, затем фрагмент с указателем. Код возврата 1.

## Ошибки в выражениях

`.github/workflows/ci.yml`:

```yaml
on: push
jobs:
  build:
    runs-on: ubuntu-latest
    strategy:
      matrix:
        node: [20, 22]
    steps:
      - run: echo "${{ matrix.nodee }} ${{ github.repo }}"
      - run: echo "${{ startWith(github.ref, 'refs/') }}"
```

```console
$ actionlint
.github/workflows/ci.yml:9:24: property "nodee" is not defined in object type {node: number} [expression]
  |
9 |       - run: echo "${{ matrix.nodee }} ${{ github.repo }}"
  |                        ^~~~~~~~~~~~
.github/workflows/ci.yml:10:24: undefined function "startWith". available functions are "always", "cancelled", "case", "contains", "endswith", "failure", "format", "fromjson", "hashfiles", "join", "startswith", "success", "tojson" [expression]
   |
10 |       - run: echo "${{ startWith(github.ref, 'refs/') }}"
   |                        ^~~~~~~~~~~~~~~~~~~~~
```

Анализатор знает контексты, свойства матрицы и сигнатуры функций. GitHub при выполнении молча подставил бы пустую строку вместо несуществующего свойства.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · Синтаксис workflow](../../modules/05-workflow-syntax/overview.ru.md)
- [09 · Проверки качества](../../modules/09-quality-gates/overview.ru.md)
- [14 · Безопасность конвейера](../../modules/14-pipeline-security/overview.ru.md)
- [act](../../tools/act/overview.ru.md)
- [pre-commit](../../tools/pre-commit/overview.ru.md)

## Источники

- [actionlint checks](https://github.com/rhysd/actionlint/blob/v1.7.12/docs/checks.md)
- [actionlint usage](https://github.com/rhysd/actionlint/blob/v1.7.12/docs/usage.md)
- [actionlint configuration](https://github.com/rhysd/actionlint/blob/v1.7.12/docs/config.md)
