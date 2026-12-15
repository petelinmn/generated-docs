---
title: "Упражнения: Stash и рабочие деревья"
lang: ru
track: git
kind: module
doc: exercises
slug: 07-stash-and-worktrees
part: 2
tags: [git, stash, worktree, context-switching]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Упражнения: Stash и рабочие деревья

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Срочная правка

**Задача:** у вас незакоммиченные правки в `a.txt` и новый файл `new.txt`. Спрячьте всё, включая новый файл, а затем верните.

**Ожидаемый результат:** после `stash` дерево чистое; после `pop` файлы на месте.

<details><summary>Подсказка</summary>

Ключ для неотслеживаемых файлов.

</details>

<details><summary>Решение</summary>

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

</details>

## 2. 🟡 Один файл

**Задача:** спрячьте только `a.txt` с понятным сообщением; `b.txt` в индексе должен остаться.

**Ожидаемый результат:** в списке запись «wip: login», `b.txt` всё ещё в индексе.

<details><summary>Подсказка</summary>

`stash push` с `-m` и путём.

</details>

<details><summary>Решение</summary>

```console
$ git stash push -m "wip: login" -- a.txt
Saved working directory and index state On main: wip: login
$ git stash list
stash@{0}: On main: wip: login
$ git status -s                     # only a.txt went away
M  b.txt
?? new.txt
```

</details>

## 3. 🟡 Не потерять индекс

**Задача:** файл `b.txt` добавлен в индекс. Спрячьте работу и верните так, чтобы он снова был в индексе.

**Ожидаемый результат:** `M  b.txt` после возврата.

<details><summary>Подсказка</summary>

Ключ у `pop`.

</details>

<details><summary>Решение</summary>

```console
$ git stash -q
$ git stash pop --index -q          # restore the index too
$ git status -s
 M a.txt
M  b.txt
?? new.txt
```

</details>

## 4. 🔴 Параллельная ветка

**Задача:** создайте второе рабочее дерево с веткой `hotfix`, убедитесь, что `main` в нём открыть нельзя, и корректно уберите дерево.

**Ожидаемый результат:** `list` показывает два дерева; попытка открыть `main` даёт ошибку; после `remove` остаётся одно.

<details><summary>Подсказка</summary>

`worktree add`, `list`, `remove`.

</details>

<details><summary>Решение</summary>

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

```console
$ git worktree add ../again main
Preparing worktree (checking out 'main')
fatal: 'main' is already used by worktree at 'r'
$ git switch hotfix                  # from the main worktree
fatal: 'hotfix' is already used by worktree at 'hotfix'
```

```console
$ git worktree remove ../hotfix
$ git worktree list
r 051c47e [main]
$ git branch -d hotfix               # the branch is not removed with the worktree
error: the branch 'hotfix' is not fully merged
hint: If you are sure you want to delete it, run 'git branch -D hotfix'
```

</details>

## 5. 🔴 Восстановить запись

**Задача:** вы случайно выполнили `git stash drop`. Верните запись в стек.

**Ожидаемый результат:** `git stash list` снова показывает запись.

<details><summary>Подсказка</summary>

`git fsck --unreachable`.

</details>

<details><summary>Решение</summary>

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

</details>
