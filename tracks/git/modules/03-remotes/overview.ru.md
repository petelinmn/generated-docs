---
title: "Удалённые репозитории"
lang: ru
track: git
kind: module
doc: overview
slug: 03-remotes
part: 1
levels: [1, 2, 3, 4, 5]
tags: [git, remote, push, pull, fetch, tracking-branch]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Удалённые репозитории

🌐 **Русский** · [English](overview.en.md)

> Модуль: clone, fetch, pull, push, отслеживающие ветки и безопасная принудительная отправка.

## Коротко

Git распределённый: у каждого участника полный репозиторий. **Remote** — это именованный адрес другой копии (обычно `origin`), с которой обмениваются коммитами. `fetch` скачивает чужие изменения, `pull` ещё и объединяет их с вашими, `push` отправляет ваши.

## Ключевые идеи

- `clone` копирует историю и настраивает `origin`.
- `origin/main` — локальная память о состоянии сервера на момент последней связи.
- `fetch` ничего не меняет в ваших ветках, поэтому безопасен всегда.
- `pull` = `fetch` + `merge` или `rebase`.
- `push` отклоняется, если на сервере есть коммиты, которых нет у вас.
- Принудительная отправка стирает чужую работу, если не проверять, что вы стираете.

## Минимальный пример

```console
$ git init -q --bare server.git        # plays the role of the server
$ git clone server.git ann
Cloning into 'ann'...
warning: You appear to have cloned an empty repository.
done.
$ cd ann; echo one > a.txt; git add .; git commit -qm "One"
$ git push
To /lab/g/server.git
 * [new branch]      main -> main
$ git remote -v
origin	/lab/g/server.git (fetch)
origin	/lab/g/server.git (push)
$ git branch -vv
* main bbc7f7c [origin/main] One
```

## Когда использовать и когда нет

| Ситуация | Команда |
|---|---|
| Посмотреть, что нового, ничего не меняя | `git fetch` |
| Обновить свою ветку без коммитов слияния | `git pull --rebase` |
| Отправить переписанную **свою** ветку | `git push --force-with-lease --force-if-includes` |
| Переписать общую ветку `main` | не надо: `git revert` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | clone, push, fetch, pull |
| [2. Продвинутая теория](advanced.ru.md) | upstream, удаление веток, force, теги |
| [3. Экспертная теория](expert.ru.md) | refspec, справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | скрипты с локальным «сервером» (bare-репозиторием): clone и push, расхождение веток, upstream и prune, `--force-with-lease`, теги; [решения упражнений](code/solutions/) |
| 6. Тесты | пока не созданы — `/learn git 03-remotes level 6` |

## Связанные материалы

- Раньше: [02 · Ветки и слияния](../02-branching-and-merging/overview.ru.md)
- Pull request и защита веток: [CI/CD: Git для CI/CD](../../../cicd/modules/02-git-workflows/overview.ru.md)
- Доступ по SSH: [Linux: SSH](../../../linux/modules/12-ssh/overview.ru.md)
- Работа с GitHub из терминала: [gh](../../../cicd/tools/gh/overview.ru.md)
- Отмена опубликованного: [04 · Отмена изменений](../04-undoing-changes/overview.ru.md)
- Rebase и force push: [06 · Rebase](../06-rebase/overview.ru.md)
- Процессы с форками и PR: [08 · Процессы работы](../08-workflows/overview.ru.md)
- Проверки при отправке: [10 · Хуки и атрибуты](../10-hooks-and-attributes/overview.ru.md)
- Большие репозитории и частичные клоны: [13 · Большие репозитории](../13-large-repositories/overview.ru.md)
- Подмодули и subtree: [14 · Подмодули и subtree](../14-submodules-and-subtrees/overview.ru.md)
