---
title: "Submodules and subtrees: basics"
lang: en
track: git
kind: module
doc: basics
slug: 14-submodules-and-subtrees
part: 3
tags: [git, submodule, subtree, gitlink, dependencies, monorepo]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Submodules and subtrees: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked on Git 2.53 (an Ubuntu 26.04 container); a local directory serves as the "server".

## Add a submodule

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

- `submodule add URL path` clones the repository into `vendor/lib`, creates `.gitmodules` and records a pointer to a commit in the index.
- Since Git 2.38.1 the `file` transport for submodules is disabled by default for security reasons; for a local path in tests it is enabled explicitly (`-c protocol.file.allow=always`). Ordinary addresses (`https://`, `ssh`) do not need this.
- In the commit's tree `vendor/lib` is not a tree but a gitlink (mode `160000`, see [11 · Internals](../11-internals/expert.en.md)).
- The result must be committed: `.gitmodules` and the pointer are part of your commit.

## Clone a project with submodules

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

- A plain `git clone` creates an empty `vendor/lib` folder.
- `git submodule update --init` downloads the submodule at the commit recorded in the parent.
- `git clone --recurse-submodules` does it all at once.

## Update a submodule

```console
$ git -C vendor/lib pull -q origin main            # the library got a new commit
$ git status --short
 M vendor/lib
$ git diff --submodule
Submodule vendor/lib 630c0c0..5e84943:
  > lib v2
$ git add vendor/lib && git commit -qm "bump lib"  # the super-project now records the new commit
```

- After a `pull` in the submodule the parent sees a change (`M vendor/lib`).
- `git diff --submodule` shows the commits that appeared.
- The new pointer enters the repository only after `add` and `commit` in the parent: colleagues get it with `git pull` and `git submodule update`.

Fetch the latest version of the tracked branch without entering the folder:

```console
$ git submodule update --remote -q                 # move to the tip of the tracked branch
$ git submodule status
 5e849434d9ed730e30b4be03d66e1f3f98cf1e28 vendor/lib (heads/main)
```

## Beginner mistakes

- ❌ Cloning a project and being surprised by an empty folder → ✅ `--recurse-submodules` or `submodule update --init`.
- ❌ Committing a new pointer in the parent but not pushing the submodule's own commit → ✅ push in the submodule first (`push.recurseSubmodules=check` helps).
- ❌ Editing submodule files as if they were ordinary → ✅ it is a separate repository with its own `status`, `commit`, `push`.

## Related materials

- [Advanced](advanced.en.md)
- [03 · Remotes](../03-remotes/basics.en.md)

## Sources

- [git-submodule](https://git-scm.com/docs/git-submodule)
- [gitsubmodules](https://git-scm.com/docs/gitsubmodules)
- [gitmodules](https://git-scm.com/docs/gitmodules)
- [Pro Git: Submodules](https://git-scm.com/book/en/v2/Git-Tools-Submodules)
