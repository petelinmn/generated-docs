---
title: "Rewriting history"
lang: en
track: git
kind: module
doc: overview
slug: 12-rewriting-history
part: 3
levels: [1, 2, 3, 4]
tags: [git, filter-branch, filter-repo, force-with-lease, history-rewriting, secrets, range-diff]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Rewriting history

🌐 [Русский](overview.ru.md) · **English**

> Module: how to change existing commits, remove a secret or a huge file from history and not harm colleagues when publishing.

## In a nutshell

Commits are immutable, so "rewriting history" means creating **new** commits and pointing references at them. A local `rebase` and `amend` (see [06 · Rebase](../06-rebase/overview.en.md)) rewrite a few commits. This module is about the heavy cases: removing a file from all of history, fixing the author or messages of hundreds of commits, scrubbing a secret, and how to publish the result.

## Key ideas

- Rewriting changes the hash of a commit and all its descendants, so colleagues have to re-fetch the repository.
- `git filter-branch` is built in but slow and discouraged; for serious work use `git filter-repo` (a separate tool).
- Old objects stay in the repository: the `refs/original` backup, the reflog and the blobs themselves until `gc` removes them.
- A secret that reached a server is considered compromised: **revoke** it first, then clean the history.
- Publish the result with `--force-with-lease`, not `--force`.
- `git range-diff` shows how the new version of a series of commits differs from the old one.
- Alternatives without rewriting: `revert`, `git notes`.

## Minimal example

```console
$ git log --oneline
fff7922 update app
771e3e2 add config
b44a0d7 add app
$ git filter-branch --index-filter 'git rm --cached --ignore-unmatch -q secret.env' -- --all 2>&1 | tail -1
Ref 'refs/heads/main' was rewritten
$ git log --oneline                  # the commits after the change got new hashes
4f1e3b1 update app
4534b1e add config
b44a0d7 add app
$ git ls-tree -r HEAD --name-only
app.txt
$ git for-each-ref --format='%(refname)'     # a backup of the old branch remains
refs/heads/main
refs/original/refs/heads/main
$ git log --oneline refs/original/refs/heads/main
fff7922 update app
771e3e2 add config
b44a0d7 add app
```

## When to use it and when not

| Situation | What to do |
|---|---|
| A secret in history | revoke the secret, then rewrite and force-push |
| An unneeded file or a huge binary | rewrite history with a tool (filter-repo) |
| A mistake in the last unpublished commit | `commit --amend` |
| A mistake in a shared branch | `revert`, not rewriting |
| A comment on a commit is needed | `git notes`, the hash stays |

## Material levels

| Level | Contents |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | what rewriting means, filter-branch, fixing an author |
| [2. Advanced](advanced.en.md) | removing a secret completely, `force-with-lease`, `range-diff`, filter-repo |
| [3. Expert](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn git 12-rewriting-history level 5` |
| 6. Tests | not generated yet — `/learn git 12-rewriting-history level 6` |

## Related materials

- Earlier: [06 · Rebase](../06-rebase/overview.en.md), [11 · Internals](../11-internals/overview.en.md)
- Secrets: [Application security: secrets and configuration](../../../application-security/modules/09-secrets-and-configuration/overview.en.md)
- Large files and monorepos: [13 · Large repositories](../13-large-repositories/overview.en.md)
- Signatures after rewriting: [15 · Signing and security](../15-signing-and-security/overview.en.md)
