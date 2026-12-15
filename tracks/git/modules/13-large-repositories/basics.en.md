---
title: "Large repositories: basics"
lang: en
track: git
kind: module
doc: basics
slug: 13-large-repositories
part: 3
tags: [git, partial-clone, shallow-clone, sparse-checkout, monorepo, commit-graph, maintenance, lfs]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Large repositories: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked on Git 2.53 (an Ubuntu 26.04 container) against a local "server" (`file:///…` with `uploadpack.allowFilter=true`, needed for partial clones; large hosts enable filters themselves).

## Shallow clone

`--depth N` downloads only the last N commits:

```console
$ git clone -q --depth 1 file:///tmp/srv shallow && cd shallow
$ git log --oneline
8cf111a c10
$ git rev-list --count HEAD
1
$ git rev-parse --is-shallow-repository
true
$ git fetch -q --unshallow                 # get the rest of the history
$ git rev-list --count HEAD
10
$ git rev-parse --is-shallow-repository
false
```

- `log` sees one commit, `rev-list --count` gives 1.
- `git fetch --unshallow` fetches the rest of the history.
- Limits: `blame` and `merge-base` work incompletely, and the history is not really "there".

It suits CI: the latest snapshot is needed, history is not.

## Partial clone

`--filter=blob:none` downloads all commits and trees but not file contents:

```console
$ git clone -q --filter=blob:none --no-checkout file:///tmp/srv blobless && cd blobless
$ git config remote.origin.promisor
true
$ git config remote.origin.partialclonefilter
blob:none
$ git cat-file --batch-all-objects --batch-check='%(objecttype)' | sort | uniq -c
     10 commit
     50 tree
$ git checkout -q main                     # blobs of the current commit are fetched now
$ git cat-file --batch-all-objects --batch-check='%(objecttype)' | sort | uniq -c
     40 blob
     10 commit
     50 tree
```

- The remote is marked `promisor` and the filter is remembered.
- Commands that need a missing object (`checkout`, `show`, `blame`) fetch it automatically.
- History and `log` work without the network until contents are needed.

Other filters: `tree:0` (even trees are fetched on demand, only commits), `blob:limit=1k` (without large files).

## sparse-checkout

It limits the working tree to a few folders:

```console
$ git clone -q --filter=blob:none --sparse file:///tmp/srv sparse && cd sparse
$ ls                                       # cone mode: only files of the root
$ git sparse-checkout set svc/a
$ ls
svc
$ find . -path ./.git -prune -o -type f -print | wc -l
10
$ git sparse-checkout add docs
$ ls
docs
svc
$ git sparse-checkout disable
$ ls
docs
svc
```

- `--sparse` enables "cone" mode: the directory has only the root's files.
- `set`, `add`, `disable` manage the list of folders.
- Together with `--filter=blob:none` only the files of the chosen folders are downloaded.

## Beginner mistakes

- ❌ `--depth 1` on a developer machine, then surprise that `git log` is short → ✅ for development use `--filter=blob:none`.
- ❌ Expecting `git clone --filter` to work on any server → ✅ the server must allow filters.
- ❌ Thinking sparse-checkout shrinks `.git` → ✅ it shrinks only the working tree; objects are skipped only together with `--filter`.

## Related materials

- [Advanced](advanced.en.md)
- [03 · Remotes](../03-remotes/basics.en.md)

## Sources

- [git-clone: --depth, --filter, --sparse](https://git-scm.com/docs/git-clone)
- [git-sparse-checkout](https://git-scm.com/docs/git-sparse-checkout)
- [Partial clone](https://git-scm.com/docs/partial-clone)
- [Pro Git: Git Tools — Bundling](https://git-scm.com/book/en/v2/Git-Tools-Bundling)
