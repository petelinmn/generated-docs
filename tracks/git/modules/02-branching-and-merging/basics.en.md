---
title: "Branching and merging: basics"
lang: en
track: git
kind: module
doc: basics
slug: 02-branching-and-merging
part: 1
tags: [git, branching, merge, merge-conflict, fast-forward]
versions: "Git 2.53"
status: draft
updated: 2026-12-14
---

# Branching and merging: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/examples/)

**Code:** [`examples/01-fast-forward.sh`](code/examples/01-fast-forward.sh), [`examples/02-merge-commit.sh`](code/examples/02-merge-commit.sh). The scripts create everything in a temporary folder and clean up after themselves, so paths may differ from the ones in the text; the behavior and output are the same.

The examples were run with Git 2.53; the repository has one file `app.cfg` and an initial commit.

## What a branch is

```mermaid
flowchart LR
    A[25ecb04] --> B[907322b]
    M((main)) -.-> B
    H((HEAD)) -.-> M
```

A branch is a file with a commit hash. A new commit moves the current branch to it.

| Command | Effect |
|---|---|
| `git branch` | list branches, `*` marks the current one |
| `git switch name` | move to it |
| `git switch -c name` | create and move |
| `git merge name` | merge a branch into the current one |
| `git branch -d name` | delete a merged branch |

`git checkout` does the same and much more; `switch` and `restore` split those jobs.

## Branch and merge

```console
$ git switch -c feature
Switched to a new branch 'feature'
$ echo 'login' > login.txt; git add .; git commit -qm "Add login"
$ git switch main
Switched to branch 'main'
$ ls
app.cfg
$ git merge feature
Updating 25ecb04..907322b
Fast-forward
 login.txt | 1 +
 1 file changed, 1 insertion(+)
 create mode 100644 login.txt
$ git branch -d feature
Deleted branch feature (was 907322b).
```

After switching to `main` there is no `login.txt`: the working tree matches the branch. The merge did a **fast-forward** — `main` had no commits of its own, so the pointer simply moved.

## Beginner mistakes

- ❌ Started working in `main` → ✅ `git switch -c feature`: uncommitted changes move with you.
- ❌ Merged in the wrong direction: `merge` always changes the **current** branch.
- ❌ Dozens of dead branches → delete the merged ones.

## Related materials

- [Advanced](advanced.en.md)
- [01 · Git basics](../01-basics/basics.en.md)

## Sources

- [Pro Git: Basic Branching and Merging](https://git-scm.com/book/en/v2/Git-Branching-Basic-Branching-and-Merging)
- [git-switch](https://git-scm.com/docs/git-switch)
