---
title: "Remote repositories: expert"
lang: en
track: git
kind: module
doc: expert
slug: 03-remotes
part: 1
tags: [git, remote, push, pull, fetch, tracking-branch]
versions: "Git 2.53"
status: draft
updated: 2026-12-14
---

# Remote repositories: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/examples/)

**Code:** [`examples/04-force-with-lease.sh`](code/examples/04-force-with-lease.sh). The scripts create everything in a temporary folder and clean up after themselves, so paths may differ from the ones in the text; the behavior and output are the same.

## Under the hood

The exchange is defined by a **refspec**, a `source:destination` rule:

```console
$ git config --get-all remote.origin.fetch
+refs/heads/*:refs/remotes/origin/*
```

All server branches go into `refs/remotes/origin/`; `+` allows a non-fast-forward update of these local copies. On `fetch` and `push` the sides first find out which objects already exist and transfer only the missing ones as a pack file. The transport is SSH, HTTPS or a local path.

`git push` without arguments follows `push.default`; the default `simple` sends the current branch to the upstream branch of the same name.

## Reference

### Remotes

| Command | Effect |
|---|---|
| `git remote add name url` | add |
| `git remote set-url name url` | change the address |
| `git remote show name` | details and branches |
| `git remote rename`, `remove` | rename, delete |
| `git ls-remote name` | references on the server without downloading |

### fetch and pull

| Option | Effect |
|---|---|
| `--all` | all remotes |
| `--prune` | remove stale references |
| `--tags` | all tags |
| `--depth 1`, `--unshallow` | shallow history and restoring it |
| `--filter=blob:none` | partial clone: content on demand |
| `pull --ff-only` | update only if nothing diverged |
| `pull --rebase --autostash` | stash changes, replay commits, restore |

### push

| Option | Effect |
|---|---|
| `-u` | remember the upstream |
| `--delete branch` | delete on the server |
| `--follow-tags`, `--tags` | annotated tags; all tags |
| `--force-with-lease[=ref:hash]` | rewrite if the server has not changed |
| `--force-if-includes` | in addition: what was seen is included |
| `--atomic` | all references or none |
| `--dry-run` | show without sending |

### Fork

The usual way to contribute to someone else's project: `origin` is your fork, `upstream` the original repository.

```bash
git remote add upstream https://example.com/original.git
git fetch upstream
git rebase upstream/main
```

## Gotchas

### fetch weakens force-with-lease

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

A background `fetch` by an IDE has the same effect. It is safer to name the expected hash, `--force-with-lease=main:8788866`, or to add `--force-if-includes`.

### pull without a strategy stops

```console
$ git pull
hint: You have divergent branches and need to specify how to reconcile them.
...
fatal: Need to specify how to reconcile divergent branches.
$ git pull --rebase
Rebasing (1/1)Successfully rebased and updated refs/heads/main.
$ git log --oneline --graph
* 3ce86ce Three from Ann
* 78d0c5b Two from Bob
* bbc7f7c One
$ git push
To /lab/g/server.git
   78d0c5b..3ce86ce  main -> main
```

### Tags do not travel with push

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

`^{}` is the commit an annotated tag points to.

### A deleted branch “lives” locally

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

### clone --depth breaks history

A shallow clone has no old commits: `merge-base` may not be found. A frequent cause of strange CI errors — pipelines clone shallowly by default.

## Trade-offs and alternatives

| Choice | Plus | Minus |
|---|---|---|
| `pull --rebase` | linear history | rewrites your commits |
| `pull --no-rebase` | rewrites nothing | extra merge commits |
| `pull --ff-only` | no surprises | divergence is solved by hand |
| SSH | keys, no passwords | key setup |
| HTTPS | passes through proxies | tokens and a credential manager |

## Interview questions

**1. How does fetch differ from pull?**

<details><summary>Answer</summary>

`fetch` only updates the tracking references, `pull` then combines them with the current branch.

</details>

**2. What is origin/main?**

<details><summary>Answer</summary>

A local reference to where `main` was on the server at the last exchange.

</details>

**3. Why was push rejected with fetch first?**

<details><summary>Answer</summary>

The update would not be a fast-forward: the server has commits you do not have.

</details>

**4. Why is force-with-lease better than force, and when does it not help?**

<details><summary>Answer</summary>

It checks that the server has not changed since you last looked. It does not help after a `fetch` whose changes you did not include.

</details>

**5. How do you undo a commit that was already pushed?**

<details><summary>Answer</summary>

`git revert` and a normal `push`.

</details>

**6. What is a bare repository?**

<details><summary>Answer</summary>

A repository without a working tree; used as a shared server.

</details>

**7. What is a refspec?**

<details><summary>Answer</summary>

A rule mapping source references to destination ones, for example `+refs/heads/*:refs/remotes/origin/*`.

</details>

**8. Trick: a tag was created, push succeeded, but the release does not have it. Why?**

<details><summary>Answer</summary>

Tags are sent separately: `git push origin v1.0` or `--follow-tags`.

</details>

**9. How do you get a colleague's branch?**

<details><summary>Answer</summary>

`git fetch`, then `git switch feature`: the branch is created and tracks `origin/feature`.

</details>

**10. What is upstream for when working with a fork?**

<details><summary>Answer</summary>

To get the changes of the original project while sending yours to your own copy.

</details>

## Cheat sheet

```bash
git fetch --prune
git pull --rebase --autostash
git push -u origin HEAD
git push --force-with-lease --force-if-includes
git push --follow-tags
```

## Related materials

- [Quiz](quiz.en.md)
- [CI/CD: build and test](../../../cicd/modules/04-build-and-test/overview.en.md)

## Sources

- [The Refspec](https://git-scm.com/book/en/v2/Git-Internals-The-Refspec)
- [git-config: push.default](https://git-scm.com/docs/git-config#Documentation/git-config.txt-pushdefault)
- [git-clone](https://git-scm.com/docs/git-clone)
