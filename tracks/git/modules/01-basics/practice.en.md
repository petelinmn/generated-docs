---
title: "Practicum: Git basics"
lang: en
track: git
kind: module
doc: practice
slug: 01-basics
part: 1
tags: [git, version-control, commit, staging-area, gitignore]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Practicum: Git basics

🌐 [Русский](practice.ru.md) · **English**

The first repository, the three areas, viewing changes, discarding uncommitted edits and files that must stay out of history. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Git settings come from a temporary file, so your global configuration is not touched. The variables last until the terminal is closed.

```bash
git --version
mkdir /tmp/git-practice-01 && cd /tmp/git-practice-01   # a new, empty folder
export GIT_CONFIG_GLOBAL="$PWD/gitconfig" GIT_CONFIG_NOSYSTEM=1 GIT_PAGER=cat   # an isolated configuration
git config --global user.name "Ann Dev"
git config --global user.email ann@example.com
git config --global init.defaultBranch main
git config --global core.autocrlf false
git config --global advice.detachedHead false
```

```text
git version 2.50.1.windows.1
```

## Part 1. The first repository

```bash
git init demo && cd demo
echo 'hello' > readme.md; echo '*.log' > .gitignore; echo noise > app.log
git status --short                 # ?? = untracked; app.log is ignored
git add .
git status --short                 # A = added to the index
git commit -qm "Add readme"
git log --oneline
```

```text
Initialized empty Git repository in /tmp/git-practice-01/demo/.git/
?? .gitignore
?? readme.md
A  .gitignore
A  readme.md
bfee995 Add readme
```

## Part 2. The three areas: working tree, index, commit

```bash
echo 'world' >> readme.md
git add readme.md                  # the index now holds "world"
echo 'again' >> readme.md          # changed once more after add
git status --short                 # MM: both staged and unstaged changes
git diff --staged                  # index against the last commit
git diff                           # working tree against the index
git commit -qm "Extend readme"     # only the staged part goes into the commit
git restore readme.md              # discard the unstaged "again"
cat readme.md
git log --oneline
```

```text
MM readme.md
diff --git a/readme.md b/readme.md
index ce01362..94954ab 100644
--- a/readme.md
+++ b/readme.md
@@ -1 +1,2 @@
 hello
+world
diff --git a/readme.md b/readme.md
index 94954ab..0056b4a 100644
--- a/readme.md
+++ b/readme.md
@@ -1,2 +1,3 @@
 hello
 world
+again
hello
world
1635907 Extend readme
bfee995 Add readme
```

**Check:** the file keeps `hello` and `world`; `again` is gone and cannot be recovered.

## Part 3. The file is already tracked: .gitignore does not help

```bash
cd .. && git init -q shop && cd shop
echo 'order 1' > orders.txt; echo 'debug' > app.log
git add . && git commit -qm "Add orders and a log by mistake"
echo '*.log' > .gitignore
echo 'more' >> app.log
git status --short                                   # app.log is still reported
git check-ignore -v app.log || echo "app.log is tracked, so no ignore rule applies"
git rm --cached -q app.log                           # stop tracking, keep the file on disk
git add .gitignore
git commit -qm "Stop tracking app.log"
git status --short
git check-ignore -v app.log                          # now the rule works
ls
```

```text
 M app.log
?? .gitignore
app.log is tracked, so no ignore rule applies
.gitignore:1:*.log	app.log
app.log
orders.txt
```

**Check:** `app.log` stays on disk but Git no longer tracks it.

## Part 4. What is inside and fixing the last commit

```bash
git cat-file -p HEAD                                 # a commit points to a tree and a parent
git cat-file -p 'HEAD^{tree}'                        # a tree lists files and their blobs
echo 'order 2' >> orders.txt && git add orders.txt
git commit -q --amend -m "Stop tracking app.log, add order 2"   # replaces the last commit
git log --oneline
```

```text
tree b5f8487e137f16cb5cba6371b551aff39706526f
parent 80c5f900c81874b62df56d4c7ba4abba056f8321
author Ann Dev <ann@example.com> 1798475619 +0400
committer Ann Dev <ann@example.com> 1798475619 +0400

Stop tracking app.log
100644 blob 397b4a7624e35fa60563a9c03b1213d93f7b6546	.gitignore
100644 blob 21a48d49cba3910176529b0196d3f50dba9ddeab	orders.txt
462986a Stop tracking app.log, add order 2
80c5f90 Add orders and a log by mistake
```

## Part 5. Renames

```bash
git mv orders.txt sales.txt
git status --short                                   # R = renamed
git commit -qm "Rename orders to sales"
git log --oneline --follow -- sales.txt
```

```text
R  orders.txt -> sales.txt
e418bc1 Rename orders to sales
462986a Stop tracking app.log, add order 2
80c5f90 Add orders and a log by mistake
```

## Cleaning up

```bash
cd ~ && rm -rf /tmp/git-practice-01
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM GIT_PAGER
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
