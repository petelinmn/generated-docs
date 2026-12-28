---
title: "Large repositories"
lang: en
track: git
kind: module
doc: overview
slug: 13-large-repositories
part: 3
levels: [1, 2, 3, 4]
tags: [git, partial-clone, shallow-clone, sparse-checkout, monorepo, commit-graph, maintenance, lfs]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Large repositories

🌐 [Русский](overview.ru.md) · **English**

> Module: how to work with repositories that weigh gigabytes and hold millions of files: shallow and partial clones, sparse-checkout, maintenance, large files.

## In a nutshell

A plain `git clone` downloads the whole history and every version of every file. For large repositories and monorepos that is slow and takes a lot of space. Git can fetch just what is needed: a **shallow clone** (`--depth`) takes only the latest commits, a **partial clone** (`--filter`) omits some objects (fetched on demand), **sparse-checkout** puts only the needed directories into the working tree. Regular maintenance (`maintenance`) speeds up local commands.

## Key ideas

- `--depth N` truncates history; `--filter=blob:none` keeps all history but does not download file contents up front.
- A partial clone marks the remote as a *promisor*: missing objects are fetched automatically.
- `sparse-checkout` limits the working tree; together with `--filter` it gives "downloads and shows only my service".
- A filesystem monitor, the commit graph and a multi-pack-index speed up `status`, `log` and object lookup.
- Large binaries are kept out of history (Git LFS and similar), otherwise the repository grows forever.
- Choosing a mode is a trade-off between size, speed and what is available without the network.

## Minimal example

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

## When to use it and when not

| Task | Mode |
|---|---|
| CI, only the latest snapshot is needed | `--depth 1` |
| Development with full history but heavy files | `--filter=blob:none` |
| A monorepo where you need one service | `--filter=blob:none` + `--sparse` |
| `blame`/`log` over all history offline | a full clone |
| Huge binary files | LFS or external storage |

## Material levels

| Level | Contents |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | shallow and partial clones, sparse-checkout |
| [2. Advanced](advanced.en.md) | size comparison, maintenance, the commit graph, large files, monorepos |
| [3. Expert](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn git 13-large-repositories level 5` |
| 6. Tests | not generated yet — `/learn git 13-large-repositories level 6` |

## Related materials

- Earlier: [03 · Remotes](../03-remotes/overview.en.md), [11 · Internals](../11-internals/overview.en.md), [12 · Rewriting history](../12-rewriting-history/overview.en.md)
- Monorepos and CI: [CI/CD: Git workflows](../../../cicd/modules/02-git-workflows/overview.en.md)
- Dependencies inside a repository: [14 · Submodules and subtrees](../14-submodules-and-subtrees/overview.en.md)
