---
title: "Rebase"
lang: ru
track: git
kind: module
doc: overview
slug: 06-rebase
part: 2
levels: [1, 2, 3, 4]
tags: [git, rebase, interactive-rebase, autosquash, history-rewriting]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Rebase

🌐 **Русский** · [English](overview.en.md)

> Модуль: как перенести коммиты на новую основу, навести порядок в локальной истории и не навредить чужой работе.

## Коротко

**Rebase** берёт коммиты вашей ветки и **воспроизводит их заново** поверх другого коммита. Содержимое то же, но у коммитов новые родители и поэтому новые хеши. Результат — линейная история без коммитов слияния. Интерактивный режим (`rebase -i`) позволяет объединять, переименовывать, переставлять и удалять локальные коммиты перед публикацией.

## Ключевые идеи

- `rebase` не двигает коммиты, а **создаёт копии**: старые остаются в reflog.
- Золотое правило: не переписывайте историю, которую уже забрали другие.
- Конфликты решаются **по одному коммиту**; их может быть столько же, сколько коммитов.
- `rebase -i` — конструктор истории: `squash`, `fixup`, `reword`, `edit`, `drop`.
- `--autosquash` сам складывает коммиты `fixup!` к нужным.
- `--onto` переносит срез ветки на другое основание.
- После rebase опубликованной ветки нужен `--force-with-lease`.

## Минимальный пример

```console
$ git log --oneline --graph --all
* 4b68bed M1
| * 8366b8f F2
| * e7336ef F1
|/
* 163d7c2 Base
$ git switch feature
$ git rebase main
Rebasing (1/2)Rebasing (2/2)Successfully rebased and updated refs/heads/feature.
$ git log --oneline --graph --all
* 7db17ca F2
* de2bf1f F1
* 4b68bed M1
* 163d7c2 Base
```

## Когда использовать и когда нет

| Ситуация | Выбор |
|---|---|
| Обновить свою локальную ветку на свежем `main` | `rebase` |
| Привести серию «wip»-коммитов к читаемой | `rebase -i` |
| Влить готовую ветку в общую | `merge` (или squash-слияние) |
| Ветка уже есть у коллег | не `rebase`, а `merge` |
| Нужно сохранить факт ответвления и слияния | `merge` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | rebase поверх ветки, конфликты, отмена |
| [2. Продвинутая теория](advanced.ru.md) | `rebase -i`, autosquash, `--onto`, `--exec`, `--update-refs` |
| [3. Экспертная теория](expert.ru.md) | как это работает, справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не созданы — `/learn git 06-rebase level 5` |
| 6. Тесты | пока не созданы — `/learn git 06-rebase level 6` |

## Связанные материалы

- Раньше: [02 · Ветки и слияния](../02-branching-and-merging/overview.ru.md), [03 · Удалённые репозитории](../03-remotes/overview.ru.md)
- Если что-то пошло не так: [04 · Отмена изменений](../04-undoing-changes/overview.ru.md)
- Процессы команды: [CI/CD: Git для CI/CD](../../../cicd/modules/02-git-workflows/overview.ru.md)
- Грязное дерево перед rebase: [07 · Stash и рабочие деревья](../07-stash-and-worktrees/overview.ru.md)
- Способы слияния в процессе: [08 · Процессы работы](../08-workflows/overview.ru.md)
- Откат неудачного rebase: [09 · Восстановление и bisect](../09-recovery-and-bisect/overview.ru.md)
- Тяжёлое переписывание истории: [12 · Переписывание истории](../12-rewriting-history/overview.ru.md)
