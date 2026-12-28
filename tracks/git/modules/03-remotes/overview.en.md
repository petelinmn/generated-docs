---
title: "Remote repositories"
lang: en
track: git
kind: module
doc: overview
slug: 03-remotes
part: 1
levels: [1, 2, 3, 4, 5]
tags: [git, remote, push, pull, fetch, tracking-branch]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Remote repositories

🌐 [Русский](overview.ru.md) · **English**

> Module: clone, fetch, pull, push, tracking branches and safe force pushing.

## In a nutshell

Git is distributed: every participant has a full repository. A **remote** is a named address of another copy (usually `origin`) with which commits are exchanged. `fetch` downloads other people's changes, `pull` also combines them with yours, `push` sends yours.

## Key ideas

- `clone` copies the history and configures `origin`.
- `origin/main` is a local memory of the server state at the last contact.
- `fetch` changes nothing in your branches, so it is always safe.
- `pull` = `fetch` + `merge` or `rebase`.
- `push` is rejected if the server has commits you lack.
- A force push erases other people's work unless you check what you are erasing.

## Minimal example

```console
$ git init -q --bare server.git        # plays the role of the server
$ git clone server.git ann
Cloning into 'ann'...
warning: You appear to have cloned an empty repository.
done.
$ cd ann; echo one > a.txt; git add .; git commit -qm "One"
$ git push
To /lab/g/server.git
 * [new branch]      main -> main
$ git remote -v
origin	/lab/g/server.git (fetch)
origin	/lab/g/server.git (push)
$ git branch -vv
* main bbc7f7c [origin/main] One
```

## When to use and when not

| Situation | Command |
|---|---|
| See what is new without changing anything | `git fetch` |
| Update your branch without merge commits | `git pull --rebase` |
| Send a rewritten branch of **your own** | `git push --force-with-lease --force-if-includes` |
| Rewrite the shared `main` | do not: `git revert` |

## Levels of this material

| Level | What's inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | clone, push, fetch, pull |
| [2. Advanced](advanced.en.md) | upstream, deleting branches, force, tags |
| [3. Expert](expert.en.md) | refspec, reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | scripts with a local "server" (a bare repository): clone and push, diverged branches, upstream and prune, `--force-with-lease`, tags; [exercise solutions](code/solutions/) |
| 6. Tests | not generated yet — `/learn git 03-remotes level 6` |

## Related materials

- Before: [02 · Branching and merging](../02-branching-and-merging/overview.en.md)
- Pull requests and branch protection: [CI/CD: Git for CI/CD](../../../cicd/modules/02-git-workflows/overview.en.md)
- Access over SSH: [Linux: SSH](../../../linux/modules/12-ssh/overview.en.md)
- GitHub from the terminal: [gh](../../../cicd/tools/gh/overview.en.md)
- Undoing published work: [04 · Undoing changes](../04-undoing-changes/overview.en.md)
- Rebase and force push: [06 · Rebase](../06-rebase/overview.en.md)
- Fork and PR workflows: [08 · Workflows](../08-workflows/overview.en.md)
- Checks on push: [10 · Hooks and attributes](../10-hooks-and-attributes/overview.en.md)
- Large repositories and partial clones: [13 · Large repositories](../13-large-repositories/overview.en.md)
- Submodules and subtrees: [14 · Submodules and subtrees](../14-submodules-and-subtrees/overview.en.md)
