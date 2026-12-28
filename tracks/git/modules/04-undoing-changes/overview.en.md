---
title: "Undoing changes"
lang: en
track: git
kind: module
doc: overview
slug: 04-undoing-changes
part: 1
levels: [1, 2, 3, 4]
tags: [git, restore, reset, revert, clean, undo, reflog]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Undoing changes

🌐 [Русский](overview.ru.md) · **English**

> Module: how to undo changes in Git at every stage: in the working tree, in the index, in local commits and in commits that are already published.

## In a nutshell

In Git, "undo" means different things depending on **where** the change lives. An edit in a file, a staged change, a local commit and a commit already sent to colleagues are fixed with different commands. The main rule: what is not yet published can be rewritten (`restore`, `reset`); what is published is fixed with a **new** commit (`revert`).

## Key ideas

- `git restore` works on **files**: it unstages (`--staged`) or restores contents (`--worktree`).
- `git reset` moves the **branch** (and, depending on the mode, the index and the working tree).
- `git revert` does not erase history but creates a commit with the opposite change, so it is safe for shared branches.
- `git clean` deletes untracked files: the one command with nothing to recover from the repository.
- `reset --hard` and `restore` destroy uncommitted edits for good; committed work can be recovered through the `reflog`.
- Dry run first: `git clean -n`, `git push --dry-run`.

## Minimal example

```console
$ git status -s
M  a.txt
 M b.txt
$ git restore --staged a.txt        # unstage: the file stays modified
$ git status -s
 M a.txt
 M b.txt
$ git restore a.txt                 # discard the edit: back to the index version
$ git status -s
 M b.txt
$ git restore --source=HEAD~1 a.txt # take the file from an older commit
$ cat a.txt
a
$ git status -s
 M a.txt
 M b.txt
```

## When to use it and when not

| Situation | Command |
|---|---|
| Unstage a file but keep the edits | `git restore --staged file` |
| Throw away edits in a file | `git restore file` |
| Redo the last local commit | `git reset --soft HEAD~1` or `git commit --amend` |
| Undo a commit already on a shared branch | `git revert` |
| Delete untracked files | `git clean -n`, then `-f` |
| Undo a merge that was already pushed | `git revert -m 1` (and remember the re-merge trap) |

## Material levels

| Level | Contents |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | `restore`, the `reset` modes, `revert`, `clean` |
| [2. Advanced](advanced.en.md) | the reflog as a safety net, undoing a merge, ranges, conflicts |
| [3. Expert](expert.en.md) | reference, ORIG_HEAD, lost blobs, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn git 04-undoing-changes level 5` |
| 6. Tests | not generated yet — `/learn git 04-undoing-changes level 6` |

## Related materials

- Earlier: [01 · Git basics](../01-basics/overview.en.md), [03 · Remote repositories](../03-remotes/overview.en.md)
- Merges and undoing them: [02 · Branching and merging](../02-branching-and-merging/overview.en.md)
- Finding what to undo: [05 · Exploring history](../05-exploring-history/overview.en.md)
- Editing local history: [06 · Rebase](../06-rebase/overview.en.md)
- Finding lost work: [09 · Recovery and bisect](../09-recovery-and-bisect/overview.en.md)
