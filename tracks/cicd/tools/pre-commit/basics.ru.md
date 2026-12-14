---
title: "pre-commit: базовая теория"
lang: ru
track: cicd
kind: library
doc: basics
slug: pre-commit
part: 2
tags: [cicd, pre-commit, git-hooks, linting, quality-gates]
versions: "pre-commit 4.7.0, pre-commit-hooks 6.0.0"
status: draft
updated: 2026-12-08
---

# pre-commit: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Ставится через `pip install pre-commit` (или менеджер инструментов). Конфигурация лежит в корне репозитория.

## Первая конфигурация

`.pre-commit-config.yaml`:

```yaml
repos:
  - repo: https://github.com/pre-commit/pre-commit-hooks
    rev: v6.0.0
    hooks:
      - id: trailing-whitespace
      - id: end-of-file-fixer
      - id: check-yaml
      - id: detect-private-key
```

`repo` — откуда взять проверки, `rev` — тег или хэш, `hooks` — какие включить.

## install и первый коммит

```console
$ pre-commit install
pre-commit installed at .git/hooks/pre-commit
$ git commit -m "init"
trim trailing whitespace.................................................Failed
- hook id: trailing-whitespace
- exit code: 1
- files were modified by this hook

Fixing app.py

fix end of files.........................................................Failed
- hook id: end-of-file-fixer
- exit code: 1
- files were modified by this hook

Fixing app.py

check yaml...............................................................Passed
detect private key.......................................................Passed
```

Коммит отменён. Два hooks исправили файл, исправления остались в рабочей папке:

```console
$ git status --short
A  .pre-commit-config.yaml
AM app.py
A  conf.yml
```

Остаётся добавить их и повторить:

```console
$ git add -A
$ git commit -m "init"
trim trailing whitespace.................................................Passed
fix end of files.........................................................Passed
check yaml...............................................................Passed
detect private key.......................................................Passed
[main (root-commit) 6f44ad4] init
 3 files changed, 11 insertions(+)
 create mode 100644 .pre-commit-config.yaml
 create mode 100644 app.py
 create mode 100644 conf.yml
```

## Запуск вручную

```console
$ pre-commit run --all-files
trim trailing whitespace.................................................Passed
fix end of files.........................................................Passed
check yaml...............................................................Passed
detect private key.......................................................Passed
```

```console
$ pre-commit run check-yaml --all-files
check yaml...............................................................Passed
```

`--all-files` стоит выполнить после добавления нового hook: обычный запуск старые файлы не увидит.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Git workflows](../../modules/02-git-workflows/overview.ru.md)
- [09 · Проверки качества](../../modules/09-quality-gates/overview.ru.md)
- [15 · Цепочка поставок](../../modules/15-supply-chain/overview.ru.md)
- [actionlint](../../tools/actionlint/overview.ru.md)
- [Основы shell в Linux](../../../linux/modules/03-shell-basics/overview.ru.md)

## Источники

- [pre-commit documentation](https://pre-commit.com/)
- [pre-commit-hooks](https://github.com/pre-commit/pre-commit-hooks/blob/v6.0.0/README.md)
- [Git hooks](https://git-scm.com/docs/githooks)
