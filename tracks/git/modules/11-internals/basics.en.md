---
title: "Internals: basics"
lang: en
track: git
kind: module
doc: basics
slug: 11-internals
part: 3
tags: [git, internals, objects, blob, tree, commit, refs, packfile, sha-256, plumbing]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Internals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

## What this module is about

So far Git has been a set of commands. To understand why `reset`, `rebase` and `reflog` work as they do it helps to see what Git is made of: a content-addressed object store plus pointer files. The module builds on [module 01](../01-basics/basics.en.md) (three areas) and [module 02](../02-branching-and-merging/basics.en.md) (a branch as a pointer). By the end of the module the reader can:

- explain how the hash of content defines an object;
- tell the four kinds of objects: blob, tree, commit, tag;
- read references: a branch, `HEAD`;
- build a commit with low-level commands and explain the immutability of history.

## The model: a warehouse addressed by content

At the base of Git lies a **"key — value" store** where the key is the hash of the content (SHA-1 or SHA-256 in new repositories). The same content always gives the same key so duplicates are not stored. Around this warehouse there are four kinds of **objects**. A **blob** is the content of a file (without a name). A **tree** is a directory: a list of entries "mode, type, hash, name". A **commit** is a snapshot: a link to the root tree, parents, an author and a message. A **tag** is an annotated label. Objects are immutable and the "moving" things, branches and `HEAD`, are **references (refs)**: small files with a hash. An analogy: a library where books lie under a number computed from the text and a catalog card ("a branch") just records the number.

```mermaid
flowchart LR
  REF["branch main (file)"] --> C2["commit 2"]
  C2 --> C1["commit 1"]
  C2 --> T2["tree"]
  T2 --> B1["blob a"]
  T2 --> B2["blob b"]
  C1 --> T1["tree"]
  T1 --> B1
```

## An object: a hash of the content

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

- `git hash-object` computes the id; `-w` also writes the object into `.git/objects`.
- The hash is SHA-1 of the string `blob 6\0hello\n`: the type, the size, a null byte, the content. That is why identical files in any repository have the same hash.
- The file lives in `.git/objects/ce/0136…`: the first two characters are a directory.
- `git cat-file -t` is the type, `-p` the content, `-s` the size.

## Four kinds of objects

| Object | What it stores |
|---|---|
| `blob` | the content of a file (without a name!) |
| `tree` | a list of entries: mode, type, hash, name |
| `commit` | the tree's hash, parents, author, committer, message |
| `tag` | an annotated tag: object, name, author, message |

```mermaid
flowchart LR
    C2[commit 2] --> T2[tree]
    C2 --> C1[commit 1]
    C1 --> T1[tree]
    T2 --> B1[blob a]
    T2 --> B2[blob b]
    T1 --> B1
```

A file's name lives in the `tree`, not in the `blob`. So identical content under different names is one blob:

```console
$ git ls-tree HEAD
100644 blob e45c9c2666d44e0327c1f9c239a74c508336053e	c.txt
040000 tree 943fcef4d43415a41e23c6ae0c4989066e51fa87	src
$ git ls-tree -r HEAD                              # src/a.py and src/lib/b.py have the same content
100644 blob e45c9c2666d44e0327c1f9c239a74c508336053e	c.txt
100644 blob 01b2d72fa7adf9c144566181bb3a2715edb834b1	src/a.py
100644 blob 01b2d72fa7adf9c144566181bb3a2715edb834b1	src/lib/b.py
```

`src/a.py` and `src/lib/b.py` refer to the same hash.

## References

```console
$ cat .git/refs/heads/main                         # a branch is a file with one hash
e105049bda8803e12cc5868c475f9edbaea722a4
$ cat .git/HEAD                                    # HEAD points at a branch
ref: refs/heads/main
$ git symbolic-ref HEAD
refs/heads/main
```

A branch is a file `.git/refs/heads/name` with a commit hash. `HEAD` usually contains `ref: refs/heads/main`, meaning "I am on branch main". A new commit writes a new hash into the branch file: that is all there is to "moving a branch".

## Immutability

An object cannot be changed: any change gives another hash and so another object. A commit stores its parents' hashes, so changing any old commit changes the hashes of all its descendants. This is how `rebase` and `commit --amend` work: they create **new** objects, and the old ones stay until garbage collection removes them.

## A scenario: build a commit by hand

The commands `git add` and `git commit` are wrappers over several low-level ones. If their steps are performed one by one it is visible what history consists of: a blob, a tree, a commit and a branch pointer. The dates are fixed by environment variables so the hashes are reproducible.

```bash
export GIT_AUTHOR_DATE="2026-12-01T10:00:00+0000" GIT_COMMITTER_DATE="2026-12-01T10:00:00+0000"
git init -q shop && cd shop
echo "--- 1. a blob: the content of a file, stored by hash"
BLOB=$(echo "price=100" | git hash-object -w --stdin)
echo $BLOB
echo "--- 2. put it into the index under a name, then write a tree"
git update-index --add --cacheinfo 100644,$BLOB,price.cfg
TREE=$(git write-tree)
git cat-file -p $TREE
echo "--- 3. a commit points to the tree"
COMMIT=$(echo "Initial commit by hand" | git commit-tree $TREE)
git cat-file -p $COMMIT
echo "--- 4. a branch is a file with the hash"
git update-ref refs/heads/main $COMMIT
git symbolic-ref HEAD refs/heads/main
cat .git/refs/heads/main
git log --oneline
git status --short
echo "--- the file is missing on disk: only objects were written; restore it from the index"
git restore price.cfg
git status --short
cat price.cfg
echo "--- the same content, the same blob: a second name costs nothing"
cp price.cfg price-copy.cfg && git add price-copy.cfg
git ls-files -s
```

```text
--- 1. a blob: the content of a file, stored by hash
e7efc25f1ba112d646dda41e6fa0190f4a087437
--- 2. put it into the index under a name, then write a tree
100644 blob e7efc25f1ba112d646dda41e6fa0190f4a087437	price.cfg
--- 3. a commit points to the tree
tree bfa537eac113baccaf10bab1c6534634ece42a97
author Ann Dev <ann@example.com> 1796119200 +0000
committer Ann Dev <ann@example.com> 1796119200 +0000

Initial commit by hand
--- 4. a branch is a file with the hash
d2429618c411ddd8eec7e710fb79d0b02a3a1e84
d242961 Initial commit by hand
 D price.cfg
--- the file is missing on disk: only objects were written; restore it from the index
price=100
--- the same content, the same blob: a second name costs nothing
100644 e7efc25f1ba112d646dda41e6fa0190f4a087437 0	price-copy.cfg
100644 e7efc25f1ba112d646dda41e6fa0190f4a087437 0	price.cfg
```

### Walkthrough

- `git hash-object -w` puts the content into `.git/objects` and returns the hash: a blob without a name.
- `git update-index --add --cacheinfo` writes into the index the entry "mode 100644, this blob, the name `price.cfg`" and `git write-tree` turns the index into a tree object: a list of entries "mode, type, hash, name".
- `git commit-tree` creates a commit: a link to the tree, an author and a message. There is no parent so it is a root commit.
- The branch `main` is the file `.git/refs/heads/main` with the commit hash; `git update-ref` writes it and `git symbolic-ref HEAD` points `HEAD` at the branch. After that ordinary `git log` and `git status` work like in any repository; `status` shows ` D price.cfg` because nothing was written to disk, only objects, and `git restore` takes the file from the index.
- The file `price-copy.cfg` with the same content gets the same blob hash: two index entries, one object. That is why Git does not spend space on duplicates.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| understand why `rebase` changes hashes | the object model | memorizing commands |
| restore a damaged repository | `git fsck`, `git update-ref` | editing `.git` by hand |
| scripts and tools on top of Git | low-level commands (`cat-file`, `ls-tree`, `rev-parse`) | parsing `git log` output |
| find out whether such a file is in history | the content hash (`git hash-object`) | comparing by name |
| everyday work | ordinary commands (`add`, `commit`) | plumbing (excessive) |

Comparison with analogues: Many systems (SVN, Perforce) store changes as a sequence of differences between versions. Git stores snapshots and computes differences and content addressing gives deduplication and integrity checks. A similar idea is in Docker layers and IPFS. The price: history is immutable so "fixing" a commit creates new objects (`amend`, `rebase`). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Why do two files with the same content in different directories not take double space in the repository?
2. What is stored in the file `.git/refs/heads/main`?
3. Why does changing an old commit change the hashes of all later ones?

<details>
<summary>Answers</summary>

1. The content is the same so the blob hash is the same and the object is one; names are stored in the tree and not in the blob.
2. The hash of the commit the branch points to (40 hexadecimal characters). "Moving a branch" is rewriting this file.
3. A commit contains the hash of its parent; a changed parent gets a new hash so the hash of the descendant that includes it changes too, the whole chain.

</details>

## Beginner mistakes

- ❌ Thinking Git stores "differences" between versions → ✅ it stores snapshots and computes the differences (and compresses into a pack).
- ❌ Thinking a branch is a set of commits → ✅ a branch is a pointer to one commit.
- ❌ Repairing a repository by editing `.git` by hand → ✅ use `git update-ref` and `git symbolic-ref`.

## Summary

- Git is an object store addressed by the hash of content; the same content is one object.
- Four kinds of objects: blob (content), tree (directory), commit (snapshot), tag (label).
- A file name is stored in the tree and not in the blob.
- A branch and `HEAD` are reference files; creating a commit writes a new hash into the branch file.
- Objects are immutable: `amend` and `rebase` create new objects and the old ones stay until garbage collection.

**Next:** how to rewrite history as a whole: changing an author, removing a file from all commits — in [module 12](../12-rewriting-history/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [01 · Git basics](../01-basics/basics.en.md)

## Sources

- [Pro Git: Git Objects](https://git-scm.com/book/en/v2/Git-Internals-Git-Objects)
- [Pro Git: Git References](https://git-scm.com/book/en/v2/Git-Internals-Git-References)
- [git-cat-file](https://git-scm.com/docs/git-cat-file)
- [git-hash-object](https://git-scm.com/docs/git-hash-object)
