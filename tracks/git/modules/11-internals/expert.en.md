---
title: "Internals: expert"
lang: en
track: git
kind: module
doc: expert
slug: 11-internals
part: 3
tags: [git, internals, objects, blob, tree, commit, refs, packfile, sha-256, plumbing]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Internals: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

### Object format

A loose object is a file `.git/objects/xx/yyyy…`, zlib-compressed. The content before compression is `<type> <size>\0<data>`. The id is the hash of that same stream. For a `tree` the data is a sequence of entries `mode name\0<binary hash>`; for a `commit` it is text with the headers `tree`, `parent`, `author`, `committer`, a blank line and the message.

Tree entry modes: `100644` is a regular file, `100755` executable, `120000` a symbolic link, `040000` a directory, `160000` a gitlink (a submodule). Git stores no other permissions.

### SHA-1 and SHA-256

Historically the id is SHA-1 (40 hex characters). A SHA-256 repository is created with `git init --object-format=sha256`; ids are 64 characters and **incompatible** with SHA-1: such repositories cannot exchange objects with ordinary ones without a transition.

```console
$ git init -q --object-format=sha256 r2 && cd r2
$ echo hello | git hash-object --stdin
2cf8d83d9ee29543b34a87727421fdecb7e3f3a183d337639025de576db9ebb4
$ git rev-parse --show-object-format
sha256
```

Git defends against SHA-1 collisions (the "SHA-1DC" implementation detects known attacks), but SHA-256 is the long-term path.

### Packfiles

A pack contains objects, some of which are **deltas** (instructions "take a fragment from the base object and add this"). Git picks the base heuristically (objects similar in name and size), not necessarily the previous version. Delta chains are limited in depth (`pack.depth`, 50 by default). The `.idx` lets Git find an object by hash without reading the whole pack.

### Reachability and garbage collection

`git gc` = `repack` + `prune` + `pack-refs` + reflog expiry. Everything you can reach from references (branches, tags, stash, reflog) counts as reachable. The rest is deleted after `gc.pruneExpire`.

## Reference

### Plumbing commands

| Command | Effect |
|---|---|
| `hash-object [-w] [-t type] [--stdin\|file]` | compute (write) an object |
| `cat-file -t\|-s\|-p\|-e <object>` | type, size, content, existence |
| `cat-file --batch`, `--batch-check` | stream many objects |
| `ls-tree [-r] [-t] <tree>` | the content of a tree |
| `ls-files [-s] [--eol]` | index files |
| `update-index --add --cacheinfo` | write to the index |
| `write-tree`, `read-tree` | index ↔ tree |
| `commit-tree <tree> [-p parent]` | create a commit |
| `update-ref`, `symbolic-ref` | change references |
| `rev-parse`, `rev-list` | revisions → hashes; traversal |
| `for-each-ref`, `show-ref` | list references |
| `verify-pack`, `count-objects`, `fsck` | diagnostics |
| `pack-objects`, `repack`, `prune`, `gc` | packing and cleanup |

### The .git directory

| Path | Content |
|---|---|
| `HEAD` | the current branch or a hash |
| `config` | repository settings |
| `objects/` | loose objects and `pack/` |
| `refs/heads`, `refs/tags`, `refs/remotes` | references; `packed-refs` for packed ones |
| `index` | the index |
| `logs/` | the reflog |
| `hooks/` | hooks |
| `info/exclude` | local exclusions |
| `ORIG_HEAD`, `MERGE_HEAD`, `FETCH_HEAD`… | operation references |

## Gotchas

### The same content is one object, an empty directory is not stored

Git does not store directories separately: an empty directory is absent from a `tree`. A placeholder file (`.gitkeep`) is added for it.

### A file's name is not part of the blob

```console
$ git ls-tree HEAD
100644 blob e45c9c2666d44e0327c1f9c239a74c508336053e	c.txt
040000 tree 943fcef4d43415a41e23c6ae0c4989066e51fa87	src
$ git ls-tree -r HEAD                              # src/a.py and src/lib/b.py have the same content
100644 blob e45c9c2666d44e0327c1f9c239a74c508336053e	c.txt
100644 blob 01b2d72fa7adf9c144566181bb3a2715edb834b1	src/a.py
100644 blob 01b2d72fa7adf9c144566181bb3a2715edb834b1	src/lib/b.py
```

A rename is not stored: the entry's name changes in the tree and the blob stays the same. That is why `log --follow` and `blame` compute it from content.

### A reference can point at any object

A reference can be set to any object, not only a commit (a tag on a blob, `refs/…` on a tree). That is allowed, but most commands expect a commit.

### A hash does not protect against a forged author

A hash guarantees content integrity, not authenticity: the `author` and `committer` fields can be set to anything. Authenticity comes from a signature (module 15).

### The size of .git is not the size of history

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

Before `gc` loose objects take much more than a pack.

## Trade-offs and alternatives

| Decision | Plus | Minus |
|---|---|---|
| Snapshots, not diffs | fast branches and checkout | a pack is needed for compactness |
| Content addressing | deduplication, integrity | the hash changes on any edit |
| SHA-256 | cryptographic strength | incompatibility and weak support |
| Loose objects | simple and quick to write | many files |
| Packfile | compact, deltas | costlier to write and change |

## Interview questions

**1. What objects does a Git repository consist of?**

<details><summary>Answer</summary>

`blob` (file content), `tree` (a directory), `commit` (a snapshot and parents), `tag` (an annotated tag).

</details>

**2. How is an object's id computed?**

<details><summary>Answer</summary>

SHA-1 (or SHA-256) of `type size\0content`.

</details>

**3. What is a branch in terms of structure?**

<details><summary>Answer</summary>

A file `refs/heads/name` with a commit hash; a commit of new work simply overwrites it.

</details>

**4. Why is a file rename "not stored"?**

<details><summary>Answer</summary>

In the `tree` the entry's name changes while the blob stays the same; `diff`, `log --follow` and `blame` detect a rename from content similarity.

</details>

**5. What does `git gc` do?**

<details><summary>Answer</summary>

It packs loose objects into a pack with deltas, packs references, deletes unreachable objects after their retention period and cleans old reflog entries.

</details>

**6. How does a lightweight tag differ from an annotated one?**

<details><summary>Answer</summary>

A lightweight tag is only a reference to a commit; an annotated one is a separate `tag` object with an author, date, message (and a signature).

</details>

**7. Why does changing an old commit change all later ones?**

<details><summary>Answer</summary>

A commit stores its parents' hashes and its hash is computed over all its content, including them. Any change cascades into the hashes of descendants.

</details>

**8. How do you create a commit without `git commit`?**

<details><summary>Answer</summary>

`hash-object -w`, `update-index --cacheinfo`, `write-tree`, `commit-tree`, `update-ref`.

</details>

**9. What does the stage in `git ls-files -s` mean?**

<details><summary>Answer</summary>

`0` is a normal entry; `1`, `2`, `3` are the common ancestor, our and their versions during a merge conflict.

</details>

**10. Gotcha: can a commit's author be forged?**

<details><summary>Answer</summary>

Yes: `author` and `committer` are plain text, and the hash protects only integrity. Authenticity comes from a commit signature.

</details>

**11. Why can't you commit an empty directory?**

<details><summary>Answer</summary>

Git stores files; directories exist in a `tree` only as containers of entries, and an empty `tree` is not created. Add a `.gitkeep`.

</details>

**12. How does a SHA-256 repository differ from an ordinary one?**

<details><summary>Answer</summary>

Ids are 64 characters and the hash is different; such repositories are incompatible with SHA-1 without conversion. It is created with `git init --object-format=sha256`.

</details>

## Cheat sheet

```bash
git cat-file -p <object>          # content
git cat-file -t <object>          # type
git ls-tree -r HEAD               # the tree recursively
git rev-parse HEAD HEAD^{tree}
git ls-files -s                   # the index
git for-each-ref                  # all references
git count-objects -v              # loose and packed
git gc                            # packing and cleanup
git verify-pack -v .git/objects/pack/*.idx
```

## Related materials

- [Quiz](quiz.en.md)
- [01 · Git basics](../01-basics/expert.en.md)

## Sources

- [gitformat-pack](https://git-scm.com/docs/gitformat-pack)
- [hash-function-transition](https://git-scm.com/docs/hash-function-transition)
- [gitglossary](https://git-scm.com/docs/gitglossary)
- [Pro Git: Git Internals](https://git-scm.com/book/en/v2/Git-Internals-Plumbing-and-Porcelain)
