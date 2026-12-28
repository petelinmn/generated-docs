---
title: "Rewriting history: advanced"
lang: en
track: git
kind: module
doc: advanced
slug: 12-rewriting-history
part: 3
tags: [git, filter-branch, filter-repo, force-with-lease, history-rewriting, secrets, range-diff]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Rewriting history: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

## Remove a secret completely

After `filter-branch` the file is gone from the branch but the `blob` remains in the repository. To delete it physically, remove every reference to it: the backup, the reflog, then collect the garbage:

```console
$ git cat-file -t $SECRET_BLOB             # after filter-branch the blob is still in the repository
blob
$ git update-ref -d refs/original/refs/heads/main    # remove filter-branch's backup
$ git reflog expire --expire=now --all               # forget the reflog
$ git gc -q --prune=now                              # delete unreachable objects
$ git cat-file -t $SECRET_BLOB
fatal: git cat-file: could not get object info
```

The order: rewrite → delete `refs/original` → clear the reflog → `gc --prune=now`. This applies to **your** copy. On the server and with colleagues the old history stays until they replace it.

> ❗ If the secret was published, treat it as compromised: **revoke it first** (change the password or key) and clean the history as hygiene. Caches, forks and pull requests are not cleaned by rewriting.

## Publish rewritten history

After rewriting an ordinary `push` is rejected (the history diverged). `--force` overwrites everything on the server, including other people's commits. `--force-with-lease` overwrites the branch only if the server has what you last saw:

```console
$ git commit -q --amend -m "one (amended)"           # in w1; meanwhile a colleague pushed "two"
$ git push --force-with-lease origin main
To /tmp/origin.git
 ! [rejected]        main -> main (stale info)
error: failed to push some refs to '/tmp/origin.git'
$ git fetch -q                                       # this updates our idea of the remote...
$ git push --force-with-lease origin main            # ...so the lease no longer protects
To /tmp/origin.git
 + b814730...3150869 main -> main (forced update)
```

The gotcha: `git fetch` updates your view of the server, and after it the "lease" no longer protects: the colleague's commit `two (w2)` is lost although you never looked at it. The protected form is to state the expected value explicitly: `--force-with-lease=main:<hash>`.

Colleagues then run `git fetch` and `git rebase --onto origin/main <old-base>` or clone again.

## Compare versions of a series

```console
$ git branch old                                     # remember the version before the rewrite
$ git rebase -q --root --exec 'git commit --amend -q -m "r$(git log -1 --format=%s)"'
$ git range-diff --no-color old...HEAD | head -9
1:  973f448 ! 1:  646fdb6 c1
    @@ Metadata
     Author: Ann <ann@example.com>

      ## Commit message ##
    -    c1
    +    rc1

      ## f1 (new) ##
     @@
```

`range-diff` matches commits of the old and new versions and shows the differences between them (`!` changed, `=` unchanged). It is needed after a rebase or rewrite to be sure you changed exactly what you meant to.

## git filter-repo

`git filter-repo` is a separate tool (a Python script) that Git recommends instead of `filter-branch`: it is faster and safer. It is not part of Git and must be installed separately.

> ⚠️ Verify: the commands below were not run in this lab (installing a script from the network was not done); check them against the `git-filter-repo` documentation.

```bash
git filter-repo --invert-paths --path secret.env   # remove a file from all history
git filter-repo --subdirectory-filter src          # keep only src/, make it the root
git filter-repo --replace-text expressions.txt     # replace strings in all file contents
git filter-repo --mailmap mailmap.txt              # rewrite authors
```

Features: it requires a "fresh" clone (otherwise it refuses; `--force` skips the check), removes `origin` to prevent accidental pushes, and cleans the reflog at once.

## Best practices

- Work in a fresh clone; keep the original as a reserve.
- Tell the team in advance and pick a moment when branches are frozen.
- Do not rewrite tags and releases that others rely on.
- After rewriting check the result with `range-diff` and `git log --stat`.
- Add a secret scanner (see [10 · Hooks](../10-hooks-and-attributes/basics.en.md)) so it does not happen again.

## Related materials

- [Expert](expert.en.md)
- [03 · Remotes](../03-remotes/advanced.en.md)

## Sources

- [git-push: --force-with-lease](https://git-scm.com/docs/git-push#Documentation/git-push.txt---force-with-leaseltrefnamegtltexpectgt)
- [git-range-diff](https://git-scm.com/docs/git-range-diff)
- [git-reflog](https://git-scm.com/docs/git-reflog)
- [git-gc](https://git-scm.com/docs/git-gc)
- [git-filter-repo (README)](https://github.com/newren/git-filter-repo)
