---
title: "Git"
lang: en
track: git
kind: track
doc: overview
slug: git
tags: [git, version-control]
versions: "Git 2.53"
default_level: 4
status: draft
updated: 2026-12-14
---

# Git

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Git is a distributed version control system. It stores the history of a project as a graph of snapshots, and every participant has a full copy of the repository. Branches are cheap, so changes are made apart and combined by merging or rebasing. GitHub, GitLab and most build pipelines are built around Git.

Unfamiliar terms are explained in the [glossary](glossary.en.md): the site highlights them, and a click opens the hint.

## Environment

| What | Tool |
|---|---|
| Where to practise | any terminal: Linux, WSL, Git Bash |
| Version | Git 2.53 or newer |
| “Server” | a local `git init --bare` repository |
| Module code | levels 1–4 have no `code/`; examples live in the documents |

## Roadmap

Learning progress is tracked in [PROGRESS.md](../../PROGRESS.md). Modules are generated at detail level **4** (theory and self-check, no code) by default, see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Git basics](modules/01-basics/overview.en.md) — repository, index, commits, history, `.gitignore`
- [02 · Branching and merging](modules/02-branching-and-merging/overview.en.md) — fast-forward, merge commit, conflicts, detached HEAD
- [03 · Remote repositories](modules/03-remotes/overview.en.md) — clone, fetch, pull, push, tags, force push
- [04 · Undoing changes](modules/04-undoing-changes/overview.en.md) — restore, reset, revert, clean
- [05 · Exploring history](modules/05-exploring-history/overview.en.md) — log, diff, blame, searching history

### Part 2. Advanced topics

- [06 · Rebase](modules/06-rebase/overview.en.md) — rebasing, interactive mode, autosquash
- [07 · Stash and worktrees](modules/07-stash-and-worktrees/overview.en.md) — stashed changes, several working trees
- [08 · Workflows](modules/08-workflows/overview.en.md) — trunk-based, release branches, fork and pull request
- [09 · Recovery and bisect](modules/09-recovery-and-bisect/overview.en.md) — reflog, lost commits, finding a regression
- [10 · Hooks and attributes](modules/10-hooks-and-attributes/overview.en.md) — hooks, `.gitattributes`, line endings

### Part 3. Expert topics

- [11 · Internals](modules/11-internals/overview.en.md) — objects, references, packfiles, garbage collection
- [12 · Rewriting history](modules/12-rewriting-history/overview.en.md) — filter-repo, removing secrets and large files
- [13 · Large repositories](modules/13-large-repositories/overview.en.md) — partial clone, sparse-checkout, LFS
- [14 · Submodules and subtrees](modules/14-submodules-and-subtrees/overview.en.md) — dependencies between repositories
- [15 · Signing and security](modules/15-signing-and-security/overview.en.md) — signed commits and tags, trusting a repository

## Code review

[Code review tasks](code-review/overview.en.md): changes from PRs with planted problems, topics mixed.

## Related tracks

- [Linux](../linux/overview.en.md) — the shell Git is used from
- [CI/CD](../cicd/overview.en.md) — pipelines triggered by Git events
- [Testing](../testing/overview.en.md)
- [Unity](../unity/overview.en.md)

## Sources

- [Git reference](https://git-scm.com/docs)
- [Pro Git](https://git-scm.com/book/en/v2)
