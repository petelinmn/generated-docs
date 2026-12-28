---
title: "Large repositories: advanced"
lang: en
track: git
kind: module
doc: advanced
slug: 13-large-repositories
part: 3
tags: [git, partial-clone, shallow-clone, sparse-checkout, monorepo, commit-graph, maintenance, lfs]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Large repositories: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

## Size comparison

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

In this test repository (10 commits, each adding a new file) `--depth 1` saves nothing, because every file also exists in the last commit. The gain from `--depth` shows when files change and accumulate versions. `--filter=blob:none` excludes file contents (184 KB instead of 484 KB), and `tree:0` leaves only commits.

## Maintenance

A large repository is slowed down not only by the objects but by how they are organised: dozens of pack files, history traversal. The commit graph and the multi-pack-index address that:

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

- `commit-graph` is a file of commit metadata (parents, dates): it speeds up `log`, `merge-base`, `--contains`.
- `multi-pack-index` is a shared index over several pack files.
- `git maintenance run --task=…` runs tasks individually; `git maintenance start` sets up scheduled background runs.

The `maintenance.strategy=incremental` strategy enables a set of light tasks instead of a heavy `gc`.

## Large files

Every version of a large binary stays in history forever. Options:

| Approach | How it works | Downside |
|---|---|---|
| Git LFS | the repository holds a pointer, the file is on a separate server | needs a server and a client |
| External storage (S3, artifacts) | Git holds only a link or a hash | versions must be agreed by hand |
| Partial clone `blob:limit=…` | large files are fetched on demand | depends on the server |

> ⚠️ Verify: Git LFS is not installed in the lab image, so its commands (`git lfs track`, `git lfs install`) were not run here; check the Git LFS documentation.

## Monorepos

- Separate directory ownership (CODEOWNERS) so changes do not collide.
- Combine `--filter=blob:none` and `sparse-checkout` for developers and `--depth 1` for CI.
- Enable a filesystem monitor (`core.fsmonitor`) and the untracked cache: they speed up `git status`.

> ⚠️ Verify: the speed effect of `core.fsmonitor` was not measured in this lab; check the `git-config` and `git-fsmonitor--daemon` documentation.

## Best practices

- For CI use `--depth 1`; for development `--filter=blob:none`.
- Do not commit build artifacts and large binaries; if you already did, see [12 · Rewriting history](../12-rewriting-history/basics.en.md).
- Run `git maintenance start` on developer machines.

## Related materials

- [Expert](expert.en.md)
- [11 · Internals](../11-internals/advanced.en.md)

## Sources

- [git-maintenance](https://git-scm.com/docs/git-maintenance)
- [git-commit-graph](https://git-scm.com/docs/git-commit-graph)
- [git-multi-pack-index](https://git-scm.com/docs/git-multi-pack-index)
- [Git LFS](https://git-lfs.com/)
- [git-fsmonitor--daemon](https://git-scm.com/docs/git-fsmonitor--daemon)
