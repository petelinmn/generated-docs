---
title: "Exercises: Undoing changes"
lang: en
track: git
kind: module
doc: exercises
slug: 04-undoing-changes
part: 1
tags: [git, restore, reset, revert, clean, undo, reflog]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Exercises: Undoing changes

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

## 1. 🟢 Changed your mind about staging

**Task:** you ran `git add a.txt b.txt`, but `b.txt` should go into another commit. Remove it from the index without losing the edits.

**Expected result:** `git status -s` shows `M  a.txt` and ` M b.txt`.

<details><summary>Hint</summary>

`git restore` with the index option.

</details>

<details><summary>Solution</summary>

```console
$ git restore --staged b.txt
$ git status -s
M  a.txt
 M b.txt
```

</details>

## 2. 🟢 Put the last commit back into the index

**Task:** the last commit was premature: return its changes to the index and delete the commit.

**Expected result:** the history is one commit shorter and the files are staged.

<details><summary>Hint</summary>

The `reset` mode that touches neither the index nor the working tree.

</details>

<details><summary>Solution</summary>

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

</details>

## 3. 🟡 Undoing a merge

**Task:** you merged `feature` into `main` and pushed. Undo the merge without rewriting history, then bring the branch back.

**Expected result:** after the revert `f.txt` is gone, after the second revert it is back.

<details><summary>Hint</summary>

`-m 1`, and then revert the revert.

</details>

<details><summary>Solution</summary>

```console
$ git revert HEAD                   # HEAD is a merge commit
error: commit cadd74ef596d0d5ec0c8c6fb1bfa8cddf27f89ed is a merge but no -m option was given.
fatal: revert failed
$ git revert -m 1 HEAD              # keep the first parent's line (main)
[main 55043ff] Revert "Merge branch 'f'"
```

```console
$ git revert -m 1 HEAD --no-edit
[main 2825f1c] Revert "Merge branch 'feature'"
$ git merge feature                 # bring the branch back
Already up to date.
$ ls
base.txt
m.txt
$ git revert HEAD --no-edit         # revert the revert instead
[main 68c6f15] Reapply "Merge branch 'feature'"
$ ls
base.txt
f.txt
m.txt
```

</details>

## 4. 🔴 Rescue edits after a mistake

**Task:** you ran `git add a.txt`, then `git reset --hard`. Find the lost contents.

**Expected result:** you printed the contents of `a.txt` that were in the index.

<details><summary>Hint</summary>

`git fsck` looks for objects with no references.

</details>

<details><summary>Solution</summary>

```console
$ echo precious > a.txt; git add a.txt
$ git reset --hard
HEAD is now at b3fe701 One
$ cat a.txt
base
$ git fsck --lost-found
dangling blob fbbdf22a3483e250b1a1ffe75e0dab4e58d7af3c
$ git show fbbdf22
precious
```

</details>
