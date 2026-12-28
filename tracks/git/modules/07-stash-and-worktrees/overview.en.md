---
title: "Stash and worktrees"
lang: en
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

# Stash and worktrees

🌐 [Русский](overview.ru.md) · **English**

> Module: how to set aside unfinished work (`stash`) and how to keep several branches open at once in different directories (`worktree`).

## In a nutshell

An urgent fix will not wait until you finish the current task. There are two ways to switch. **`git stash`** hides uncommitted changes on a stack and gives you a clean tree. **`git worktree`** creates an additional working directory on the same object database: the second branch is open in a neighboring folder, nothing is hidden and nothing is switched.

## Key ideas

- `stash` is a stack of temporary commits: `stash@{0}` is the latest.
- `pop` = `apply` + `drop`; on a conflict the entry is **kept**.
- By default only tracked files go into the stash; new files need `-u`, ignored ones `-a`.
- `pop` does not restore the index unless you pass `--index`.
- A branch can be checked out in only one worktree.
- Additional worktrees share objects and branches with the main one: a commit in one is visible in the other.
- A worktree removed by hand stays registered until `git worktree prune`.

## Minimal example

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

## When to use it and when not

| Situation | Choice |
|---|---|
| Switch quickly for a few minutes | `stash` |
| Work on another branch for long, the build is slow | `worktree` |
| Keep work for a long time | a commit on a separate branch, not a stash |
| Compare two versions side by side, run both | `worktree` |
| Run tests on an old revision | `worktree add --detach` |

## Material levels

| Level | Contents |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | `stash`, `pop`, `list`, `worktree add` |
| [2. Advanced](advanced.en.md) | `--index`, `-u`, `-a`, selective stash, conflicts, `branch`, managing worktrees |
| [3. Expert](expert.en.md) | how stash is built, reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn git 07-stash-and-worktrees level 5` |
| 6. Tests | not generated yet — `/learn git 07-stash-and-worktrees level 6` |

## Related materials

- Earlier: [01 · Git basics](../01-basics/overview.en.md), [02 · Branching and merging](../02-branching-and-merging/overview.en.md)
- Lost contents: [04 · Undoing changes](../04-undoing-changes/overview.en.md)
- Before a rebase: [06 · Rebase](../06-rebase/overview.en.md)
- Recovering what was dropped: [09 · Recovery and bisect](../09-recovery-and-bisect/overview.en.md)
