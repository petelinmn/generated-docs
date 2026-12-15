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
updated: 2026-12-15
---

# Internals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked on Git 2.53 in an Ubuntu 26.04 container. Your hashes will differ, but the same content always has the same hash.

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

## Beginner mistakes

- ❌ Thinking Git stores "differences" between versions → ✅ it stores snapshots and computes the differences (and compresses into a pack).
- ❌ Thinking a branch is a set of commits → ✅ a branch is a pointer to one commit.
- ❌ Repairing a repository by editing `.git` by hand → ✅ use `git update-ref` and `git symbolic-ref`.

## Related materials

- [Advanced](advanced.en.md)
- [01 · Git basics](../01-basics/basics.en.md)

## Sources

- [Pro Git: Git Objects](https://git-scm.com/book/en/v2/Git-Internals-Git-Objects)
- [Pro Git: Git References](https://git-scm.com/book/en/v2/Git-Internals-Git-References)
- [git-cat-file](https://git-scm.com/docs/git-cat-file)
- [git-hash-object](https://git-scm.com/docs/git-hash-object)
