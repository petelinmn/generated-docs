---
title: "Rewriting history: expert"
lang: en
track: git
kind: module
doc: expert
slug: 12-rewriting-history
part: 3
tags: [git, filter-branch, filter-repo, force-with-lease, history-rewriting, secrets, range-diff]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Rewriting history: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

`filter-branch` walks the commits in topological order from oldest to newest, applies the filters to each and creates a new commit with new parents (the "old → new" map lives in a temporary `.git-rewrite` directory). After the walk the references in the set are moved to the new commits and the old values are recorded in `refs/original/`. The cost is one shell process per commit.

`filter-repo` reads history as a stream through `git fast-export`, changes the stream and writes it into `git fast-import`, so it does not spawn a process per commit.

## Reference

### filter-branch filters

| Filter | What it does | Speed |
|---|---|---|
| `--env-filter` | changes author and committer variables | fast |
| `--msg-filter` | passes the message through a command | medium |
| `--tree-filter` | checks the tree out, runs a command, records the changes | slow |
| `--index-filter` | changes the index, the tree is not checked out | fast |
| `--parent-filter` | changes the list of parents | fast |
| `--commit-filter` | replaces `git commit-tree` | medium |
| `--subdirectory-filter` | keeps one directory | fast |
| `--tag-name-filter` | renames tags | medium |

### Publishing and cleanup

| Command | Effect |
|---|---|
| `push --force` | overwrites the branch unconditionally |
| `push --force-with-lease` | only if the server's branch has not changed since your last `fetch` |
| `push --force-with-lease=ref:hash` | only if the branch equals the hash |
| `push --force-if-includes` | additionally checks that you integrated the remote commit |
| `reflog expire --expire=now --all` | forget reflog entries |
| `gc --prune=now` | delete unreachable objects immediately |
| `range-diff A...B` | compare two versions of a series |
| `replace` | substitute an object locally, without rewriting |
| `notes add` | an annotation without changing the hash |

## Gotchas

### An old secret stays reachable

```console
$ git cat-file -t $SECRET_BLOB             # after filter-branch the blob is still in the repository
blob
$ git update-ref -d refs/original/refs/heads/main    # remove filter-branch's backup
$ git reflog expire --expire=now --all               # forget the reflog
$ git gc -q --prune=now                              # delete unreachable objects
$ git cat-file -t $SECRET_BLOB
fatal: git cat-file: could not get object info
```

Until `refs/original`, the reflog and garbage collection are cleaned, the blob is reachable by hash. On the server access may remain through already opened pull requests and caches.

### `--force-with-lease` after `fetch`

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

A background `fetch` (in an IDE, for example) updates the tracking branch and the "lease" stops protecting. An explicit hash in `--force-with-lease=branch:hash` or `--force-if-includes` closes this.

### Rewritten commits create duplicates for colleagues

If a colleague ran `pull` and their local branch held the old commits, the merge brings back both old and new. The fix: `git rebase --onto` or `reset --hard origin/branch` after saving their work.

### Notes stay attached to old hashes

Notes (`refs/notes`) stay attached to the **old** hashes on rewriting unless copying is configured (`notes.rewriteRef`). The metadata is "lost" silently.

### `--reset-author` changes more than the name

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

According to the documentation `--reset-author` takes the author from the current configuration and updates the author date. In these runs the dates are pinned by environment variables, so the change is not visible here. To keep the dates, do not use `--reset-author`.

## Trade-offs and alternatives

| Approach | Plus | Minus |
|---|---|---|
| `revert` | safe for shared history | the secret stays |
| `rebase` | simple for small series | slow for many commits |
| `filter-branch` | built in | slow, easy to get wrong |
| `filter-repo` | fast, safe defaults | separate installation |
| BFG Repo-Cleaner | simple for removing files and strings | a separate tool (Java), less flexible |
| A new repository without history | guaranteed clean | history is lost |

## Interview questions

**1. Why does rewriting change descendants' hashes?**

<details><summary>Answer</summary>

A commit's hash is computed from its content, including its parents' hashes. Changing an ancestor changes all descendants in a cascade.

</details>

**2. Why is `--force-with-lease` better than `--force`?**

<details><summary>Answer</summary>

It is rejected if the server's branch changed since your last `fetch`, and it does not overwrite other people's commits.

</details>

**3. When does `--force-with-lease` not protect?**

<details><summary>Answer</summary>

After a `fetch` that pulled someone else's commit that you did not look at: your "expected" reference is already updated. An explicit hash or `--force-if-includes` helps.

</details>

**4. How do you remove a file from all history?**

<details><summary>Answer</summary>

`git filter-repo --invert-paths --path file` (or `filter-branch --index-filter 'git rm --cached --ignore-unmatch file'`), then a forced push.

</details>

**5. Is rewriting history enough after a password leak?**

<details><summary>Answer</summary>

No. The password must be revoked: it could have been copied, and caches and forks remain.

</details>

**6. What must you do after `filter-branch` for the objects to disappear from `.git`?**

<details><summary>Answer</summary>

Delete `refs/original`, run `reflog expire --expire=now --all` and `gc --prune=now`.

</details>

**7. How is `--index-filter` better than `--tree-filter`?**

<details><summary>Answer</summary>

It does not check the tree out to disk and works with the index only, so it is orders of magnitude faster.

</details>

**8. What does `range-diff` do?**

<details><summary>Answer</summary>

It matches the commits of two versions of a series and shows how each changed, including messages and patches.

</details>

**9. Why does Git recommend `filter-repo` over `filter-branch`?**

<details><summary>Answer</summary>

`filter-branch` is slow (a process per commit), has non-obvious pitfalls and can corrupt history; `filter-repo` is faster and safer by default.

</details>

**10. How do you add a comment to a commit without changing its hash?**

<details><summary>Answer</summary>

`git notes add`. The note is stored separately in `refs/notes/commits`.

</details>

**11. Gotcha: after your force push a colleague runs `git pull`. What happens?**

<details><summary>Answer</summary>

A merge of the old and new versions: the branch gets duplicate commits and possibly the deleted content returns. The right way is `fetch` and `rebase --onto` or `reset`.

</details>

**12. What is `git replace`?**

<details><summary>Answer</summary>

A local substitution of one object for another on reading, without rewriting history; not pushed by default.

</details>

## Cheat sheet

```bash
git filter-branch --index-filter 'git rm --cached --ignore-unmatch -q FILE' -- --all
git update-ref -d refs/original/refs/heads/main
git reflog expire --expire=now --all && git gc --prune=now
git push --force-with-lease=main:<hash> origin main
git range-diff old...HEAD
git rebase -q --root --exec 'git commit --amend --no-edit --reset-author -q'
git notes add -m "text" HEAD
```

## Related materials

- [Quiz](quiz.en.md)
- [06 · Rebase](../06-rebase/expert.en.md)

## Sources

- [git-filter-branch](https://git-scm.com/docs/git-filter-branch)
- [git-push](https://git-scm.com/docs/git-push)
- [git-notes](https://git-scm.com/docs/git-notes)
- [git-replace](https://git-scm.com/docs/git-replace)
