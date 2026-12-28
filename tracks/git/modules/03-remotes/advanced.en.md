---
title: "Remote repositories: advanced"
lang: en
track: git
kind: module
doc: advanced
slug: 03-remotes
part: 1
tags: [git, remote, push, pull, fetch, tracking-branch]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Remote repositories: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/examples/)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Code:** [`examples/03-upstream-and-prune.sh`](code/examples/03-upstream-and-prune.sh), [`examples/05-tags.sh`](code/examples/05-tags.sh). The scripts create everything in a temporary folder and clean up after themselves, so paths may differ from the ones in the text; the behavior and output are the same.

## The upstream of a new branch

```console
$ git switch -c feature
$ echo f > f.txt; git add .; git commit -qm "Feature"
$ git push
fatal: The current branch feature has no upstream branch.
...
$ git push -u origin feature
To /lab/g/server.git
 * [new branch]      feature -> feature
branch 'feature' set up to track 'origin/feature'.
```

`-u` remembers the link, afterwards plain `git push` and `git pull` are enough. The `push.autoSetupRemote=true` setting does it automatically.

## Branches deleted on the server

```console
$ # Bob deleted the branch on the server
$ git fetch
$ git branch -r
  origin/HEAD -> origin/main
  origin/feature
  origin/main
$ git fetch --prune
From /lab/g/server
 - [deleted]         (none)     -> origin/feature
$ git branch -vv
* feature a70a58c [origin/feature: gone] Feature
  main    3ce86ce [origin/main] Three from Ann
```

A plain `fetch` does not remove stale `origin/…` references; `--prune` does (or `git config --global fetch.prune true`). A local branch marked `gone` is deleted by hand. To delete a branch on the server: `git push origin --delete feature`.

## Force pushing

```console
$ # Bob pushed "Bob work"; Ann amended her last commit and has not fetched
$ git push --force-with-lease
To /lab/g/server.git
 ! [rejected]        main -> main (stale info)
error: failed to push some refs to '/lab/g/server.git'
$ git fetch -q
$ git push --force-with-lease
To /lab/g/server.git
 + 8788866...cf53819 main -> main (forced update)
$ git log --oneline -3 origin/main
cf53819 Rewritten
78d0c5b Two from Bob
bbc7f7c One
```

`--force-with-lease` pushes only if the branch on the server is still where you last saw it. But after `git fetch` what you “saw” was updated, so the check let the rewrite through: Bob's commit disappeared from `main`. Add `--force-if-includes`: it requires the commits you saw to be taken into account in your branch.

## Tags

```console
$ git tag -a v1.0 -m "Release 1.0"
$ git push
Everything up-to-date
$ git ls-remote --tags origin
$ git push origin v1.0
To /lab/g/server.git
 * [new tag]         v1.0 -> v1.0
$ git ls-remote --tags origin
d2252d1e0fef7de73e42ec3055ee834f3f427882	refs/tags/v1.0
cf53819515be12dcf2903d2ea6b70401e8107a85	refs/tags/v1.0^{}
```

A plain `push` does not send tags. `git push --follow-tags` sends annotated tags together with the commits.

## Best practices

- Protect shared branches against force push on the server.
- `git fetch` before starting work.
- Mark releases with annotated tags.

## Related materials

- [Expert](expert.en.md)
- [CI/CD: releases and versioning](../../../cicd/modules/10-releases-and-versioning/overview.en.md)

## Sources

- [git-push --force-with-lease](https://git-scm.com/docs/git-push#Documentation/git-push.txt---no-force-with-lease)
- [git-fetch](https://git-scm.com/docs/git-fetch)
- [Pro Git: Tagging](https://git-scm.com/book/en/v2/Git-Basics-Tagging)
