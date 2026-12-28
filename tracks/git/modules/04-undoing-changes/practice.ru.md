---
title: "Практикум: отмена изменений"
lang: ru
track: git
kind: module
doc: practice
slug: 04-undoing-changes
part: 1
tags: [git, restore, reset, revert, clean, undo, reflog]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Практикум: отмена изменений

🌐 **Русский** · [English](practice.en.md)

`restore`, три режима `reset`, `revert`, `clean`, `reflog` и отмена слияния. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Настройки Git берутся из временного файла, поэтому ваш глобальный конфиг не меняется. Переменные действуют до закрытия терминала.

```bash
git --version
mkdir /tmp/git-practice-04 && cd /tmp/git-practice-04   # a new, empty folder
export GIT_CONFIG_GLOBAL="$PWD/gitconfig" GIT_CONFIG_NOSYSTEM=1 GIT_PAGER=cat   # an isolated configuration
git config --global user.name "Ann Dev"
git config --global user.email ann@example.com
git config --global init.defaultBranch main
git config --global core.autocrlf false
git config --global advice.detachedHead false
```

```text
git version 2.50.1.windows.1
```

## Часть 1. restore: индекс и рабочая папка

```bash
git init -q shop && cd shop
echo v1 > a.txt && git add . && git commit -qm "v1"
echo v2 > a.txt && git commit -qam "v2"
echo edit >> a.txt && git add a.txt
git status -s
git restore --staged a.txt        # unstage: the file stays modified
git status -s
git restore a.txt                 # discard the edit: cannot be recovered
git status -s
git restore --source=HEAD~1 a.txt # take the file from an older commit
cat a.txt
git restore a.txt
```

```text
M  a.txt
 M a.txt
v1
```

## Часть 2. reset: soft, mixed, hard

```bash
echo v3 > a.txt && git commit -qam "v3"
git reset --soft HEAD~1; git status -s; git commit -qm "v3 again"     # only the branch moved: still staged
git reset HEAD~1;        git status -s; git commit -qam "v3 again"    # mixed: the index moved too
git reset --hard HEAD~1; git status -s; cat a.txt                     # everything moved: edits are gone
git log --oneline
```

```text
M  a.txt
Unstaged changes after reset:
M	a.txt
 M a.txt
HEAD is now at 350f194 v2
v2
350f194 v2
63f3cbd v1
```

## Часть 3. reflog: вернуть потерянное

```bash
git reflog | head -3
git reset -q --hard 'HEAD@{1}'    # back to where HEAD was one step ago
git log --oneline
```

```text
350f194 HEAD@{0}: reset: moving to HEAD~1
251db7b HEAD@{1}: commit: v3 again
350f194 HEAD@{2}: reset: moving to HEAD~1
251db7b v3 again
350f194 v2
63f3cbd v1
```

**Проверка:** коммит, «удалённый» через `reset --hard`, вернулся: reflog помнит прежние положения HEAD.

## Часть 4. revert: отмена в общей истории

```bash
git revert HEAD --no-edit | head -1     # a new commit with the opposite change
git log --oneline
cat a.txt
```

```text
[main dd16eee] Revert "v3 again"
dd16eee Revert "v3 again"
251db7b v3 again
350f194 v2
63f3cbd v1
v2
```

## Часть 5. Отмена слияния

```bash
git switch -qc feature && echo f > f.txt && git add . && git commit -qm "Feature"
git switch -q main && git merge -q --no-ff feature -m "Merge feature"
git revert -m 1 --no-edit HEAD | head -1    # -m 1: keep the first parent, main
ls
```

```text
[main 167b24c] Revert "Merge feature"
a.txt
```

## Часть 6. clean: неотслеживаемые файлы

```bash
echo '*.log' > .gitignore && git add . && git commit -qm "Ignore logs"
echo t > tmp.txt; echo l > x.log; mkdir build && echo o > build/out
git clean -n                      # dry run: untracked files only
git clean -nd                     # directories too
git clean -ndx                    # ignored files too
git clean -fd                     # do it: x.log is ignored and survives
ls
```

```text
Would remove tmp.txt
Would remove build/
Would remove tmp.txt
Would remove build/
Would remove tmp.txt
Would remove x.log
Removing build/
Removing tmp.txt
a.txt
x.log
```

## Убрать за собой

```bash
cd ~ && rm -rf /tmp/git-practice-04
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM GIT_PAGER
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
