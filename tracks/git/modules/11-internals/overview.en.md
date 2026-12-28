---
title: "Internals"
lang: en
track: git
kind: module
doc: overview
slug: 11-internals
part: 3
levels: [1, 2, 3, 4]
tags: [git, internals, objects, blob, tree, commit, refs, packfile, sha-256, plumbing]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Internals

🌐 [Русский](overview.ru.md) · **English**

> Module: what a Git repository really consists of: objects, references, the index, packfiles.

## In a nutshell

Under the convenient commands, Git has a simple model: a **key–value database** where the key is a hash of the content. It has just four kinds of objects: `blob` (file content), `tree` (a directory), `commit` (a snapshot and parents) and `tag` (an annotated tag). Branches, tags and `HEAD` are merely files holding a hash. Understanding this model explains why commits are immutable, where hashes come from and why a rename is "not stored".

## Key ideas

- An object's id is a hash of `type size\0content` (SHA-1; SHA-256 for new repositories).
- The same content is one object: there are no duplicates.
- A `commit` points at a `tree` and parents; changing anything changes the hash of the entire chain.
- A branch is a file with one hash; `HEAD` is a reference to a branch (or straight to a commit).
- Objects lie around as "loose" files, and `git gc` packs them into a pack with delta compression.
- **Porcelain** (`commit`, `merge`) is built on **plumbing** (`hash-object`, `write-tree`).
- Nothing is deleted at once: unreachable objects live until garbage collection.

## Minimal example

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

## When to use it and when not

| Task | Tool |
|---|---|
| Understand why Git behaves the way it does | this model |
| Look at an object's content | `git cat-file -p` |
| Scripting without side effects | plumbing: `rev-parse`, `ls-tree`, `for-each-ref` |
| Everyday work | porcelain, not plumbing |

## Material levels

| Level | Contents |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | blob, tree, commit, references, `HEAD` |
| [2. Advanced](advanced.en.md) | a commit by hand, tags, `packed-refs`, packfiles, the index |
| [3. Expert](expert.en.md) | plumbing reference, object format, SHA-256, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn git 11-internals level 5` |
| 6. Tests | not generated yet — `/learn git 11-internals level 6` |

## Related materials

- Earlier: [01 · Git basics](../01-basics/overview.en.md), [09 · Recovery and bisect](../09-recovery-and-bisect/overview.en.md)
- Hashes and integrity: [Cryptography: hash functions](../../../cryptography/overview.en.md)
- Next: [12 · Rewriting history](../12-rewriting-history/overview.en.md)
- Gitlinks in practice: [14 · Submodules and subtrees](../14-submodules-and-subtrees/overview.en.md)
- Authorship and authenticity: [15 · Signing and security](../15-signing-and-security/overview.en.md)
