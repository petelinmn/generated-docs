---
title: "Stash и рабочие деревья: базовая теория"
lang: ru
track: git
kind: module
doc: basics
slug: 07-stash-and-worktrees
part: 2
tags: [git, stash, worktree, context-switching]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Stash и рабочие деревья: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены на Git 2.53 в контейнере Ubuntu 26.04. Хеши у вас будут другими; в выводе `worktree` абсолютные пути сокращены до имён каталогов.

## stash: спрятать и вернуть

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

- `git stash` (то же, что `git stash push`) прячет изменения отслеживаемых файлов — и индекса, и рабочего каталога — и возвращает дерево к `HEAD`.
- `git stash list` показывает стек.
- `git stash pop` возвращает последнюю запись и удаляет её; `git stash apply` возвращает, но запись остаётся.
- Неотслеживаемый `new.txt` остался на месте: по умолчанию он не прячется.
- Правки `b.txt`, которые были в индексе, вернулись **не** в индекс. Чтобы сохранить индекс, `git stash pop --index`.

## Дать записи имя

```bash
git stash push -m "wip: форма входа"
```

Без сообщения запись называется `WIP on ветка: хеш тема`; с десятком записей они неразличимы.

## worktree: вторая ветка рядом

```console
$ git worktree add ../hotfix -b hotfix
Preparing worktree (new branch 'hotfix')
HEAD is now at 051c47e Base
$ git worktree list
r      051c47e [main]
hotfix 051c47e [hotfix]
$ cat ../hotfix/.git                 # a file, not a directory
gitdir: /path/to/r/.git/worktrees/hotfix
```

`git worktree add ../hotfix -b hotfix` создаёт каталог `../hotfix` с новой веткой. Основной каталог `r` не тронут: можно оставить там сборку, запущенные тесты и открытые файлы.

Дополнительное дерево — полноценный рабочий каталог: правьте, коммитьте, `git push`. Коммиты видны во всех деревьях, потому что база объектов общая.

Каталог в `../hotfix/.git` — это файл с путём к общему репозиторию, а не копия истории.

## Убрать дерево

```console
$ git worktree remove ../hotfix
$ git worktree list
r 051c47e [main]
$ git branch -d hotfix               # the branch is not removed with the worktree
error: the branch 'hotfix' is not fully merged
hint: If you are sure you want to delete it, run 'git branch -D hotfix'
```

`git worktree remove` удаляет каталог (если в нём нет незакоммиченных правок) и регистрацию. Ветка остаётся: теперь она обычная, и её можно слить или удалить.

## Что выбрать

| Задача | Инструмент |
|---|---|
| Минутная отлучка | `stash` |
| Ветка живёт долго | `worktree` |
| Незавершённое нужно сохранить надолго | коммит в личной ветке |

## Ошибки новичка

- ❌ Забыть про запись в stash и потерять работу в списке → ✅ осмысленное сообщение через `-m`, периодический `git stash list`.
- ❌ `git stash` и ждать, что новые файлы спрячутся → ✅ `-u`.
- ❌ Удалить каталог дерева через `rm -rf` → ✅ `git worktree remove` (или `prune` потом).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Ветки и слияния](../02-branching-and-merging/basics.ru.md)

## Источники

- [Pro Git: Stashing and Cleaning](https://git-scm.com/book/en/v2/Git-Tools-Stashing-and-Cleaning)
- [git-stash](https://git-scm.com/docs/git-stash)
- [git-worktree](https://git-scm.com/docs/git-worktree)
