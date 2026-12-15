---
title: "Exercises: Git basics"
lang: en
track: git
kind: module
doc: exercises
slug: 01-basics
part: 1
tags: [git, version-control, commit, staging-area, gitignore]
versions: "Git 2.53"
status: draft
updated: 2026-12-14
---

# Exercises: Git basics

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

> The solutions as runnable scripts: [`code/solutions/`](code/solutions/). Each prints `OK` for every check that holds.

## 1. 🟢 The first commit

**Task:** create a repository with `readme.md` so that `*.log` files do not get into history.

**Expected result:** the commit holds `readme.md` and `.gitignore`.

<details><summary>Hint</summary>

`git init`, `.gitignore`, `add`, `commit`.

</details>

<details><summary>Solution</summary>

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

</details>

## 2. 🟡 Two changes, two commits

**Task:** change a file twice so that only the first change gets into the first commit.

**Expected result:** `MM` in the status before committing.

<details><summary>Hint</summary>

`git add` between the changes.

</details>

<details><summary>Solution</summary>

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

</details>

## 3. 🟡 Stop tracking a config

**Task:** `conf.env` is already in the repository. Stop tracking it without deleting it from disk.

**Expected result:** `D` in the status, the file stays.

<details><summary>Hint</summary>

`git rm` with the option about the index.

</details>

<details><summary>Solution</summary>

```console
$ echo secret > conf.env; git add conf.env; git commit -qm "Add config"
$ echo conf.env >> .gitignore; echo changed >> conf.env
$ git status --short
 M .gitignore
 M conf.env
$ git rm --cached conf.env
rm 'conf.env'
$ git status --short
 M .gitignore
D  conf.env
$ git commit -qam "Stop tracking config"
$ git show HEAD~1:conf.env
secret
```

</details>

## 4. 🔴 Find the “lost” commit

**Task:** fix the last commit with `--amend` and find the hash of the old version.

**Expected result:** both commits are visible in the reflog.

<details><summary>Hint</summary>

`git reflog`.

</details>

<details><summary>Solution</summary>

```console
$ echo x > x.txt; git add x.txt; git commit -qm wip
$ git log --oneline -1
641696a wip
$ git commit --amend -m "Add x"
[main a86ff5d] Add x
...
$ git log --oneline
a86ff5d Add x
c214226 Extend readme
1fab8ac Add readme
$ git reflog
a86ff5d HEAD@{0}: commit (amend): Add x
641696a HEAD@{1}: commit: wip
c214226 HEAD@{2}: commit: Extend readme
1fab8ac HEAD@{3}: commit (initial): Add readme
```

</details>
