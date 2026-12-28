---
title: "Workflows"
lang: en
track: git
kind: module
doc: overview
slug: 08-workflows
part: 2
levels: [1, 2, 3, 4]
tags: [git, workflow, trunk-based, release-branch, cherry-pick, squash-merge, pull-request]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Workflows

🌐 [Русский](overview.ru.md) · **English**

> Module: how a team organizes branch work: trunk-based, GitHub flow, release branches, forks and merge methods.

## In a nutshell

Git does not define a process: it provides branches, merges and tags. A **workflow** is the team's agreement on where to branch from, how to verify and where to merge. The shorter branches live and the more often you integrate, the fewer conflicts; the stricter the release requirements, the more long-lived branches you need.

## Key ideas

- **Trunk-based:** one main branch, short branches (hours to days), quick reviews, features behind flags.
- **GitHub flow:** a branch off `main` → pull request → review and checks → merge → deploy.
- **Git flow:** `develop`, `feature/*`, `release/*`, `hotfix/*`: for shipped software with versions.
- A **release branch** receives only fixes; they are carried over with `cherry-pick -x`.
- The merge method is a team decision: merge commit, squash, rebase.
- **Fork and pull request:** an outside contributor works in their own copy and proposes changes.
- Tags mark releases, `git describe` produces a version from history.

## Minimal example

```console
$ git log --oneline --graph --all     # main has two new commits, release/1.0 is at the tag
* eb3c1f3 Fix crash
* 691e5b2 Add feature
* 21f9083 Initial
$ git switch release/1.0
$ git cherry-pick -x eb3c1f3          # copy only the fix
[release/1.0 2e29f05] Fix crash
 1 file changed, 1 insertion(+)
$ git log --oneline --graph --all
* eb3c1f3 Fix crash
* 691e5b2 Add feature
| * 2e29f05 Fix crash
|/
* 21f9083 Initial
$ git log -1 --format=%B
Fix crash

(cherry picked from commit eb3c1f325032e66bc5ed70770765e5097591455f)
```

## When to use it and when not

| Process | Suits | Does not suit |
|---|---|---|
| Trunk-based | web services, continuous delivery | long incompatible changes without flags |
| GitHub flow | teams with PRs and CI | several supported versions |
| Git flow | libraries, supported versions | continuous deployment: too heavy |
| Fork + PR | open projects | closed teams |

## Material levels

| Level | Contents |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | feature branches, pull requests, merge methods |
| [2. Advanced](advanced.en.md) | release branches, `cherry-pick`, tags, patches |
| [3. Expert](expert.en.md) | comparing processes, reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn git 08-workflows level 5` |
| 6. Tests | not generated yet — `/learn git 08-workflows level 6` |

## Related materials

- Earlier: [02 · Branching and merging](../02-branching-and-merging/overview.en.md), [03 · Remote repositories](../03-remotes/overview.en.md), [06 · Rebase](../06-rebase/overview.en.md)
- Pipelines, PRs and branch protection: [CI/CD: Git for CI/CD](../../../cicd/modules/02-git-workflows/overview.en.md)
- Releases and versions: [CI/CD: releases and versioning](../../../cicd/modules/10-releases-and-versioning/overview.en.md)
