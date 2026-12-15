---
title: "Отмена изменений: базовая теория"
lang: ru
track: git
kind: module
doc: basics
slug: 04-undoing-changes
part: 1
tags: [git, restore, reset, revert, clean, undo, reflog]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Отмена изменений: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены на Git 2.53 в контейнере Ubuntu 26.04. Хеши в выводе у вас будут другими.

## Где находится изменение

У правки три возможных места: рабочий каталог, индекс, история. Команда зависит от того, откуда и куда вы хотите вернуться.

```mermaid
flowchart LR
    W[Рабочий каталог] -- git add --> I[Индекс]
    I -- git commit --> H[Коммит HEAD]
    I -- "restore --staged" --> W
    H -- "restore" --> W
    H -- "reset --soft" --> I
```

## restore: вернуть файл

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

- `git restore файл` берёт содержимое из индекса и **затирает** правку в рабочем каталоге.
- `git restore --staged файл` убирает файл из индекса; правка остаётся в каталоге.
- `--source=коммит` берёт содержимое из любого коммита или ветки.

Это новые команды вместо перегруженных `checkout -- файл` и `reset файл`; старые работают, но `restore` понятнее.

## reset: передвинуть ветку

```console
$ git log --oneline
570d4b4 Three
c3b8f84 Two
57fe232 One
$ git reset --soft HEAD~1           # only the branch moves
$ git status -s
M  a.txt
 M b.txt
$ git reset HEAD~1                  # mixed (default): the branch and the index move
$ git status -s
 M a.txt
 M b.txt
$ git reset --hard HEAD~1           # everything moves; edits are gone
HEAD is now at c3b8f84 Two
```

| Режим | Ветка | Индекс | Рабочий каталог |
|---|---|---|---|
| `--soft` | двигается | не меняется | не меняется |
| `--mixed` (по умолчанию) | двигается | сбрасывается | не меняется |
| `--hard` | двигается | сбрасывается | сбрасывается |

`--hard` — единственный режим, который уничтожает несохранённые правки.

## revert: отменить, не стирая историю

```console
$ git revert HEAD --no-edit
[main eeab6d9] Revert "Three"
 Date: Mon Dec 14 10:05:00 2026 +0000
 1 file changed, 1 deletion(-)
$ git log --oneline
eeab6d9 Revert "Three"
912b11d Three
c3b8f84 Two
57fe232 One
```

`revert` создаёт новый коммит с обратным изменением. Старый коммит остаётся в истории, поэтому команда безопасна для веток, которыми пользуются другие.

## clean: убрать неотслеживаемое

```console
$ git clean -n                      # dry run: only untracked files
Would remove junk.txt
$ git clean -nd                     # directories too
Would remove junk.txt
Would remove tmpdir/
$ git clean -ndx                    # ignored files too
Would remove junk.txt
Would remove tmpdir/
Would remove x.log
$ git clean -fd                     # do it: x.log is ignored and survives
Removing junk.txt
Removing tmpdir/
```

По умолчанию `clean` отказывается работать без `-f`, поэтому сначала смотрите `-n`. Игнорируемые файлы удаляются только с `-x`.

## Что выбрать

| Нужно | Команда |
|---|---|
| Вернуть один файл | `restore` |
| Убрать последний локальный коммит, правки оставить | `reset --soft HEAD~1` |
| Убрать последний локальный коммит и правки | `reset --hard HEAD~1` |
| Отменить опубликованный коммит | `revert` |

## Ошибки новичка

- ❌ `git reset --hard`, «чтобы всё починилось» → ✅ сначала `git status` и `git stash`: `--hard` стирает правки без возможности вернуть.
- ❌ `reset` на ветке, которую уже забрали коллеги → ✅ используйте `revert`.
- ❌ `git clean -fd` без `-n` → ✅ сначала посмотрите, что будет удалено.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Основы Git](../01-basics/basics.ru.md)

## Источники

- [Pro Git: Undoing Things](https://git-scm.com/book/en/v2/Git-Basics-Undoing-Things)
- [git-restore](https://git-scm.com/docs/git-restore)
- [git-reset](https://git-scm.com/docs/git-reset)
- [git-revert](https://git-scm.com/docs/git-revert)
- [git-clean](https://git-scm.com/docs/git-clean)
