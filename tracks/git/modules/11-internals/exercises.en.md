---
title: "Exercises: Internals"
lang: en
track: git
kind: module
doc: exercises
slug: 11-internals
part: 3
tags: [git, internals, objects, blob, tree, commit, refs, packfile, sha-256, plumbing]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Exercises: Internals

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

## 1. 🟢 A content hash

**Task:** compute the hash of the string `hello` (with a newline) and check that `sha1sum` by hand gives the same result.

**Expected result:** `ce013625030ba8dba906f756967f9e9ca394464a`.

<details><summary>Hint</summary>

Git hashes `blob 6\0hello\n`.

</details>

<details><summary>Solution</summary>

```console
$ echo "hello" | git hash-object --stdin          # compute the id only
ce013625030ba8dba906f756967f9e9ca394464a
$ echo "hello" | git hash-object -w --stdin       # and store the object
ce013625030ba8dba906f756967f9e9ca394464a
$ git cat-file -t ce013625030ba8dba906f756967f9e9ca394464a
blob
$ git cat-file -p ce013625030ba8dba906f756967f9e9ca394464a
hello
$ git cat-file -s ce013625030ba8dba906f756967f9e9ca394464a
6
$ find .git/objects -type f | sed "s|.git/objects/||"
ce/013625030ba8dba906f756967f9e9ca394464a
$ printf "blob 6\0hello\n" | sha1sum              # the id is a hash of "type size\0content"
ce013625030ba8dba906f756967f9e9ca394464a  -
```

</details>

## 2. 🟡 A commit by hand

**Task:** create a commit with one file without using `git add` or `git commit`.

**Expected result:** `git log --oneline` shows the commit `first`.

<details><summary>Hint</summary>

The chain: blob → index → tree → commit → branch.

</details>

<details><summary>Solution</summary>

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

</details>

## 3. 🟡 One blob for two files

**Task:** create two files with identical content in different directories and verify there is a single blob.

**Expected result:** both `ls-tree -r` entries have the same hash.

<details><summary>Hint</summary>

`git ls-tree -r HEAD`.

</details>

<details><summary>Solution</summary>

```console
$ git ls-tree HEAD
100644 blob e45c9c2666d44e0327c1f9c239a74c508336053e	c.txt
040000 tree 943fcef4d43415a41e23c6ae0c4989066e51fa87	src
$ git ls-tree -r HEAD                              # src/a.py and src/lib/b.py have the same content
100644 blob e45c9c2666d44e0327c1f9c239a74c508336053e	c.txt
100644 blob 01b2d72fa7adf9c144566181bb3a2715edb834b1	src/a.py
100644 blob 01b2d72fa7adf9c144566181bb3a2715edb834b1	src/lib/b.py
```

</details>

## 4. 🔴 An annotated tag as an object

**Task:** create an annotated and a lightweight tag and determine the object type each points at.

**Expected result:** `tag` and `commit`.

<details><summary>Hint</summary>

`git cat-file -t` and `git for-each-ref`.

</details>

<details><summary>Solution</summary>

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

</details>

## 5. 🔴 Measure the effect of gc

**Task:** make 20 commits, appending a line to a large file, and compare the size of the objects before and after `gc`.

**Expected result:** the size drops by an order of magnitude, and the pack has deltas.

<details><summary>Hint</summary>

`du -sk .git/objects`, `git verify-pack -s`.

</details>

<details><summary>Solution</summary>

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

</details>
