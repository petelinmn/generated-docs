---
title: "Stash и рабочие деревья: продвинутая теория"
lang: ru
track: git
kind: module
doc: advanced
slug: 07-stash-and-worktrees
part: 2
tags: [git, stash, worktree, context-switching]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Stash и рабочие деревья: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

## Индекс при возврате

```console
$ git stash -q
$ git stash pop --index -q          # restore the index too
$ git status -s
 M a.txt
M  b.txt
?? new.txt
```

Без `--index` всё возвращается как неиндексированные правки. Заодно `--index` может конфликтовать, если индекс изменился.

## Новые и игнорируемые файлы

```console
$ git stash -u -q                   # untracked files too
$ git status -s --ignored           # ignored files stay
!! debug.log
$ git stash pop -q
$ git stash -a -q                   # untracked and ignored
$ git status -s --ignored
$ ls -A | tr "\n" " "
.git .gitignore a.txt b.txt
```

`-u` (`--include-untracked`) прячет новые файлы, `-a` (`--all`) — ещё и игнорируемые. Без `-a` игнорируемые (`debug.log`) остаются на месте.

## Выборочный stash

```console
$ git stash push -m "wip: login" -- a.txt
Saved working directory and index state On main: wip: login
$ git stash list
stash@{0}: On main: wip: login
$ git status -s                     # only a.txt went away
M  b.txt
?? new.txt
```

`git stash push -- путь` прячет только указанные файлы, остальные остаются. `-p` выбирает фрагменты интерактивно, `--staged` (с Git 2.35) прячет только индекс.

```console
$ git stash --keep-index -q         # stash everything but leave the index in place
$ git status -s
M  b.txt
?? new.txt
```

`--keep-index` прячет всё, но оставляет индекс на месте — удобно проверить, что то, что вы собираетесь закоммитить, собирается без остального.

## Конфликт при pop

```console
$ git stash pop
Auto-merging a.txt
CONFLICT (content): Merge conflict in a.txt
On branch main
...
The stash entry is kept in case you need it again.
$ git stash list                    # still there
stash@{0}: WIP on main: ef4e69b Base
$ git status -s
UU a.txt
M  b.txt
?? new.txt
```

При конфликте запись **не удаляется**: решите конфликт, `git add`, а затем `git stash drop` вручную.

## Превратить stash в ветку

```console
$ git stash branch rescue           # new branch from the commit the stash was made on
Switched to a new branch 'rescue'
...
Dropped refs/stash@{0} (8394c5d055ba17a98fe1bc17ee0fae81e7f8698a)
$ git status -sb
## rescue
 M a.txt
M  b.txt
?? new.txt
```

`git stash branch имя` создаёт ветку от коммита, на котором был сделан stash, применяет запись и удаляет её. Конфликтов не будет, потому что основа та же.

## Восстановить удалённую запись

```console
$ git stash -q -m precious
$ git stash drop -q                 # oops
$ git fsck --no-reflogs --unreachable | grep commit | cut -c1-30
unreachable commit df4be65182a
unreachable commit d0c6fe2dab0
$ git log -1 --format=%s df4be65182ac04304dd5ec08e148afc2ad1a85a6
On main: precious
$ git stash store -m recovered df4be65182ac04304dd5ec08e148afc2ad1a85a6
$ git stash list
stash@{0}: recovered
```

Запись stash — обычный коммит; после `drop` он «неотслеживаем», но пока не собран мусор (`git gc`), `git fsck --unreachable` его найдёт, а `git stash store` вернёт в стек.

## Управление рабочими деревьями

```console
$ git worktree add ../again main
Preparing worktree (checking out 'main')
fatal: 'main' is already used by worktree at 'r'
$ git switch hotfix                  # from the main worktree
fatal: 'hotfix' is already used by worktree at 'hotfix'
```

Ветка может быть открыта только в одном дереве, иначе два каталога писали бы в один указатель. Для просмотра старой ревизии: `git worktree add --detach ../tmp <ревизия>`.

```console
$ git worktree add -q ../gone -b gone
$ rm -rf ../gone                     # deleted by hand
$ git worktree list
r    051c47e [main]
gone 051c47e [gone] prunable
$ git worktree prune -v
Removing worktrees/gone: gitdir file points to non-existent location
```

Каталог, удалённый вручную, остаётся в учёте со статусом `prunable`; `git worktree prune` чистит записи (это делает и `git gc` по истечении срока).

```console
$ git worktree lock ../lk --reason "on a usb drive"
$ git worktree remove ../lk
fatal: cannot remove a locked working tree, lock reason: on a usb drive
use 'remove -f -f' to override or unlock first
$ git worktree unlock ../lk
$ git worktree move ../lk ../lk2
$ git worktree list
r   051c47e [main]
lk2 051c47e [lk]
```

`lock` защищает дерево (например, на съёмном диске) от `remove` и `prune`; `move` переносит каталог, исправляя ссылки.

## Лучшие практики

- Дайте stash осмысленное сообщение; не копите записи неделями.
- Для долгой работы — ветка и коммит (`git commit -m "wip"`), потом переписать через `rebase -i`.
- `worktree` для ревью чужой ветки и запуска тестов, пока основное дерево занято.
- После работы: `git worktree remove`, а затем `git branch -d`.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [06 · Rebase](../06-rebase/advanced.ru.md)

## Источники

- [git-stash](https://git-scm.com/docs/git-stash)
- [git-worktree](https://git-scm.com/docs/git-worktree)
