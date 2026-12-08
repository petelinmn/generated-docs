---
title: "pre-commit: экспертная теория"
lang: ru
track: cicd
kind: library
doc: expert
slug: pre-commit
part: 2
tags: [cicd, pre-commit, git-hooks, linting, quality-gates]
versions: "pre-commit 4.7.0, pre-commit-hooks 6.0.0"
status: draft
updated: 2026-12-08
---

# pre-commit: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Что проверяется

```console
$ pre-commit run no-print
no print in source...................................(no files to check)Skipped
$ pre-commit run no-print --all-files
no print in source.......................................................Failed
- hook id: no-print
- exit code: 1

legacy.py:1:print("old")
```

Без изменений в индексе hook пропускается, хотя в репозитории есть нарушение. Для pull request удобен диапазон ревизий:

```console
$ pre-commit run no-print --from-ref HEAD~1 --to-ref HEAD
no print in source.......................................................Failed
- hook id: no-print
- exit code: 1

legacy.py:1:print("old")
```

## Проверка конфигурации

```console
$ pre-commit validate-config .pre-commit-config.yaml
```

```console
$ pre-commit validate-config .pre-commit-config.yaml

==> File .pre-commit-config.yaml
==> At Config()
==> At key: repos
==> At Repository(repo='local')
==> At key: hooks
==> At Hook(id='x')
=====> Missing required key: name
```

## Справочник ключей и команд

| Ключ | Назначение |
|---|---|
| `files`, `exclude` | отбор по пути |
| `types`, `types_or`, `exclude_types` | отбор по типу |
| `args` | аргументы перед списком файлов |
| `stages` | `pre-commit`, `pre-push`, `commit-msg`, `manual` и другие |
| `pass_filenames: false` | не передавать файлы |
| `always_run` | запускать и без подходящих файлов |
| `require_serial` | не делить файлы на параллельные процессы |
| `additional_dependencies` | пакеты в окружение hook |
| `fail_fast` | остановиться на первой ошибке |

| Команда | Действие |
|---|---|
| `autoupdate` | обновить `rev` до последних тегов |
| `install --hook-type pre-push` | поставить hook другой стадии |
| `run --hook-stage manual` | запустить ручные проверки |
| `clean`, `gc` | очистить кэш окружений |
| `try-repo` | испытать репозиторий hooks |

## CI и безопасность

```yaml
- uses: actions/setup-python@v7
  with:
    python-version: '3.13'
- run: pip install pre-commit==4.7.0
- run: pre-commit run --all-files --show-diff-on-failure
```

- Hook из чужого репозитория — это код, который выполняется на вашей машине. Для чувствительных проектов закрепляйте `rev` полным хэшем: тег можно переместить.
- `pre-commit autoupdate --freeze` записывает хэш и комментарий с тегом.
- Кэшируйте `~/.cache/pre-commit` по хэшу конфигурации.
- `.git/hooks` не клонируется: каждый участник выполняет `pre-commit install` сам.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что делает `install`?</summary>

Пишет скрипт в `.git/hooks`.

→ [основы](basics.ru.md#первая-конфигурация)

</details>

<details><summary>2. Почему коммит отменяется после исправления?</summary>

Файл изменён, но изменения не в индексе.

→ [основы](basics.ru.md#install-и-первый-коммит)

</details>

<details><summary>3. Зачем `--all-files`?</summary>

Проверить уже существующие файлы.

→ [основы](basics.ru.md#запуск-вручную)

</details>

<details><summary>4. Можно ли обойти hook?</summary>

Да, `--no-verify` и `SKIP`.

→ [продвинутая](advanced.ru.md#пропуск-проверок)

</details>

<details><summary>5. Как проверить сообщение коммита?</summary>

Hook стадии `commit-msg`.

→ [продвинутая](advanced.ru.md#свой-скрипт-и-стадия-commit-msg)

</details>

<details><summary>6. Что проверит `run` без изменений?</summary>

Ничего.

→ [эксперт](expert.ru.md#что-проверяется)

</details>

<details><summary>7. Почему хэш надёжнее тега?</summary>

Тег можно переместить.

→ [эксперт](expert.ru.md#ci-и-безопасность)

</details>

<details><summary>8. Клонируются ли hooks?</summary>

Нет.

→ [эксперт](expert.ru.md#ci-и-безопасность)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [02 · Git workflows](../../modules/02-git-workflows/overview.ru.md)
- [09 · Проверки качества](../../modules/09-quality-gates/overview.ru.md)
- [15 · Цепочка поставок](../../modules/15-supply-chain/overview.ru.md)
- [actionlint](../../tools/actionlint/overview.ru.md)
- [Основы shell в Linux](../../../linux/modules/03-shell-basics/overview.ru.md)

## Источники

- [pre-commit documentation](https://pre-commit.com/)
- [pre-commit-hooks](https://github.com/pre-commit/pre-commit-hooks/blob/v6.0.0/README.md)
- [Git hooks](https://git-scm.com/docs/githooks)
