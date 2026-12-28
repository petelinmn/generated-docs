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
updated: 2026-12-28
---

# Stash and worktrees: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

## What this module is about

In [module 04](../04-undoing-changes/basics.en.md) changes were undone. But often the work must not be undone but **set aside**: urgently switch to another task without committing half-finished code. By the end of the module the reader can:

- hide and bring back work through `git stash` (with untracked files and a message);
- create a second working directory through `git worktree`;
- choose between `stash`, `worktree` and a commit on a personal branch;
- safely remove working directories and entries.

## The model: a drawer and a second desk

A developer works at one desk (the working tree) on one branch. If an urgent task arrives there are two ways out. **`stash`** is a desk drawer: unfinished work is put in the drawer (a stack of entries), the desk becomes clean and later the work is taken out again. **`worktree`** is a second desk: a directory with another branch alongside and both desks share one repository database (`.git`). The work is not hidden but stays in its place. A third way is simply a draft commit on a personal branch: it is more reliable than a stack entry that is easy to forget.

```mermaid
flowchart LR
  A["feature (unfinished)"] -->|"stash push -u"| S["stash stack"]
  S -->|"stash pop --index"| A
  R[("repository .git")] --- A
  R --- H["worktree ../hotfix"]
```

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

## A scenario: an urgent fix in the middle of work

The branch `feature/discounts` holds unfinished work: a change already in the index and a new file `notes.txt`. An urgent bug arrives in `main`. The work can neither be committed as it is nor lost. Two ways: hide it (`stash`) or do not hide it at all and fix in a separate working directory (`worktree`). The example does both.

```bash
git init -q shop && cd shop
printf 'version=1\n' > app.cfg
printf 'currency=USD\n' > shop.cfg
git add . && git commit -qm "Initial"
git switch -qc feature/discounts
echo 'discount=5' >> shop.cfg
echo 'draft notes' > notes.txt
git add shop.cfg
echo "--- urgent bug in main: hide unfinished work (including the new file)"
git stash push -u -m "wip: discounts"
git status --short
git stash list
echo "--- fix in a separate worktree, the feature branch stays untouched"
git worktree add -q ../hotfix -b hotfix main
echo 'version=2' > ../hotfix/app.cfg
git -C ../hotfix commit -qam "Hotfix: bump version"
git worktree list | awk '{n=split($1,p,"/"); print p[n], $3}'
git worktree remove ../hotfix
git switch -q main && git merge -q --ff-only hotfix && git branch -d hotfix
echo "--- back to the feature: restore the work with the index"
git switch -q feature/discounts
git stash pop --index -q
git status --short
git stash list | wc -l
```

```text
--- urgent bug in main: hide unfinished work (including the new file)
Saved working directory and index state On feature/discounts: wip: discounts
stash@{0}: On feature/discounts: wip: discounts
--- fix in a separate worktree, the feature branch stays untouched
shop [feature/discounts]
hotfix [hotfix]
Deleted branch hotfix (was 45e3f96).
--- back to the feature: restore the work with the index
M  shop.cfg
?? notes.txt
0
```

### Walkthrough

- `git stash push -u -m "wip: discounts"` hides both the tracked changes and the untracked `notes.txt` (`-u`) and the message helps tell the entry apart in `git stash list`. The status is empty afterwards.
- `git worktree add ../hotfix -b hotfix main` creates a second directory with a new branch from `main`; the fix is made there and does not disturb the original folder. `git worktree list` shows both directories (only the directory names are left in the output).
- After merging `hotfix` and removing the working directory (`worktree remove`) the branch `hotfix` became unneeded and `git branch -d` deleted it because it is merged.
- `git stash pop --index` brings the work back together with the index state: `M  shop.cfg` stays in the index (the first column) and `?? notes.txt` is untracked again. Without `--index` the change would return to the working tree unstaged. The entry is gone from the stack after `pop` (`0` at the end).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| step away for a minute: an urgent fix, `pull`, switching | `git stash` | a "wip" commit on a shared branch |
| the branch lives long, tests or a build must run in parallel | `git worktree` | constant `stash` and switching |
| unfinished work must be kept longer than a day | a commit on a personal branch | `stash` (entries get forgotten) |
| new files must be hidden too | `stash push -u` | `stash` without `-u` (they stay) |
| check someone's PR without touching your work | `git worktree add ../pr-123 origin/pr-branch` | `git checkout` over your work |

Comparison with analogues: Stash and worktree are different answers to one question. Stash is quick and needs no new directory but an entry is easy to forget and restoring may conflict with a branch that has changed. Worktree does not move code but takes disk space and needs dependencies/a build for each directory. The analogue of worktree is a second clone of the repository: it also gives a separate directory but is heavier because it copies objects. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What happens to `notes.txt` if `git stash` is run without `-u`?
2. What is the `--index` flag of `stash pop` for?
3. Why is `rm -rf ../hotfix` instead of `git worktree remove` a bad idea?

<details>
<summary>Answers</summary>

1. The file stays in the directory: by default only tracked files are hidden. New files can be hidden with `-u`.
2. It returns changes to the index where they were staged; without it everything returns to the working tree as unstaged.
3. Git keeps considering the directory registered: `git worktree list` shows it and the branch stays "busy". `git worktree prune` fixes it but it is right to use `git worktree remove` at once.

</details>

## Beginner mistakes

- ❌ Forgetting a stash entry and losing work in the list → ✅ a meaningful message with `-m`, a periodic `git stash list`.
- ❌ `git stash` and expecting new files to be hidden → ✅ `-u`.
- ❌ Deleting a worktree directory with `rm -rf` → ✅ `git worktree remove` (or `prune` afterwards).

## Summary

- `git stash push -u -m "…"` hides work including new files and helps tell the entry apart.
- `git stash pop` restores and removes the entry, `apply` keeps it; `--index` keeps the index.
- `git worktree add` creates a second working directory on the same repository; a branch in one directory is unavailable in another.
- For long work a commit on a personal branch is more reliable than the stack.
- A working tree directory must be removed with `git worktree remove`.

**Next:** how a team agrees on branches and merging — workflows — in [module 08](../08-workflows/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [02 · Branching and merging](../02-branching-and-merging/basics.en.md)

## Sources

- [Pro Git: Stashing and Cleaning](https://git-scm.com/book/en/v2/Git-Tools-Stashing-and-Cleaning)
- [git-stash](https://git-scm.com/docs/git-stash)
- [git-worktree](https://git-scm.com/docs/git-worktree)
