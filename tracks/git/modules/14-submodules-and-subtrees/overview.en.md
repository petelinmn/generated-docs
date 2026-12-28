---
title: "Submodules and subtrees"
lang: en
track: git
kind: module
doc: overview
slug: 14-submodules-and-subtrees
part: 3
levels: [1, 2, 3, 4]
tags: [git, submodule, subtree, gitlink, dependencies, monorepo]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Submodules and subtrees

🌐 [Русский](overview.ru.md) · **English**

> Module: how to attach one repository to another: submodules and subtrees, and when to choose which.

## In a nutshell

Sometimes a project needs someone else's code (a library, a shared set of configurations) that should sit in the repository yet remain separate. Git offers two built-in ways. A **submodule** is a record "here is a repository and here is the exact commit": the code lives in a separate repository, and the parent stores only a reference to a commit (a gitlink). A **subtree** is a copy of someone else's code inside your history; there is no separate reference and nothing extra needs to be cloned.

## Key ideas

- A submodule pins a **specific commit**, not a branch: updating is a deliberate commit in the parent.
- Submodule information lives in `.gitmodules` (path and URL) and in the tree (an entry with mode `160000`).
- A plain `git clone` does not fill submodules: you need `--recurse-submodules` or `submodule update --init`.
- Inside a submodule HEAD is usually detached: commits there are easy to lose.
- A subtree is simpler for users but mixes history and complicates sending changes back to the source repository.
- Alternatives: a package manager (NuGet, npm, pip), a monorepo, vendoring without history.

## Minimal example

```console
$ git -C vendor/lib pull -q origin main            # the library got a new commit
$ git status --short
 M vendor/lib
$ git diff --submodule
Submodule vendor/lib 630c0c0..5e84943:
  > lib v2
$ git add vendor/lib && git commit -qm "bump lib"  # the super-project now records the new commit
```

## When to use it and when not

| Situation | Choice |
|---|---|
| A dependency that has a package in a package manager | the package, not Git |
| You need an exact commit of another repository that you sometimes change | a submodule |
| A copy with no extra steps for newcomers | a subtree |
| Many projects whose shared code changes together | a monorepo |

## Material levels

| Level | Contents |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | add, clone, update a submodule |
| [2. Advanced](advanced.en.md) | working inside a submodule, detached HEAD, `foreach`, subtree |
| [3. Expert](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn git 14-submodules-and-subtrees level 5` |
| 6. Tests | not generated yet — `/learn git 14-submodules-and-subtrees level 6` |

## Related materials

- Earlier: [03 · Remotes](../03-remotes/overview.en.md), [11 · Internals](../11-internals/overview.en.md), [13 · Large repositories](../13-large-repositories/overview.en.md)
