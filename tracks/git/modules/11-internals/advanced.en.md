---
title: "Internals: advanced"
lang: en
track: git
kind: module
doc: advanced
slug: 11-internals
part: 3
tags: [git, internals, objects, blob, tree, commit, refs, packfile, sha-256, plumbing]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Internals: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

## A commit by hand

`commit`, `add` and `branch` can be reproduced with plumbing:

```console
$ git update-index --add --cacheinfo 100644,ce013625030ba8dba906f756967f9e9ca394464a,hello.txt
$ git ls-files -s
100644 ce013625030ba8dba906f756967f9e9ca394464a 0	hello.txt
$ git write-tree                                   # the index becomes a tree object
aaa96ced2d9a1c8e72c56b253a0e2fe78393feb7
$ git cat-file -p aaa96ce
100644 blob ce013625030ba8dba906f756967f9e9ca394464a	hello.txt
$ echo "first" | git commit-tree aaa96ce           # a commit with that tree
e105049bda8803e12cc5868c475f9edbaea722a4
$ git cat-file -p e105049
tree aaa96ced2d9a1c8e72c56b253a0e2fe78393feb7
author Ann <ann@example.com> 1796896800 +0000
committer Ann <ann@example.com> 1796896800 +0000

first
$ git update-ref refs/heads/main e105049bda8803e12cc5868c475f9edbaea722a4
$ git log --oneline
e105049 first
```

The sequence: `update-index` puts a blob in the index, `write-tree` turns the index into a tree, `commit-tree` creates a commit with that tree, `update-ref` moves the branch. This is exactly what `git commit` does.

## Tags

```console
$ git tag -a v1 -m "Release 1"
$ git tag light
$ git cat-file -t v1                               # an annotated tag is an object
tag
$ git cat-file -p v1
object 73537395b244e15fd763821d88bc02b56ea7d153
type commit
tag v1
tagger Ann <ann@example.com> 1796896800 +0000

Release 1
$ git cat-file -t light                            # a lightweight tag is just a reference
commit
$ git for-each-ref --format="%(refname) %(objecttype)"
refs/heads/main commit
refs/tags/light commit
refs/tags/v1 tag
```

An annotated tag is a separate object (`tag`) with an author, date and message; it refers to a commit. A lightweight tag is just a reference `refs/tags/name` to a commit. `refs/tags/v1^{}` peels an annotated tag down to the commit.

## References and packed-refs

```console
$ ls .git/refs/heads .git/refs/tags
.git/refs/heads:
main

.git/refs/tags:
light
v1
$ git pack-refs --all
$ ls .git/refs/heads | wc -l
0
$ cat .git/packed-refs
# pack-refs with: peeled fully-peeled sorted
73537395b244e15fd763821d88bc02b56ea7d153 refs/heads/main
73537395b244e15fd763821d88bc02b56ea7d153 refs/tags/light
f185b5bdafa55bb1acfd81d1a27abf8054d4b7c6 refs/tags/v1
^73537395b244e15fd763821d88bc02b56ea7d153
```

Thousands of branches and tags would make thousands of tiny files, so `git pack-refs` (called by `gc`) gathers them into one `.git/packed-refs`. A `^…` line is the commit an annotated tag points at. Git checks the reference file first, then `packed-refs`.

## Packfiles and deltas

```console
$ seq 1 500 > big.txt                                # 20 commits, each appends one line
$ git count-objects -v | head -4                     # 60 loose objects
count: 60
size: 240
in-pack: 0
packs: 0
$ du -sk .git/objects | cut -f1
472
$ git gc -q
$ git count-objects -v | head -4
count: 0
size: 0
in-pack: 60
packs: 1
$ du -sk .git/objects | cut -f1                      # loose objects became deltas
36
$ git verify-pack -s .git/objects/pack/*.idx
non delta: 41 objects
chain length = 1: 19 objects
.git/objects/pack/pack-31576f0f2d9637fe6c50742fc267bcbe8f1feeef.pack: ok
```

20 commits, each appending one line. Loose objects took 472 KB on disk, after `gc` 36 KB: versions of one file are stored as **deltas** against each other (`chain length = 1: 19 objects`). A pack consists of `.pack` (objects) and `.idx` (an index for quick lookup). `git gc` runs automatically when there are many loose objects.

## The index

The index (`.git/index`) is a binary file: a sorted list of paths with the mode, the blob hash and file metadata (time, size) for quick comparison. `git ls-files -s` prints it:

```console
$ git ls-files --stage -- c.txt
100644 e45c9c2666d44e0327c1f9c239a74c508336053e 0	c.txt
```

The number `0` is the stage: on a conflict a path gets entries with stage 1 (the common ancestor), 2 (ours) and 3 (theirs).

## Addressing objects

```console
$ git rev-parse HEAD HEAD^{tree} HEAD~1
0100cef6a088c0c9e86668cad23ec4fd1a8aa950
14ac4437e673e262b15158680a13e529f947ac52
35d79fa4af82f83c8599643b7b48016201119663
$ git cat-file --batch-check <<< "HEAD"
0100cef6a088c0c9e86668cad23ec4fd1a8aa950 commit 197
$ git cat-file -p HEAD
tree 14ac4437e673e262b15158680a13e529f947ac52
parent 35d79fa4af82f83c8599643b7b48016201119663
author Ann <ann@example.com> 1796896800 +0000
committer Ann <ann@example.com> 1796896800 +0000

Big 40
```

`rev-parse` turns any revision expression into a hash; `HEAD^{tree}` is the commit's tree; a short hash is fine while it is unambiguous.

## Best practices

- Do not edit `.git` by hand: use `update-ref` and `symbolic-ref`.
- For scripts prefer plumbing: its output is stable, while porcelain output changes.
- Do not create huge files without need: they stay in history forever (see the modules on large repositories).

## Related materials

- [Expert](expert.en.md)
- [09 · Recovery and bisect](../09-recovery-and-bisect/advanced.en.md)

## Sources

- [Pro Git: Packfiles](https://git-scm.com/book/en/v2/Git-Internals-Packfiles)
- [git-pack-refs](https://git-scm.com/docs/git-pack-refs)
- [git-verify-pack](https://git-scm.com/docs/git-verify-pack)
- [gitformat-index](https://git-scm.com/docs/gitformat-index)
