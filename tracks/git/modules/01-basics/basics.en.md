---
title: "Git basics: basics"
lang: en
track: git
kind: module
doc: basics
slug: 01-basics
part: 1
tags: [git, version-control, commit, staging-area, gitignore]
versions: "Git 2.53"
status: draft
updated: 2026-12-14
---

# Git basics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/examples/)

**Code:** [`examples/01-first-repo.sh`](code/examples/01-first-repo.sh), [`examples/02-three-areas.sh`](code/examples/02-three-areas.sh). The scripts create everything in a temporary folder and clean up after themselves, so paths may differ from the ones in the text; the behavior and output are the same.

The examples were run with Git 2.53. Commit dates on the bench are fixed; your hashes will differ.

## Setup

```bash
git config --global user.name "Ann Dev"
git config --global user.email ann@example.com
git config --global init.defaultBranch main
```

The name and address are written into every commit.

## The first repository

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

In `git status --short` the first column is the index, the second the working tree: `??` is an untracked file, `A` is added to the index. `app.log` is not shown: it is in `.gitignore`.

## The three areas

```mermaid
flowchart LR
    W[working tree] -- git add --> I[index]
    I -- git commit --> R[repository]
    R -- git restore --> W
```

The index is the future commit. It lets you record not everything that has changed.

```console
$ echo 'world' >> readme.md
$ git add readme.md
$ echo 'again' >> readme.md
$ git status --short
MM readme.md
$ git diff --staged
diff --git a/readme.md b/readme.md
index ce01362..94954ab 100644
--- a/readme.md
+++ b/readme.md
@@ -1 +1,2 @@
 hello
+world
$ git diff
diff --git a/readme.md b/readme.md
index 94954ab..0056b4a 100644
--- a/readme.md
+++ b/readme.md
@@ -1,2 +1,3 @@
 hello
 world
+again
```

`MM` means: one change is already in the index, another is not. `git diff` compares the working tree with the index, `git diff --staged` compares the index with the last commit.

## History

```console
$ git commit -m "Extend readme"
[main c214226] Extend readme
 1 file changed, 1 insertion(+)
$ git log --oneline
c214226 Extend readme
1fab8ac Add readme
$ git restore readme.md          # discard the uncommitted "again"
```

| Command | What it shows or does |
|---|---|
| `git status` | what changed and what will go into the commit |
| `git log --oneline --graph` | history |
| `git show c214226` | one commit with its changes |
| `git restore file` | discard uncommitted changes of a file |
| `git restore --staged file` | remove from the index, keeping the changes |

`HEAD` is the current commit, `HEAD~1` its parent.

## Beginner mistakes

- ❌ `git commit -m "fix"` → ✅ the message says **what and why** changed.
- ❌ `git add .` without looking → ✅ run `git status` first.
- ❌ `git restore` without thinking: there is nothing to recover uncommitted changes from.

## Related materials

- [Advanced](advanced.en.md)
- [The Linux command line](../../../linux/modules/03-shell-basics/overview.en.md)

## Sources

- [Pro Git: Git Basics](https://git-scm.com/book/en/v2/Git-Basics-Recording-Changes-to-the-Repository)
- [git-status](https://git-scm.com/docs/git-status)
- [git-restore](https://git-scm.com/docs/git-restore)
