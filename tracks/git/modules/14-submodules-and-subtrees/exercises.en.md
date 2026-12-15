---
title: "Exercises: Submodules and subtrees"
lang: en
track: git
kind: module
doc: exercises
slug: 14-submodules-and-subtrees
part: 3
tags: [git, submodule, subtree, gitlink, dependencies, monorepo]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Exercises: Submodules and subtrees

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

## 1. 🟢 Attach a library

**Task:** add a local repository `lib` as the submodule `vendor/lib` and commit.

**Expected result:** `git submodule status` shows the submodule's commit; `.gitmodules` has the path and URL.

<details><summary>Hint</summary>

A local path needs `-c protocol.file.allow=always`.

</details>

<details><summary>Solution</summary>

```console
$ git submodule add /tmp/lib vendor/lib
Cloning into '/tmp/app/vendor/lib'...
fatal: transport 'file' not allowed
fatal: clone of '/tmp/lib' into submodule path '/tmp/app/vendor/lib' failed
$ git -c protocol.file.allow=always submodule add -q /tmp/lib vendor/lib   # a local path needs an explicit allow
$ git commit -qm "add lib"
$ cat .gitmodules
[submodule "vendor/lib"]
	path = vendor/lib
	url = /tmp/lib
$ git submodule status
 630c0c0087cc1a6c8447deea19207a2f0a345a4d vendor/lib (heads/main)
$ git ls-tree HEAD
100644 blob 3ad7f743a14c15e949e06d79495ec884d985dfe4	.gitmodules
100644 blob b80f0bd60822d4fa4893de455958ef32f6c521bf	app.txt
040000 tree 6eaa26b4e4f0407e189d675818b5999955deba3d	vendor
```

</details>

## 2. 🟡 Update a dependency

**Task:** add a commit to `lib` and update the pointer in the parent.

**Expected result:** `git diff --submodule` shows the new commit; after the commit the parent is clean.

<details><summary>Hint</summary>

`git -C vendor/lib pull`, then `git add vendor/lib`.

</details>

<details><summary>Solution</summary>

```console
$ git -C vendor/lib pull -q origin main            # the library got a new commit
$ git status --short
 M vendor/lib
$ git diff --submodule
Submodule vendor/lib 630c0c0..5e84943:
  > lib v2
$ git add vendor/lib && git commit -qm "bump lib"  # the super-project now records the new commit
```

</details>

## 3. 🟡 Clone with a submodule

**Task:** clone the parent and get the submodule's contents in two ways.

**Expected result:** first the folder is empty, then it contains `lib.txt`.

<details><summary>Hint</summary>

`submodule update --init` and `--recurse-submodules`.

</details>

<details><summary>Solution</summary>

```console
$ git clone -q app clone && cd clone
$ ls vendor/lib | wc -l                            # an ordinary clone leaves the folder empty
0
$ git submodule status
-5e849434d9ed730e30b4be03d66e1f3f98cf1e28 vendor/lib
$ git submodule update --init -q
$ ls vendor/lib
lib.txt
$ git clone -q --recurse-submodules app clone2     # or immediately in one command
$ ls clone2/vendor/lib
lib.txt
```

</details>

## 4. 🔴 A lost commit

**Task:** make a commit in the submodule on a detached HEAD, then run `submodule update -f` and find the commit.

**Expected result:** the commit is visible only in the reflog.

<details><summary>Hint</summary>

`git -C vendor/lib reflog`.

</details>

<details><summary>Solution</summary>

```console
$ git -C vendor/lib branch --show-current           # prints an empty line: HEAD is detached
$ git -C vendor/lib rev-parse --short HEAD
5e84943
$ git -C vendor/lib checkout -q --detach && git -C vendor/lib commit -q --allow-empty -m "detached work"
$ git submodule update -f
Submodule path 'vendor/lib': checked out '630c0c0087cc1a6c8447deea19207a2f0a345a4d'
$ git -C vendor/lib reflog | head -3               # the work survives only in the reflog
630c0c0 HEAD@{0}: checkout: moving from fc15fefdf5b31b354610887f0ca792983a1703ba to 630c0c0087cc1a6c8447deea19207a2f0a345a4d
fc15fef HEAD@{1}: commit: detached work
ef61983 HEAD@{2}: checkout: moving from main to HEAD
```

</details>

## 5. 🔴 A subtree instead of a submodule

**Task:** attach `lib` as a subtree and pull an update.

**Expected result:** the `lib` directory has the latest version and the history is short.

<details><summary>Hint</summary>

`git subtree add --prefix=lib URL main --squash`, then `pull`.

</details>

<details><summary>Solution</summary>

```console
$ git subtree add --prefix=lib /tmp/lib main --squash | tail -1
Added dir 'lib'
$ ls lib
lib.txt
$ git log --oneline
482737f Merge commit 'b5e17a679c963ef491bdbd2709aa8c54e48c5d46' as 'lib'
762deff mono
b5e17a6 Squashed 'lib/' content from commit 5e84943
$ git subtree pull --prefix=lib /tmp/lib main --squash | tail -1   # after "lib v3" appeared upstream
 1 file changed, 1 insertion(+), 1 deletion(-)
$ cat lib/lib.txt
v3
```

</details>
