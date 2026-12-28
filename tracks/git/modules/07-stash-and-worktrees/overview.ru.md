---
title: "Stash и рабочие деревья"
lang: ru
track: git
kind: module
doc: overview
slug: 07-stash-and-worktrees
part: 2
levels: [1, 2, 3, 4]
tags: [git, stash, worktree, context-switching]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Stash и рабочие деревья

🌐 **Русский** · [English](overview.en.md)

> Модуль: как отложить незаконченную работу (`stash`) и как держать несколько веток одновременно в разных каталогах (`worktree`).

## Коротко

Срочная правка не ждёт, пока вы закончите текущую. Есть два способа переключиться. **`git stash`** прячет незакоммиченные изменения в стек и возвращает чистое дерево. **`git worktree`** создаёт дополнительный рабочий каталог на той же базе объектов: вторая ветка открыта в соседней папке, ничего не прячется и не переключается.

## Ключевые идеи

- `stash` — стек временных коммитов: `stash@{0}` — последний.
- `pop` = `apply` + `drop`; при конфликте запись **сохраняется**.
- По умолчанию в stash попадают только отслеживаемые файлы; для новых нужен `-u`, для игнорируемых `-a`.
- `pop` не восстанавливает индекс, если не указать `--index`.
- Одна ветка может быть открыта только в одном рабочем дереве.
- Дополнительные деревья делят объекты и ветки с основным: коммит в одном виден в другом.
- Удалённое вручную дерево остаётся в учёте до `git worktree prune`.

## Минимальный пример

```console
$ git status -s
 M a.txt
M  b.txt
?? new.txt
$ git stash
Saved working directory and index state WIP on main: af0943f Base
$ git status -s                     # tracked changes are gone, untracked stays
?? new.txt
$ git stash list
stash@{0}: WIP on main: af0943f Base
$ git stash pop -q                  # apply and drop
$ git status -s                     # b.txt is no longer staged
 M a.txt
 M b.txt
?? new.txt
```

## Когда использовать и когда нет

| Ситуация | Выбор |
|---|---|
| Быстро переключиться на несколько минут | `stash` |
| Работа на другой ветке надолго, сборка долгая | `worktree` |
| Сохранить работу надолго | коммит в отдельной ветке, не stash |
| Сравнить две версии рядом, запустить обе | `worktree` |
| Запустить тесты на старой ревизии | `worktree add --detach` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | `stash`, `pop`, `list`, `worktree add` |
| [2. Продвинутая теория](advanced.ru.md) | `--index`, `-u`, `-a`, выборочный stash, конфликты, `branch`, управление деревьями |
| [3. Экспертная теория](expert.ru.md) | устройство stash, справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не созданы — `/learn git 07-stash-and-worktrees level 5` |
| 6. Тесты | пока не созданы — `/learn git 07-stash-and-worktrees level 6` |

## Связанные материалы

- Раньше: [01 · Основы Git](../01-basics/overview.ru.md), [02 · Ветки и слияния](../02-branching-and-merging/overview.ru.md)
- Потерянное содержимое: [04 · Отмена изменений](../04-undoing-changes/overview.ru.md)
- Перед rebase: [06 · Rebase](../06-rebase/overview.ru.md)
- Восстановление сброшенного: [09 · Восстановление и bisect](../09-recovery-and-bisect/overview.ru.md)
