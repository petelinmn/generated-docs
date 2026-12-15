---
title: "Stash and worktrees: basics"
lang: en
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

# Stash and worktrees: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked on Git 2.53 in an Ubuntu 26.04 container. Your hashes will differ; in the `worktree` output absolute paths are shortened to directory names.

## stash: hide and bring back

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

- `git stash` (the same as `git stash push`) hides changes of tracked files, both the index and the working tree, and returns the tree to `HEAD`.
- `git stash list` shows the stack.
- `git stash pop` brings back the latest entry and removes it; `git stash apply` brings it back but keeps the entry.
- The untracked `new.txt` stayed in place: by default it is not hidden.
- The edits of `b.txt` that were in the index came back **not** in the index. To keep the index, `git stash pop --index`.

## Give an entry a name

```bash
git stash push -m "wip: login form"
```

Without a message the entry is called `WIP on branch: hash subject`; with a dozen entries they are indistinguishable.

## worktree: a second branch alongside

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

`git worktree add ../hotfix -b hotfix` creates the directory `../hotfix` with a new branch. The main directory `r` is untouched: you can leave a build, running tests and open files there.

An additional worktree is a full working directory: edit, commit, `git push`. Commits are visible in all worktrees because the object database is shared.

`../hotfix/.git` is a file with a path to the shared repository, not a copy of history.

## Removing a worktree

```console
$ git worktree remove ../hotfix
$ git worktree list
r 051c47e [main]
$ git branch -d hotfix               # the branch is not removed with the worktree
error: the branch 'hotfix' is not fully merged
hint: If you are sure you want to delete it, run 'git branch -D hotfix'
```

`git worktree remove` deletes the directory (if it has no uncommitted edits) and the registration. The branch stays: it is an ordinary one now, and can be merged or deleted.

## What to choose

| Task | Tool |
|---|---|
| A one-minute detour | `stash` |
| The branch lives long | `worktree` |
| Unfinished work must be kept for long | a commit on a personal branch |

## Beginner mistakes

- ❌ Forgetting a stash entry and losing work in the list → ✅ a meaningful message with `-m`, a periodic `git stash list`.
- ❌ `git stash` and expecting new files to be hidden → ✅ `-u`.
- ❌ Deleting a worktree directory with `rm -rf` → ✅ `git worktree remove` (or `prune` afterwards).

## Related materials

- [Advanced](advanced.en.md)
- [02 · Branching and merging](../02-branching-and-merging/basics.en.md)

## Sources

- [Pro Git: Stashing and Cleaning](https://git-scm.com/book/en/v2/Git-Tools-Stashing-and-Cleaning)
- [git-stash](https://git-scm.com/docs/git-stash)
- [git-worktree](https://git-scm.com/docs/git-worktree)
