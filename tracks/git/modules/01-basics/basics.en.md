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
updated: 2026-12-28
---

# Git basics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/examples/)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Code:** [`examples/01-first-repo.sh`](code/examples/01-first-repo.sh), [`examples/02-three-areas.sh`](code/examples/02-three-areas.sh). The scripts create everything in a temporary folder and clean up after themselves, so paths may differ from the ones in the text; the behavior and output are the same.

## What this module is about

A version control system keeps the history of a project's changes: who changed what and when and lets you return to any state. Git is a distributed system: the full history lies with every developer. This is the first module of the track; the other modules build work with branches, remote repositories and history on it. By the end of the module the reader can:

- create a repository and make commits;
- explain the three areas (working tree, index, repository) and read `git status --short`;
- look at history and undo unstaged changes;
- exclude files through `.gitignore` and fix accidentally added ones.

## The model: three areas and snapshots

A commit is a snapshot of the whole project with a message, an author and a link to the previous commit. Git stores not the difference between versions but snapshots linked into a chain. To build a snapshot files pass through three **areas**. The **working tree** is the files on disk that you edit. The **index (staging area)** is the "prepared" next snapshot: `git add` puts the needed changes into it. The **repository** is the history of commits in the `.git` folder. An analogy: a photo shoot. The working tree is the scene, the index is the frame that was chosen and the repository is the album.

```mermaid
flowchart LR
  W["working tree"] -->|"git add"| I["index (next snapshot)"]
  I -->|"git commit"| R["repository (history)"]
  R -->|"git restore"| W
```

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

## A scenario: a log file got into the repository

A common situation: `app.log` was committed and later it was decided to ignore it. A rule in `.gitignore` does not apply to an already tracked file: Git keeps tracking it until the file is removed from the index.

```bash
git init -q shop && cd shop
echo 'order-1' > orders.txt
echo 'debug=1' > app.log
git add . && git commit -qm "Add orders and a log by mistake"
echo '*.log' > .gitignore
git status --short
echo "--- the ignore rule does not touch a tracked file"
echo 'debug=2' >> app.log
git status --short
git check-ignore -v app.log || echo "app.log is tracked, so no ignore rule applies"
echo "--- stop tracking, keep the file"
git rm --cached -q app.log
git add .gitignore
git status --short
git commit -qm "Stop tracking app.log"
git status --short
git check-ignore -v app.log
git log --oneline --stat
```

```text
?? .gitignore
--- the ignore rule does not touch a tracked file
 M app.log
?? .gitignore
app.log is tracked, so no ignore rule applies
--- stop tracking, keep the file
A  .gitignore
D  app.log
.gitignore:1:*.log	app.log
df8080c Stop tracking app.log
 .gitignore | 1 +
 app.log    | 1 -
 2 files changed, 1 insertion(+), 1 deletion(-)
a8667c4 Add orders and a log by mistake
 app.log    | 1 +
 orders.txt | 1 +
 2 files changed, 2 insertions(+)
```

### Walkthrough

- After `.gitignore` is added the status shows only `?? .gitignore`. But after `echo 'debug=2' >> app.log` ` M app.log` appears: the file is still tracked, the rule does not hide it and `git check-ignore -v` finds nothing.
- `git rm --cached app.log` removes the file **from the index only**: it stays on disk. The status shows `D  app.log` (removed from the index) and `A  .gitignore`; after the commit the file becomes untracked and is hidden by the rule.
- Now `git check-ignore -v app.log` names the rule and the line: `.gitignore:1:*.log`. Old versions of `app.log` stay in history: if the file held secrets `rm --cached` is not enough ([module 12](../12-rewriting-history/basics.en.md)).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| history of code and text changes | Git | copies of folders `v1`, `v2_final` |
| commit only part of the changes | `git add file` (the index) | `git commit -a` without looking |
| build files and logs are not needed in history | `.gitignore` | deleting by hand before a commit |
| large binary files (video, images) | Git LFS or an artifact store ([module 13](../13-large-repositories/basics.en.md)) | ordinary commits |
| secrets (passwords, keys) | a secret manager and `.gitignore` for local files | a commit "for now" |

Comparison with analogues: Git is compared with centralized systems (SVN, TFS): there the history is on the server and a local commit is impossible without a network. In Git a commit is local and instant and synchronization with the server is a separate step ([module 03](../03-remotes/basics.en.md)). Analogues by purpose are Mercurial and Perforce; in practice Git became the standard. The price of flexibility is a more complex model with an index and branches. More in the [advanced theory](advanced.en.md); command-line basics are in the [Linux shell module](../../../linux/modules/03-shell-basics/overview.en.md).

## Try it yourself

1. What does `git status --short` show after a file that is already in the index is changed once more?
2. Why did the rule `*.log` in `.gitignore` not hide `app.log` in the scenario?
3. How does `git restore file` differ from `git restore --staged file`?

<details>
<summary>Answers</summary>

1. `MM file`: one change is already in the index and the second only in the working tree; `git diff --staged` shows the first and `git diff` the second.
2. The file was already tracked: `.gitignore` acts only on untracked files. `git rm --cached app.log` and a commit are needed.
3. `git restore file` rolls the file in the working tree back to the index (the changes vanish); `git restore --staged file` removes the file from the index leaving the changes on disk.

</details>

## Beginner mistakes

- ❌ `git commit -m "fix"` → ✅ the message says **what and why** changed.
- ❌ `git add .` without looking → ✅ run `git status` first.
- ❌ `git restore` without thinking: there is nothing to recover uncommitted changes from.

## Summary

- A commit is a snapshot of the project; history is a chain of commits.
- Three areas: working tree → index (`git add`) → repository (`git commit`).
- `git status --short` shows two columns: the index and the working tree; `git diff` and `git diff --staged` compare the matching pairs.
- `.gitignore` hides only untracked files; a tracked one is removed with `git rm --cached`.
- `git restore` discards working tree changes irreversibly: check before using it.

**Next:** how to keep parallel lines of work — branches and merging — in [module 02](../02-branching-and-merging/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [The Linux command line](../../../linux/modules/03-shell-basics/overview.en.md)

## Sources

- [Pro Git: Git Basics](https://git-scm.com/book/en/v2/Git-Basics-Recording-Changes-to-the-Repository)
- [git-status](https://git-scm.com/docs/git-status)
- [git-restore](https://git-scm.com/docs/git-restore)
