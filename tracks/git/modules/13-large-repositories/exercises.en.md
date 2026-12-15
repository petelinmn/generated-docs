---
title: "Exercises: Large repositories"
lang: en
track: git
kind: module
doc: exercises
slug: 13-large-repositories
part: 3
tags: [git, partial-clone, shallow-clone, sparse-checkout, monorepo, commit-graph, maintenance, lfs]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Exercises: Large repositories

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

## 1. 🟢 A shallow clone

**Task:** clone a repository with `--depth 1`, count the commits, then fetch the history.

**Expected result:** 1 commit, then 10.

<details><summary>Hint</summary>

`git rev-list --count HEAD`, `git fetch --unshallow`.

</details>

<details><summary>Solution</summary>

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

</details>

## 2. 🟡 A clone without files

**Task:** make a `--filter=blob:none --no-checkout` clone and show there are no `blob` objects, and that after `checkout` they appeared.

**Expected result:** first only `commit` and `tree`, then `blob` too.

<details><summary>Hint</summary>

`git cat-file --batch-all-objects --batch-check='%(objecttype)'`.

</details>

<details><summary>Solution</summary>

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

</details>

## 3. 🟡 One service from a monorepo

**Task:** clone so that only the folder `svc/a` ends up in the working tree.

**Expected result:** 10 files in the working tree.

<details><summary>Hint</summary>

`--sparse` and `sparse-checkout set`.

</details>

<details><summary>Solution</summary>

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

</details>

## 4. 🔴 Compare the modes

**Task:** measure the size of `.git` for a full clone, `--depth 1`, `blob:none` and `tree:0`; explain the differences.

**Expected result:** a table of sizes and an explanation of why `--depth 1` did not help.

<details><summary>Hint</summary>

`du -sk x/.git`, `--no-checkout`.

</details>

<details><summary>Solution</summary>

```console
$ for m in "" "--depth 1" "--filter=blob:none" "--filter=tree:0"; do git clone -q --no-checkout $m file:///tmp/srv x; du -sk x/.git; rm -rf x; done
484	# full
484	# --depth 1 (every file already exists in the tip commit)
184	# --filter=blob:none
184	# --filter=tree:0
$ git clone -q --no-checkout --filter=tree:0 file:///tmp/srv x && cd x
$ git cat-file --batch-all-objects --batch-check='%(objecttype)' | sort | uniq -c
     10 commit
```

</details>

## 5. 🔴 Maintenance

**Task:** create a commit graph and a multi-pack-index.

**Expected result:** a `commit-graph` file and a `multi-pack-index` in the `.git` directories.

<details><summary>Hint</summary>

`git gc` first, then `maintenance run --task=incremental-repack`.

</details>

<details><summary>Solution</summary>

```console
$ git commit-graph write --reachable
$ ls .git/objects/info
commit-graph
$ git gc -q                                # incremental-repack needs an existing pack
$ git maintenance run --task=incremental-repack
$ ls .git/objects/pack | sed 's/pack-[0-9a-f]*/pack-H/' | sort | uniq -c
      1 multi-pack-Hindex
      1 pack-H.idx
      1 pack-H.pack
      1 pack-H.rev
```

</details>
