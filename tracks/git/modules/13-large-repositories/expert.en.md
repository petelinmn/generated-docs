---
title: "Large repositories: expert"
lang: en
track: git
kind: module
doc: expert
slug: 13-large-repositories
part: 3
tags: [git, partial-clone, shallow-clone, sparse-checkout, monorepo, commit-graph, maintenance, lfs]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Large repositories: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A partial clone relies on protocol v2: the client sends the server a `filter` in the `fetch` request, and the server builds a pack without the excluded objects. The client requests missing objects by hash from the *promisor remote*; a special pack marked `.promisor` exists for them. Commands that walk objects must survive missing objects; for diagnostics there is `rev-list --missing=print`.

A shallow clone stores a list of "boundaries" in `.git/shallow`: commits whose parents are considered absent.

## Reference

### Cloning options

| Option | What is downloaded | Typical gain |
|---|---|---|
| (default) | everything | none |
| `--depth N` | the last N commits | history |
| `--shallow-since=date` | commits after the date | history |
| `--single-branch` | one branch | other branches |
| `--filter=blob:none` | commits and trees | file contents |
| `--filter=blob:limit=N` | no blobs over N | large files |
| `--filter=tree:0` | commits only | trees and files |
| `--sparse` | the working tree is the root | working tree |
| `--no-checkout` | no working tree | checkout time |

### sparse-checkout commands

| Command | Effect |
|---|---|
| `init --cone` | enable cone mode |
| `set paths…` | replace the list |
| `add paths…` | extend |
| `list` | show |
| `reapply` | reapply the rules |
| `disable` | restore the full tree |

### Maintenance

| `maintenance` task | What it does |
|---|---|
| `gc` | full garbage collection |
| `commit-graph` | update the commit graph |
| `prefetch` | download objects into `refs/prefetch/` |
| `loose-objects` | pack loose objects |
| `incremental-repack` | merge packs through the multi-pack-index |
| `pack-refs` | pack references |

## Gotchas

### A shallow clone and `blame`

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

In a one-commit repository `git blame` attributes every line to that commit, because there are no ancestors.

### A partial clone goes to the network quietly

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

After a clone without `checkout` there are no `blob` objects at all. `git blame` or `git log -p` over a large history will fetch them one by one, can take very long or fail offline. The fix: `git fetch --refetch` or prefetching the needed paths.

### sparse-checkout does not delete objects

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

After `set svc/a` the working tree has 10 files, but the objects in `.git` stay if they were fetched earlier.

### `incremental-repack` needs packs

`incremental-repack` needs an existing pack: in an empty fresh repository the task failed with `no pack files to index`. Run `git gc` first (after it the task worked and created a `multi-pack-index`).

### Small sizes in test repositories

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

In a repository whose files do not change `--depth` does not reduce the size. Evaluate modes on real data.

## Trade-offs and alternatives

| Mode | Plus | Minus |
|---|---|---|
| Full clone | everything is available offline | slow and big |
| `--depth` | fast for CI | incomplete history, merge limits |
| `blob:none` | history intact, little data | network when reading contents |
| `tree:0` | minimal size | many requests to the server |
| sparse-checkout | compact working tree | does not shrink history |
| Several repositories instead of a monorepo | independence | harder cross-cutting changes |

## Interview questions

**1. How does a shallow clone differ from a partial one?**

<details><summary>Answer</summary>

A shallow clone truncates history (`--depth`); a partial one keeps all history but does not download some objects (`--filter`) until they are needed.

</details>

**2. What is a *promisor remote*?**

<details><summary>Answer</summary>

A remote from which missing objects can be fetched on demand.

</details>

**3. When is `--depth 1` undesirable?**

<details><summary>Answer</summary>

For development: there is no history for `log`, `blame` or finding a common ancestor when merging.

</details>

**4. How do you turn a shallow clone into a full one?**

<details><summary>Answer</summary>

`git fetch --unshallow`.

</details>

**5. What does `git sparse-checkout set svc/a` do?**

<details><summary>Answer</summary>

It leaves only the root files and the `svc/a` folder in the working tree (cone mode).

</details>

**6. What does `commit-graph` store?**

<details><summary>Answer</summary>

Commit metadata (parents, date, generation), speeding up history traversal.

</details>

**7. Why a `multi-pack-index`?**

<details><summary>Answer</summary>

A single index over several pack files, so everything need not be repacked into one huge pack.

</details>

**8. Why can't large binaries just be deleted in the next commit?**

<details><summary>Answer</summary>

They stay in history and in every clone. You need to rewrite history (see module 12) or keep them outside Git.

</details>

**9. Gotcha: `git clone --filter=blob:none`, then `git blame` offline. What happens?**

<details><summary>Answer</summary>

For older file versions `blame` needs missing blobs; offline the command fails.

</details>

**10. What is `git maintenance start` for?**

<details><summary>Answer</summary>

It sets up regular background maintenance (prefetch, commit-graph, repack and so on).

</details>

**11. Does sparse-checkout reduce the size of `.git`?**

<details><summary>Answer</summary>

Not by itself; only together with a partial clone are objects not downloaded.

</details>

**12. What is better for CI: `--depth 1` or `blob:none`?**

<details><summary>Answer</summary>

Usually `--depth 1` (only a snapshot is needed). `blob:none` helps when you need history and `log` but not every file.

</details>

## Cheat sheet

```bash
git clone --depth 1 URL
git clone --filter=blob:none URL
git clone --filter=blob:none --sparse URL
git sparse-checkout set path
git fetch --unshallow
git rev-list --objects --all --missing=print
git commit-graph write --reachable
git maintenance start
```

## Related materials

- [Quiz](quiz.en.md)
- [03 · Remotes](../03-remotes/expert.en.md)

## Sources

- [Partial clone design](https://git-scm.com/docs/partial-clone)
- [git-rev-list: --missing](https://git-scm.com/docs/git-rev-list)
- [git-sparse-checkout](https://git-scm.com/docs/git-sparse-checkout)
- [gitformat-commit-graph](https://git-scm.com/docs/gitformat-commit-graph)
