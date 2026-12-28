---
title: "Git basics"
lang: en
track: git
kind: module
doc: overview
slug: 01-basics
part: 1
levels: [1, 2, 3, 4, 5]
tags: [git, version-control, commit, staging-area, gitignore]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Git basics

🌐 [Русский](overview.ru.md) · **English**

> Module: repository, the three areas, commits, history and `.gitignore`.

## In a nutshell

**Git** is a distributed version control system: it stores the history of a project as snapshots (**commits**), lets you return to any of them and combine the work of several people. The whole repository sits on your computer in the `.git` folder, so almost every operation works offline.

## Key ideas

- Three areas: **working tree** → **index** (staging area) → **repository**.
- A commit is a snapshot of all tracked files, not a set of changes.
- `git add` takes the file content **at the moment of the call**.
- A commit has a parent: history forms a graph.
- The name of an object is a hash of its content; a commit cannot be changed “in place”.
- `.gitignore` affects only files that are not tracked yet.

## Minimal example

```console
$ git init demo
Initialized empty Git repository in /lab/g/demo/.git/
$ cd demo
$ echo 'hello' > readme.md; echo '*.log' > .gitignore; echo noise > app.log
$ git status --short
?? .gitignore
?? readme.md
$ git add .
$ git status --short
A  .gitignore
A  readme.md
$ git commit -m "Add readme"
[main (root-commit) 1fab8ac] Add readme
 2 files changed, 2 insertions(+)
 create mode 100644 .gitignore
 create mode 100644 readme.md
```

## When to use and when not

| Task | Is Git suitable |
|---|---|
| Code, configuration, text documents | yes |
| Large binary files | poorly: you need Git LFS or artifact storage |
| Secrets | no: history keeps them forever |
| Backup of a whole disk | no |

## Levels of this material

| Level | What's inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | init, add, commit, status, diff, log |
| [2. Advanced](advanced.en.md) | objects, fixing a commit, `.gitignore`, renames |
| [3. Expert](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | scripts in throwaway repositories: the first commit, the three areas, objects, `--amend` and the reflog, ignoring a tracked file, rename detection; [exercise solutions](code/solutions/) |
| 6. Tests | not generated yet — `/learn git 01-basics level 6` |

## Related materials

- Next: [02 · Branching and merging](../02-branching-and-merging/overview.en.md)
- Git in pipelines: [CI/CD: Git for CI/CD](../../../cicd/modules/02-git-workflows/overview.en.md)
- Secrets in a repository: [secrets and configuration](../../../application-security/modules/09-secrets-and-configuration/overview.en.md)
- Undoing changes: [04 · Undoing changes](../04-undoing-changes/overview.en.md)
- Searching history: [05 · Exploring history](../05-exploring-history/overview.en.md)
- Setting work aside: [07 · Stash and worktrees](../07-stash-and-worktrees/overview.en.md)
- Hooks and attributes: [10 · Hooks and attributes](../10-hooks-and-attributes/overview.en.md)
- Internals: [11 · Internals](../11-internals/overview.en.md)
