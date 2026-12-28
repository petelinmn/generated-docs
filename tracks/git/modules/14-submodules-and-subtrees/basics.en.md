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
updated: 2026-12-28
---

# Submodules and subtrees: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

## What this module is about

Projects are rarely written from scratch: inside lie third-party libraries, common components, templates. Copying them by hand is not an option: history and the ability to update are lost. In [module 13](../13-large-repositories/basics.en.md) the repository was large; here it is composite. By the end of the module the reader can:

- add a repository as a submodule and clone a project with submodules;
- update a submodule and record the new version in the parent;
- include code through `git subtree`;
- choose between a submodule and a subtree.

## The model: a link or a copy

There are two ways to include someone else's code in your repository. A **submodule** is a **link**: the parent repository stores the address of the other repository (the file `.gitmodules`) and a **commit hash** (a special gitlink entry, mode `160000`). The files themselves live in a separate repository inside the folder. A **subtree** is a **copy**: the library's files become ordinary files of your repository; Git remembers where they came from and can pull updates. An analogy: a submodule is a bookmark "see volume 3, page 40" and a subtree is a photocopy of the pages in your folder.

```mermaid
flowchart LR
  P["parent repo"] -->|"gitlink: URL + commit hash"| S["submodule (separate repo)"]
  P2["parent repo"] -->|"files copied under vendor/lib"| T["subtree (part of the parent's history)"]
```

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

## A scenario: the same `vendor/lib` through a subtree

A submodule keeps a link to someone else's repository while `git subtree` copies the library's files into your repository (with history or as one squashed commit). The difference is visible at once: a fresh clone works without extra commands and without the file `.gitmodules`. The `subtree` command ships with Git (as part of contrib; it is available in Git for Windows and in most distributions).

```bash
git init -q lib && cd lib
echo "lib v1" > lib.txt && git add . && git commit -qm "lib v1"
cd ..
git init -q app && cd app
echo app > app.txt && git add . && git commit -qm "app"
echo "--- subtree: the library's files are copied into the project (squashed into one commit)"
git subtree add --prefix=vendor/lib ../lib main --squash 2>&1 | tail -1
ls vendor/lib
git log --oneline
echo "--- a fresh clone just works: no extra steps, no .gitmodules"
cd .. && git clone -q app app-clone && ls app-clone/vendor/lib && ls -a app-clone | grep -c gitmodules
echo "--- the library moves on; pull the new version into the subtree"
cd lib && echo "lib v2" > lib.txt && git commit -qam "lib v2" && cd ../app
git subtree pull --prefix=vendor/lib ../lib main --squash -m "Update lib to v2" 2>&1 | tail -1
cat vendor/lib/lib.txt
git log --oneline | head -4
```

```text
--- subtree: the library's files are copied into the project (squashed into one commit)
Added dir 'vendor/lib'
lib.txt
8906505 Merge commit '294c8a01b26dce107431b667e1dabf6c4fe51f59' as 'vendor/lib'
294c8a0 Squashed 'vendor/lib/' content from commit 42831ad
464c0b1 app
--- a fresh clone just works: no extra steps, no .gitmodules
lib.txt
0
--- the library moves on; pull the new version into the subtree
 1 file changed, 1 insertion(+), 1 deletion(-)
lib v2
a6a9f78 Update lib to v2
bb1f884 Squashed 'vendor/lib/' changes from 42831ad..b869f44
8906505 Merge commit '294c8a01b26dce107431b667e1dabf6c4fe51f59' as 'vendor/lib'
294c8a0 Squashed 'vendor/lib/' content from commit 42831ad
```

### Walkthrough

- `git subtree add --prefix=vendor/lib ../lib main --squash` takes the state of the library and squashes its history into one commit (`Squashed 'vendor/lib/' content`), then adds a merge commit. The files in `vendor/lib` are now ordinary repository files.
- A fresh clone contains `vendor/lib/lib.txt` at once and has no `.gitmodules` (`0`): colleagues have no `submodule update --init` step.
- `git subtree pull` brings the new version of the library: the log shows the squashed commit `Squashed 'vendor/lib/' changes from …` and the merge commit with the given message.
- The price: the library's history is not shared with the original repository and sending changes back is harder (`git subtree push`); a submodule on the contrary pins the exact version and stays a separate repository.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| an exactly pinned version of an external repository developed separately | a submodule | copying files |
| the library is updated rarely and a clone must "just work" | a subtree | a submodule (extra steps for everyone) |
| you often edit the library and send changes to its repository | a submodule | a subtree (sending is harder) |
| an external dependency of a package manager (npm, NuGet, pip) | the package manager | a submodule or subtree |
| one large repository part of which is published separately | `git subtree split` | a submodule |

Comparison with analogues: Package managers (npm, pip, NuGet, Cargo) solve the same task better for ordinary libraries: the version is stated in a manifest and the build is reproducible. Submodules and subtrees are needed when there is no package, the sources must be in the repository or the code is shared by several of your projects. A submodule needs discipline (separate `push`, `update --init`), a subtree is simpler for colleagues but bloats history. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Why is the submodule folder empty after an ordinary `git clone`?
2. What must be done in the parent after `git pull` inside a submodule so that colleagues get the new version?
3. When is a subtree better than a submodule?

<details>
<summary>Answers</summary>

1. The parent stores only a link (a URL and a commit hash); the content of the submodule is downloaded by `git submodule update --init` or `git clone --recurse-submodules`.
2. `git add vendor/lib` and a commit: the new submodule hash is recorded in the parent; colleagues get it through `git pull` and `git submodule update`.
3. When a clone must work without extra commands and the library is changed rarely: the files lie in ordinary history.

</details>

## Beginner mistakes

- ❌ Cloning a project and being surprised by an empty folder → ✅ `--recurse-submodules` or `submodule update --init`.
- ❌ Committing a new pointer in the parent but not pushing the submodule's own commit → ✅ push in the submodule first (`push.recurseSubmodules=check` helps).
- ❌ Editing submodule files as if they were ordinary → ✅ it is a separate repository with its own `status`, `commit`, `push`.

## Summary

- A submodule is a link to another repository and a commit hash (`.gitmodules` + a gitlink); the files live in a separate repository.
- An ordinary clone leaves the submodule folder empty: `--recurse-submodules` or `submodule update --init` is needed.
- A submodule update is recorded by a commit in the parent: `git add vendor/lib && git commit`.
- `git subtree` copies files into the repository; a clone works without extra steps.
- For ordinary libraries a package manager is better.

**Next:** how to protect history and prove authorship — commit signatures and handling secrets — in [module 15](../15-signing-and-security/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [03 · Remotes](../03-remotes/basics.en.md)

## Sources

- [git-submodule](https://git-scm.com/docs/git-submodule)
- [gitsubmodules](https://git-scm.com/docs/gitsubmodules)
- [gitmodules](https://git-scm.com/docs/gitmodules)
- [Pro Git: Submodules](https://git-scm.com/book/en/v2/Git-Tools-Submodules)
