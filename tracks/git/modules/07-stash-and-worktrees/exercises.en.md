---
title: "Exercises: Stash and worktrees"
lang: en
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

# Exercises: Stash and worktrees

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

## 1. 🟢 An urgent fix

**Task:** you have uncommitted edits in `a.txt` and a new file `new.txt`. Stash everything, including the new file, then bring it back.

**Expected result:** after `stash` the tree is clean; after `pop` the files are back.

<details><summary>Hint</summary>

The option for untracked files.

</details>

<details><summary>Solution</summary>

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

## 2. 🟡 One file

**Task:** stash only `a.txt` with a clear message; `b.txt` in the index must stay.

**Expected result:** the list has an entry "wip: login", `b.txt` is still staged.

<details><summary>Hint</summary>

`stash push` with `-m` and a path.

</details>

<details><summary>Solution</summary>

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

## 3. 🟡 Do not lose the index

**Task:** `b.txt` is staged. Stash your work and bring it back so that it is staged again.

**Expected result:** `M  b.txt` after the return.

<details><summary>Hint</summary>

An option of `pop`.

</details>

<details><summary>Solution</summary>

```console
$ git stash -q
$ git stash pop --index -q          # restore the index too
$ git status -s
 M a.txt
M  b.txt
?? new.txt
```

</details>

## 4. 🔴 A parallel branch

**Task:** create a second worktree with a branch `hotfix`, check that `main` cannot be opened in it, and remove the worktree properly.

**Expected result:** `list` shows two worktrees; trying to open `main` gives an error; after `remove` one remains.

<details><summary>Hint</summary>

`worktree add`, `list`, `remove`.

</details>

<details><summary>Solution</summary>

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

## 5. 🔴 Recover an entry

**Task:** you accidentally ran `git stash drop`. Put the entry back on the stack.

**Expected result:** `git stash list` shows the entry again.

<details><summary>Hint</summary>

`git fsck --unreachable`.

</details>

<details><summary>Solution</summary>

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
