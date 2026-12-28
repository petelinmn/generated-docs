---
title: "Recovery and bisect"
lang: en
track: git
kind: module
doc: overview
slug: 09-recovery-and-bisect
part: 2
levels: [1, 2, 3, 4]
tags: [git, reflog, recovery, bisect, fsck, regression, gc]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Recovery and bisect

🌐 [Русский](overview.ru.md) · **English**

> Module: how to get "lost" things back in Git and how to find the commit that introduced a bug with a binary search through history.

## In a nutshell

In Git almost nothing disappears at once. Commits that no branch points at any more stay in the object database, and the **reflog** remembers where `HEAD` and the branches were. That is why a deleted branch, a bad `reset --hard` and a broken rebase can usually be undone. The module's second subject is `git bisect`: it halves the history and finds the first bad commit in `log₂ N` checks.

## Key ideas

- The first step after a loss: `git reflog`, a journal of `HEAD` and branch movements, not the project history.
- A found commit is brought back with a branch or `reset --hard`.
- What was neither committed nor staged cannot be recovered; what was staged sometimes can (`git fsck --lost-found`).
- Reflog entries live for 90 days by default (reachable) and 30 days (unreachable); garbage collection then deletes the objects.
- `git bisect` looks for the **first bad** commit by halving the good–bad interval.
- `bisect run` does it automatically from a script's exit code.
- Recovery works only in **your** repository: the reflog has no copy on the server.

## Minimal example

```console
$ git branch -D feature
Deleted branch feature (was d0a9a8d).
$ git reflog | head -4
ac31c85 HEAD@{0}: checkout: moving from feature to main
d0a9a8d HEAD@{1}: commit: F2
6d2a086 HEAD@{2}: commit: F1
ac31c85 HEAD@{3}: checkout: moving from main to feature
$ git branch feature HEAD@{1}         # the tip is in the reflog
$ git log --oneline feature
d0a9a8d F2
6d2a086 F1
ac31c85 Base
```

## When to use it and when not

| Situation | Tool |
|---|---|
| A branch was deleted, `reset --hard` done, a bad rebase | `reflog` |
| You need to find which commit broke a test | `bisect` |
| Find a lost object with no references | `fsck --lost-found` |
| Undo something published | `revert`, not recovery |
| The edits were never staged | cannot be recovered |

## Material levels

| Level | Contents |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | reflog, bringing back a branch and a commit, manual bisect |
| [2. Advanced](advanced.en.md) | `bisect run`, terms, `fsck`, undoing a rebase |
| [3. Expert](expert.en.md) | retention periods, garbage collection, reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn git 09-recovery-and-bisect level 5` |
| 6. Tests | not generated yet — `/learn git 09-recovery-and-bisect level 6` |

## Related materials

- Earlier: [04 · Undoing changes](../04-undoing-changes/overview.en.md), [05 · Exploring history](../05-exploring-history/overview.en.md), [06 · Rebase](../06-rebase/overview.en.md)
- A lost stash: [07 · Stash and worktrees](../07-stash-and-worktrees/overview.en.md)
- Automating the check: [CI/CD: Git for CI/CD](../../../cicd/modules/02-git-workflows/overview.en.md)
- Objects and garbage collection: [11 · Internals](../11-internals/overview.en.md)
