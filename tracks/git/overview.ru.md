---
title: "Git"
lang: ru
track: git
kind: track
doc: overview
slug: git
tags: [git, version-control]
versions: "Git 2.53"
default_level: 4
status: draft
updated: 2026-12-14
---

# Git

🌐 **Русский** · [English](overview.en.md)

## Коротко

Git — распределённая система контроля версий. Он хранит историю проекта как граф снимков, и у каждого участника есть полная копия репозитория. Ветки дёшевы, поэтому изменения делают отдельно и объединяют слиянием или перебазированием. На Git построена работа GitHub, GitLab и большинства конвейеров сборки.

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Где практиковаться | любой терминал: Linux, WSL, Git Bash |
| Версия | Git 2.53 или новее |
| «Сервер» | локальный репозиторий `git init --bare` |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |

## Дорожная карта

Прогресс изучения — в [PROGRESS.md](../../PROGRESS.md). Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без кода), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Основы Git](modules/01-basics/overview.ru.md) — репозиторий, индекс, коммиты, история, `.gitignore`
- [02 · Ветки и слияния](modules/02-branching-and-merging/overview.ru.md) — fast-forward, коммит слияния, конфликты, detached HEAD
- [03 · Удалённые репозитории](modules/03-remotes/overview.ru.md) — clone, fetch, pull, push, теги, force push
- [04 · Отмена изменений](modules/04-undoing-changes/overview.ru.md) — restore, reset, revert, clean
- [05 · Изучение истории](modules/05-exploring-history/overview.ru.md) — log, diff, blame, поиск по истории

### Часть 2. Продвинутые темы

- [06 · Rebase](modules/06-rebase/overview.ru.md) — перебазирование, интерактивный режим, autosquash
- [07 · Stash и worktree](modules/07-stash-and-worktrees/overview.ru.md) — отложенные изменения, несколько рабочих копий
- [08 · Процессы работы](modules/08-workflows/overview.ru.md) — trunk-based, ветки релизов, fork и pull request
- [09 · Восстановление и bisect](modules/09-recovery-and-bisect/overview.ru.md) — reflog, потерянные коммиты, поиск регрессии
- [10 · Хуки и атрибуты](modules/10-hooks-and-attributes/overview.ru.md) — hooks, `.gitattributes`, переводы строк

### Часть 3. Темы для опытных

- [11 · Внутреннее устройство](modules/11-internals/overview.ru.md) — объекты, ссылки, packfile, сборка мусора
- [12 · Переписывание истории](modules/12-rewriting-history/overview.ru.md) — filter-repo, удаление секретов и больших файлов
- [13 · Большие репозитории](modules/13-large-repositories/overview.ru.md) — partial clone, sparse-checkout, LFS
- [14 · Submodule и subtree](modules/14-submodules-and-subtrees/overview.ru.md) — зависимости между репозиториями
- [15 · Подписи и безопасность](modules/15-signing-and-security/overview.ru.md) — подписанные коммиты и теги, доверие к репозиторию

## Код-ревью

[Задачи на код-ревью](code-review/overview.ru.md) — изменения из PR с заложенными проблемами, темы перемешаны.

## Связанные треки

- [Linux](../linux/overview.ru.md) — shell, в котором работают с Git
- [CI/CD](../cicd/overview.ru.md) — конвейеры, запускаемые событиями Git
- [Тестирование](../testing/overview.ru.md)
- [Unity](../unity/overview.ru.md)

## Источники

- [Git reference](https://git-scm.com/docs)
- [Pro Git](https://git-scm.com/book/en/v2)
