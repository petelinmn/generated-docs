---
title: "Rewriting history: basics"
lang: en
track: git
kind: module
doc: basics
slug: 12-rewriting-history
part: 3
tags: [git, filter-branch, filter-repo, force-with-lease, history-rewriting, secrets, range-diff]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Rewriting history: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked on Git 2.53 (an Ubuntu 26.04 container). This module builds on [11 · Internals](../11-internals/basics.en.md): a commit's hash depends on all its content and its parents.

## What "rewriting" means

A commit cannot be changed, only a similar one can be created. When you change an old commit it gets a new hash, and so does every descendant, because a descendant stores its parent's hash. The old commits do not go anywhere: a branch simply no longer points at them.

```mermaid
flowchart LR
    A[A] --> B[B]
    B --> C[C old]
    B --> C2[C' new]
    C2 --> D2[D']
    C --> D[D old]
```

## filter-branch

`git filter-branch` applies filters to all commits of the given references (`-- --all` means all of them).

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

- `--index-filter` changes each commit's index without checking the tree out to disk, which is faster than `--tree-filter`.
- The commit `add app` stayed the same (`b44a0d7`): it is unaffected. The following ones got new hashes.
- The old branch is kept in `refs/original/…` as a safety net.

Filters for messages and authors:

```console
$ git filter-branch -f --msg-filter 'sed s/app/application/' -- --all 2>&1 | tail -1
Ref 'refs/heads/main' was rewritten
$ git log --format=%s
update application
add config
add application
$ git filter-branch -f --env-filter 'GIT_AUTHOR_EMAIL=new@example.com; GIT_COMMITTER_EMAIL=new@example.com' -- --all 2>&1 | tail -1
Ref 'refs/heads/main' was rewritten
$ git log --format='%an <%ae>'
Ann <new@example.com>
Ann <new@example.com>
Ann <new@example.com>
```

> Git itself warns that `filter-branch` is slow and dangerous and recommends `git filter-repo`. See the advanced material for details.

## Fixing the author in a few commits

For a small series `rebase` is simpler:

```console
$ git log --format='%s %ae'
c3 wrong@example.com
c2 wrong@example.com
c1 wrong@example.com
$ git rebase -q --root --exec 'git commit --amend --no-edit --reset-author -q'
$ git log --format='%s %ae'
c3 ann@example.com
c2 ann@example.com
c1 ann@example.com
```

`--root` rewrites the first commit too, `--exec` runs a command after each commit, `--reset-author` takes the author from the current configuration.

## Annotate instead of rewrite

If you only need to attach a comment, the hash can stay:

```console
$ git notes add -m "reviewed" HEAD                   # a note is stored outside the commit: its hash is unchanged
$ git log -1 --format='%h %N'
2f698a6 reviewed
```

Notes live in `refs/notes/commits`, not in the commit itself. They are not sent automatically (the reference must be pushed separately).

## Beginner mistakes

- ❌ Rewriting a shared branch and pushing with `--force` → ✅ agree with the team and use `--force-with-lease`.
- ❌ Thinking a secret is gone after `filter-branch` → ✅ it stays in `refs/original`, the reflog and the objects (see the advanced material).
- ❌ Running `filter-branch` in the only copy of a repository → ✅ make a clone or backup first.

## Related materials

- [Advanced](advanced.en.md)
- [06 · Rebase](../06-rebase/basics.en.md)

## Sources

- [git-filter-branch](https://git-scm.com/docs/git-filter-branch)
- [git-rebase](https://git-scm.com/docs/git-rebase)
- [git-notes](https://git-scm.com/docs/git-notes)
- [Pro Git: Rewriting History](https://git-scm.com/book/en/v2/Git-Tools-Rewriting-History)
