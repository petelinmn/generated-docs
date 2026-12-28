---
title: "Практикум: rebase"
lang: ru
track: git
kind: module
doc: practice
slug: 06-rebase
part: 2
tags: [git, rebase, interactive-rebase, autosquash, history-rewriting]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Практикум: rebase

🌐 **Русский** · [English](practice.en.md)

Перенос ветки на новое основание, конфликт, autosquash, `--onto`, проверка каждого коммита и стопка веток. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Настройки Git берутся из временного файла, поэтому ваш глобальный конфиг не меняется. Переменные действуют до закрытия терминала.

```bash
git --version
mkdir /tmp/git-practice-06 && cd /tmp/git-practice-06   # a new, empty folder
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

## Часть 1. Перенос ветки

```bash
git init -q shop && cd shop
echo base > base.txt && git add . && git commit -qm "Base"
git switch -qc feature
echo 1 > f1.txt && git add . && git commit -qm "F1"
echo 2 > f2.txt && git add . && git commit -qm "F2"
git switch -q main && echo m > m1.txt && git add . && git commit -qm "M1"
git log --oneline --graph --all
git switch -q feature
git rebase main
git log --oneline --graph --all
git reflog -3                              # the old commits are still reachable from here
git switch -q main && git merge --ff-only feature | head -2
git branch -q -d feature
```

```text
* 7af8dbf F2
* 688b6de F1
| * 35d864d M1
|/
* 9d1670f Base
Rebasing (1/2)Rebasing (2/2)Successfully rebased and updated refs/heads/feature.
* 4826824 F2
* 229c134 F1
* 35d864d M1
* 9d1670f Base
4826824 HEAD@{0}: rebase (finish): returning to refs/heads/feature
4826824 HEAD@{1}: rebase (pick): F2
229c134 HEAD@{2}: rebase (pick): F1
Updating 35d864d..4826824
Fast-forward
```

**Проверка:** история линейная, а у коммитов F1 и F2 новые идентификаторы.

## Часть 2. Конфликт

```bash
git switch -qc topic && echo from-topic > c.txt && git add . && git commit -qm "T1"
git switch -q main && echo from-main > c.txt && git add . && git commit -qm "M2"
git switch -q topic
git rebase main
git status --short
echo merged > c.txt && git add c.txt
GIT_EDITOR=true git rebase --continue      # GIT_EDITOR=true keeps the commit message
git log --oneline -3
```

```text
Auto-merging c.txt
CONFLICT (add/add): Merge conflict in c.txt
Rebasing (1/1)error: could not apply cf3340a... T1
hint: Resolve all conflicts manually, mark them as resolved with
hint: "git add/rm <conflicted_files>", then run "git rebase --continue".
hint: You can instead skip this commit: run "git rebase --skip".
hint: To abort and get back to the state before "git rebase", run "git rebase --abort".
hint: Disable this message with "git config set advice.mergeConflict false"
Could not apply cf3340a... # T1
AA c.txt
[detached HEAD 770b3bd] T1
 1 file changed, 1 insertion(+), 1 deletion(-)
Successfully rebased and updated refs/heads/topic.
770b3bd T1
f9c0817 M2
4826824 F2
```

Отмена на середине возвращает ветку в прежнее состояние.

```bash
git switch -qc t2 main && echo t2 > c.txt && git commit -qam "T2"
git switch -q main && echo m3 > c.txt && git commit -qam "M3"
git switch -q t2
git rebase main 2>&1 | grep 'Could not apply'
git rebase --abort
git log --oneline -1
git status --short --branch
```

```text
Could not apply 801adb9... # T2
801adb9 T2
## t2
```

## Часть 3. fixup и autosquash

```bash
git switch -qc cart main
echo cart > cart.txt && git add . && git commit -qm "Add cart"
echo coupon > coupon.txt && git add . && git commit -qm "Add coupon"
echo "typo fixed" >> cart.txt && git add . && git commit -q --fixup HEAD~1
git log --oneline -3
GIT_SEQUENCE_EDITOR=true git rebase -q -i --autosquash main    # accept the prepared todo list
git log --oneline -3                                           # the fixup is folded into "Add cart"
```

```text
2085859 fixup! Add cart
243cb03 Add coupon
53a79c1 Add cart
b748102 Add coupon
7402fab Add cart
fd23af5 M3
```

## Часть 4. --onto: переносим часть ветки

```bash
git switch -qc parent main && echo p > p.txt && git add . && git commit -qm "Parent work"
git switch -qc child      && echo c > child.txt && git add . && git commit -qm "Child work"
git log --oneline main..child                  # both commits
git rebase --onto main parent child            # take only what comes after parent
git log --oneline main..child                  # one commit
```

```text
8170905 Child work
e9938b9 Parent work
Rebasing (1/1)Successfully rebased and updated refs/heads/child.
6b322da Child work
```

## Часть 5. Проверка каждого коммита

```bash
git switch -q cart
git rebase --exec 'test -f cart.txt' main      # runs the check after each commit, stops at the first failure
```

```text
Rebasing (2/4)Executing: test -f cart.txt
Rebasing (3/4)Rebasing (4/4)Executing: test -f cart.txt
Successfully rebased and updated refs/heads/cart.
```

## Часть 6. Стопка веток

```bash
git switch -qc step1 main && echo 1 > s1.txt && git add . && git commit -qm "Step 1"
git switch -qc step2      && echo 2 > s2.txt && git add . && git commit -qm "Step 2"
git switch -q main && echo n > n.txt && git add . && git commit -qm "News"
git switch -q step2
git rebase --update-refs main                  # step1 moves together with step2
git log --oneline --decorate -4
```

```text
Rebasing (1/3)Rebasing (2/3)Rebasing (3/3)Successfully rebased and updated refs/heads/step2.
Updated the following refs with --update-refs:
	refs/heads/step1
2f860d6 (HEAD -> step2) Step 2
38a0ce0 (step1) Step 1
5a4e3db (main) News
fd23af5 M3
```

**Проверка:** ветка `step1` стоит на новом коммите под `step2`.

## Убрать за собой

```bash
cd ~ && rm -rf /tmp/git-practice-06
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM GIT_PAGER
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
