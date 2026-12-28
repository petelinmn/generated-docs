---
title: "Отмена изменений"
lang: ru
track: git
kind: module
doc: overview
slug: 04-undoing-changes
part: 1
levels: [1, 2, 3, 4]
tags: [git, restore, reset, revert, clean, undo, reflog]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Отмена изменений

🌐 **Русский** · [English](overview.en.md)

> Модуль: как отменять изменения в Git на каждом этапе — в рабочем каталоге, в индексе, в локальных коммитах и в уже опубликованных.

## Коротко

В Git «отменить» значит разное, смотря **где** лежит изменение. Правка в файле, добавленная в индекс, локальный коммит и коммит, который уже отправлен коллегам, исправляются разными командами. Главное правило: то, что ещё не опубликовано, можно переписывать (`restore`, `reset`); то, что опубликовано, исправляют **новым** коммитом (`revert`).

## Ключевые идеи

- `git restore` работает с **файлами**: убирает из индекса (`--staged`) или возвращает содержимое (`--worktree`).
- `git reset` двигает **ветку** (и, в зависимости от режима, индекс и рабочий каталог).
- `git revert` не стирает историю, а создаёт коммит с обратным изменением, поэтому безопасен для общих веток.
- `git clean` удаляет неотслеживаемые файлы: это единственная из команд, которой нечего возвращать из репозитория.
- `reset --hard` и `restore` стирают несохранённые правки безвозвратно; закоммиченное можно вернуть через `reflog`.
- Сначала сухой прогон: `git clean -n`, `git push --dry-run`.

## Минимальный пример

```console
$ git status -s
M  a.txt
 M b.txt
$ git restore --staged a.txt        # unstage: the file stays modified
$ git status -s
 M a.txt
 M b.txt
$ git restore a.txt                 # discard the edit: back to the index version
$ git status -s
 M b.txt
$ git restore --source=HEAD~1 a.txt # take the file from an older commit
$ cat a.txt
a
$ git status -s
 M a.txt
 M b.txt
```

## Когда использовать и когда нет

| Ситуация | Команда |
|---|---|
| Убрать файл из индекса, правки оставить | `git restore --staged файл` |
| Выбросить правки в файле | `git restore файл` |
| Переделать последний локальный коммит | `git reset --soft HEAD~1` или `git commit --amend` |
| Отменить коммит, который уже в общей ветке | `git revert` |
| Стереть неотслеживаемые файлы | `git clean -n`, затем `-f` |
| Отменить слияние, которое уже отправили | `git revert -m 1` (и помнить про повторное слияние) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | `restore`, режимы `reset`, `revert`, `clean` |
| [2. Продвинутая теория](advanced.ru.md) | reflog как страховка, отмена слияния, диапазоны, конфликты |
| [3. Экспертная теория](expert.ru.md) | справочник, ORIG_HEAD, потерянные blob, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не созданы — `/learn git 04-undoing-changes level 5` |
| 6. Тесты | пока не созданы — `/learn git 04-undoing-changes level 6` |

## Связанные материалы

- Раньше: [01 · Основы Git](../01-basics/overview.ru.md), [03 · Удалённые репозитории](../03-remotes/overview.ru.md)
- Слияния и их отмена: [02 · Ветки и слияния](../02-branching-and-merging/overview.ru.md)
- Найти, что отменять: [05 · Изучение истории](../05-exploring-history/overview.ru.md)
- Править локальную историю: [06 · Rebase](../06-rebase/overview.ru.md)
- Найти потерянное: [09 · Восстановление и bisect](../09-recovery-and-bisect/overview.ru.md)
