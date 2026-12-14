---
title: "act: базовая теория"
lang: ru
track: cicd
kind: library
doc: basics
slug: act
part: 2
tags: [cicd, act, github-actions, local-testing, docker]
versions: "act 0.2.99"
status: draft
updated: 2026-12-08
---

# act: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Нужны Docker и сам act (из пакетного менеджера, релиза или сборки из исходников). При первом запуске требуется образ для `ubuntu-latest`: его задают через `-P` или в `.actrc`.

## Посмотреть, что есть

`.github/workflows/ci.yml`:

```yaml
name: ci
on: [push, workflow_dispatch]
jobs:
  test:
    runs-on: ubuntu-latest
    strategy:
      matrix:
        part: [unit, integration]
    steps:
      - uses: actions/checkout@v7
      - name: Run tests
        run: echo "tests ${{ matrix.part }} on $(cat version.txt)"
  package:
    needs: test
    runs-on: ubuntu-latest
    steps:
      - run: echo "package"
```

```console
$ act -l
Stage  Job ID   Job name  Workflow name  Workflow file  Events
0      test     test      ci             ci.yml         push,workflow_dispatch
1      package  package   ci             ci.yml         push,workflow_dispatch
```

```console
$ act -g
  ╭──────╮
  │ test │
  ╰──────╯
     ⬇
 ╭─────────╮
 │ package │
 ╰─────────╯
```

`Stage` — номер волны: job одной волны независимы. `act -l` и `act -g` ничего не выполняют.

## Пробный прогон и запуск

```console
$ act push -n -j package
*DRYRUN* [ci/test-2] ⭐ Run Set up job
*DRYRUN* [ci/test-1] ⭐ Run Set up job
*DRYRUN* [ci/test-2]   ✅  Success - Set up job
*DRYRUN* [ci/test-1]   ✅  Success - Set up job
*DRYRUN* [ci/test-2] ⭐ Run Main actions/checkout@v7
*DRYRUN* [ci/test-1] ⭐ Run Main actions/checkout@v7
*DRYRUN* [ci/test-2]   ✅  Success - Main actions/checkout@v7 [24.1611ms]
*DRYRUN* [ci/test-1]   ✅  Success - Main actions/checkout@v7 [22.9216ms]
*DRYRUN* [ci/test-2] ⭐ Run Main Run tests
*DRYRUN* [ci/test-1] ⭐ Run Main Run tests
*DRYRUN* [ci/test-2]   ✅  Success - Main Run tests [54.0008ms]
*DRYRUN* [ci/test-2] ⭐ Run Complete job
*DRYRUN* [ci/test-1]   ✅  Success - Main Run tests [68.5939ms]
*DRYRUN* [ci/test-1] ⭐ Run Complete job
*DRYRUN* [ci/test-2]   ✅  Success - Complete job
*DRYRUN* [ci/test-2] 🏁  Job succeeded
*DRYRUN* [ci/test-1]   ✅  Success - Complete job
*DRYRUN* [ci/test-1] 🏁  Job succeeded
*DRYRUN* [ci/package] ⭐ Run Set up job
*DRYRUN* [ci/package]   ✅  Success - Set up job
*DRYRUN* [ci/package] ⭐ Run Main echo "package"
*DRYRUN* [ci/package]   ✅  Success - Main echo "package" [56.2986ms]
*DRYRUN* [ci/package] ⭐ Run Complete job
*DRYRUN* [ci/package]   ✅  Success - Complete job
*DRYRUN* [ci/package] 🏁  Job succeeded
```

`-n` проходит по шагам без выполнения. Настоящий запуск job `package` сначала выполняет то, от чего он зависит:

```console
$ act push -j package
[ci/test-2] ⭐ Run Set up job
[ci/test-1] ⭐ Run Set up job
[ci/test-2]   ✅  Success - Set up job
[ci/test-1]   ✅  Success - Set up job
[ci/test-1] ⭐ Run Main actions/checkout@v7
[ci/test-2] ⭐ Run Main actions/checkout@v7
[ci/test-1]   ✅  Success - Main actions/checkout@v7 [242.9537ms]
[ci/test-2]   ✅  Success - Main actions/checkout@v7 [244.5512ms]
[ci/test-1] ⭐ Run Main Run tests
[ci/test-2] ⭐ Run Main Run tests
[ci/test-2]   | tests integration on v1.0
[ci/test-2]   ✅  Success - Main Run tests [155.6407ms]
[ci/test-1]   | tests unit on v1.0
[ci/test-1]   ✅  Success - Main Run tests [166.3159ms]
[ci/test-2] ⭐ Run Complete job
[ci/test-1] ⭐ Run Complete job
[ci/test-1]   ✅  Success - Complete job
[ci/test-1] 🏁  Job succeeded
[ci/test-2]   ✅  Success - Complete job
[ci/test-2] 🏁  Job succeeded
[ci/package] ⭐ Run Set up job
[ci/package]   ✅  Success - Set up job
[ci/package] ⭐ Run Main echo "package"
[ci/package]   | package
[ci/package]   ✅  Success - Main echo "package" [135.5508ms]
[ci/package] ⭐ Run Complete job
[ci/package]   ✅  Success - Complete job
[ci/package] 🏁  Job succeeded
```

## Один вариант матрицы

```console
$ act push -j test --matrix part:unit
[ci/test] ⭐ Run Set up job
[ci/test]   ✅  Success - Set up job
[ci/test] ⭐ Run Main actions/checkout@v7
[ci/test]   ✅  Success - Main actions/checkout@v7 [96.9676ms]
[ci/test] ⭐ Run Main Run tests
[ci/test]   | tests unit on v1.0
[ci/test]   ✅  Success - Main Run tests [158.129ms]
[ci/test] ⭐ Run Complete job
[ci/test]   ✅  Success - Complete job
[ci/test] 🏁  Job succeeded
```

Рабочая папка копируется в контейнер, поэтому `actions/checkout` берёт локальные файлы, включая незакоммиченные.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Основы GitHub Actions](../../modules/03-github-actions-basics/overview.ru.md)
- [06 · Секреты и окружения](../../modules/06-secrets-and-environments/overview.ru.md)
- [18 · Метрики и отладка](../../modules/18-metrics-and-troubleshooting/overview.ru.md)
- [actionlint](../../tools/actionlint/overview.ru.md)
- [Контейнеры и Docker](../../../docker/modules/01-containers-and-docker/overview.ru.md)

## Источники

- [act user guide](https://nektosact.com/usage/index.html)
- [act runners](https://nektosact.com/usage/runners.html)
- [act repository](https://github.com/nektos/act)
