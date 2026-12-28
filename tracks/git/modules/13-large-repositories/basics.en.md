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
updated: 2026-12-28
---

# Large repositories: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

## What this module is about

The repository from [module 01](../01-basics/basics.en.md) grows with time: decades of history, binary files, a monorepo of hundreds of projects. A full clone takes a lot of time and space while often only the last snapshot or one folder is needed. By the end of the module the reader can:

- make a shallow clone (`--depth`) and fetch more history;
- make a partial clone (`--filter=blob:none`) and explain where data is loaded from;
- limit the working tree to folders through `sparse-checkout`;
- choose a variant for CI, development and a monorepo.

## The model: what exactly to download

A clone has three dimensions: **history depth** (how many commits), **content** (trees and blobs) and the **working tree** (which files lie on disk). Each can be limited separately. A **shallow** clone cuts by depth: there is no old history. A **partial** clone keeps the whole history but does not download objects that it "promises" (promisor) to load from the server on demand. **Sparse-checkout** does not shrink the object database but only chooses which files to expand on disk; together with a partial clone it also saves download. An analogy: a library. One can take only the latest magazine issue (shallow), the catalog without the books themselves (partial) or one shelf (sparse).

```mermaid
flowchart LR
  F["full clone: all commits, trees, blobs, all files"]
  F --> S["--depth: fewer commits"]
  F --> P["--filter=blob:none: no blobs until needed"]
  F --> R["sparse-checkout: fewer files on disk"]
```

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

## A scenario: what each kind of clone costs

A repository of 20 commits, in each of which a binary file `svc/data.bin` of 200 KB is replaced; a small `docs/notes.txt` lies beside it. Four clones of one repository show how they differ. For a partial clone the server must allow filters (`uploadpack.allowFilter`); large hosts enable this themselves. Sizes on another machine will differ slightly.

```bash
git init -q big && cd big
mkdir svc docs
for i in $(seq 1 20); do
  head -c 200000 /dev/urandom > svc/data.bin
  echo "note $i" >> docs/notes.txt
  git add . && git commit -qm "Commit $i"
done
cd ..
git -C big config uploadpack.allowFilter true   # the "server" must allow filters
ROOT=$(pwd -W 2>/dev/null || pwd)
SRC="file://$ROOT/big"
size() { du -sk "$1/.git" | cut -f1; }
git clone -q "$SRC" full
git clone -q --depth 1 "$SRC" shallow
git clone -q --filter=blob:none --no-checkout "$SRC" blobless
git clone -q --filter=blob:none --sparse "$SRC" sparse && git -C sparse sparse-checkout set docs
echo "clone      .git KB  commits  files in the working tree"
for c in full shallow blobless sparse; do
  printf "%-10s %7s  %7s  %s\n" $c $(size $c) $(git -C $c rev-list --count HEAD) $(find $c -path $c/.git -prune -o -type f -print | wc -l)
done
```

```text
clone      .git KB  commits  files in the working tree
full          4000       20  2
shallow        274        1  2
blobless        85       20  0
sparse          94       20  1
```

### Walkthrough

- A full clone downloads all 20 versions of the file: about 4 MB in `.git` (20 × 200 KB of incompressible random data).
- `--depth 1` takes only the last commit: one commit in history and one version of the file (about 270 KB) but there is no history and `blame` and searching old commits do not work.
- `--filter=blob:none` downloads all commits and trees but not file contents: the history is complete (20 commits), `.git` is about 85 KB and there are no files in the working tree (`--no-checkout`). Contents are fetched on demand at `checkout` or `show`.
- `--sparse` together with `sparse-checkout set docs` leaves one file from the `docs` directory in the working tree and downloads only the needed blobs: about 94 KB.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a CI build needs only the last snapshot | `--depth 1` | a full clone |
| daily development in a large repository | `--filter=blob:none` | `--depth` (no history) |
| a monorepo, one subsystem is needed | `--filter=blob:none --sparse` + `sparse-checkout set path` | a full clone |
| `blame` and history search are needed | a full or partial clone | a shallow clone |
| huge binary files in history | a partial clone; Git LFS | a full clone |

Comparison with analogues: A shallow clone is cheap but breaks work with history; a partial one keeps history and saves space but needs a network at the first access to content and filter support on the server. An alternative for large binary files is Git LFS (it stores pointers in Git and the content separately). For monorepos `git sparse-checkout` together with `scalar` is also used. More in the [advanced theory](advanced.en.md); the basics of working with servers are in [module 03](../03-remotes/basics.en.md).

## Try it yourself

1. Why does `git blame` work poorly in a clone with `--depth 1`?
2. What happens if `git show` is run for an old commit in a partial clone without a network?
3. Does `sparse-checkout` reduce the size of `.git` without `--filter`?

<details>
<summary>Answers</summary>

1. The clone has no ancestors of the commit so there is nothing to determine the authors of lines before the last commit; `git fetch --unshallow` fetches the history.
2. Git tries to fetch the missing blob from the server and gives an error if there is no server: promisor objects cannot be obtained locally.
3. No: all objects stay in `.git` and only the set of files on disk is limited. The size of `.git` is reduced by the filter `--filter=blob:none`.

</details>

## Beginner mistakes

- ❌ `--depth 1` on a developer machine, then surprise that `git log` is short → ✅ for development use `--filter=blob:none`.
- ❌ Expecting `git clone --filter` to work on any server → ✅ the server must allow filters.
- ❌ Thinking sparse-checkout shrinks `.git` → ✅ it shrinks only the working tree; objects are skipped only together with `--filter`.

## Summary

- `--depth N` downloads only the last N commits; `git fetch --unshallow` fetches the rest.
- `--filter=blob:none` keeps all history and fetches file contents on demand.
- `sparse-checkout set path` limits the files on disk; download savings appear together with the filter.
- CI usually uses `--depth 1` and development a partial clone.
- For large binary files Git LFS fits.

**Next:** how to include external projects inside a repository — submodules and subtrees — in [module 14](../14-submodules-and-subtrees/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [03 · Remotes](../03-remotes/basics.en.md)

## Sources

- [git-clone: --depth, --filter, --sparse](https://git-scm.com/docs/git-clone)
- [git-sparse-checkout](https://git-scm.com/docs/git-sparse-checkout)
- [Partial clone](https://git-scm.com/docs/partial-clone)
- [Pro Git: Git Tools — Bundling](https://git-scm.com/book/en/v2/Git-Tools-Bundling)
