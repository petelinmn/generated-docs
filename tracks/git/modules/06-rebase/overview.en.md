---
title: "Rebase"
lang: en
track: git
kind: module
doc: overview
slug: 06-rebase
part: 2
levels: [1, 2, 3, 4]
tags: [git, rebase, interactive-rebase, autosquash, history-rewriting]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Rebase

🌐 [Русский](overview.ru.md) · **English**

> Module: how to move commits onto a new base, tidy local history and avoid harming other people's work.

## In a nutshell

**Rebase** takes your branch's commits and **replays them** on top of another commit. The content is the same, but the commits have new parents and therefore new hashes. The result is a linear history with no merge commits. Interactive mode (`rebase -i`) lets you combine, rename, reorder and delete local commits before publishing.

## Key ideas

- `rebase` does not move commits, it **creates copies**: the old ones stay in the reflog.
- The golden rule: do not rewrite history that others have already pulled.
- Conflicts are resolved **one commit at a time**; there can be as many as there are commits.
- `rebase -i` is a history builder: `squash`, `fixup`, `reword`, `edit`, `drop`.
- `--autosquash` folds `fixup!` commits into the right ones by itself.
- `--onto` moves a slice of a branch to another base.
- After rebasing a published branch you need `--force-with-lease`.

## Minimal example

```console
$ git log --oneline --graph --all
* 4b68bed M1
| * 8366b8f F2
| * e7336ef F1
|/
* 163d7c2 Base
$ git switch feature
$ git rebase main
Rebasing (1/2)Rebasing (2/2)Successfully rebased and updated refs/heads/feature.
$ git log --oneline --graph --all
* 7db17ca F2
* de2bf1f F1
* 4b68bed M1
* 163d7c2 Base
```

## When to use it and when not

| Situation | Choice |
|---|---|
| Update your local branch on a fresh `main` | `rebase` |
| Turn a series of "wip" commits into readable ones | `rebase -i` |
| Bring a finished branch into a shared one | `merge` (or a squash merge) |
| Colleagues already have the branch | `merge`, not `rebase` |
| You want to keep the fact of branching and merging | `merge` |

## Material levels

| Level | Contents |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | rebase onto a branch, conflicts, aborting |
| [2. Advanced](advanced.en.md) | `rebase -i`, autosquash, `--onto`, `--exec`, `--update-refs` |
| [3. Expert](expert.en.md) | how it works, reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn git 06-rebase level 5` |
| 6. Tests | not generated yet — `/learn git 06-rebase level 6` |

## Related materials

- Earlier: [02 · Branching and merging](../02-branching-and-merging/overview.en.md), [03 · Remote repositories](../03-remotes/overview.en.md)
- If something went wrong: [04 · Undoing changes](../04-undoing-changes/overview.en.md)
- Team processes: [CI/CD: Git for CI/CD](../../../cicd/modules/02-git-workflows/overview.en.md)
- A dirty tree before a rebase: [07 · Stash and worktrees](../07-stash-and-worktrees/overview.en.md)
- Merge methods in a workflow: [08 · Workflows](../08-workflows/overview.en.md)
- Recovering from a bad rebase: [09 · Recovery and bisect](../09-recovery-and-bisect/overview.en.md)
- Heavy history rewriting: [12 · Rewriting history](../12-rewriting-history/overview.en.md)
