---
title: "Exercises: Rewriting history"
lang: en
track: git
kind: module
doc: exercises
slug: 12-rewriting-history
part: 3
tags: [git, filter-branch, filter-repo, force-with-lease, history-rewriting, secrets, range-diff]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Exercises: Rewriting history

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

## 1. 🟢 Remove a file from history

**Task:** in a repository with three commits the file `secret.env` was added in the second. Remove it from all commits.

**Expected result:** `git ls-tree -r HEAD --name-only` shows only `app.txt`; the first commit's hash did not change.

<details><summary>Hint</summary>

`filter-branch --index-filter 'git rm --cached --ignore-unmatch ...'`.

</details>

<details><summary>Solution</summary>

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

</details>

## 2. 🟡 Erase the traces

**Task:** after exercise 1 make sure the file's blob can no longer be read.

**Expected result:** `git cat-file -t` for the blob's hash reports an error.

<details><summary>Hint</summary>

Three steps: backup, reflog, gc.

</details>

<details><summary>Solution</summary>

```console
$ git cat-file -t $SECRET_BLOB             # after filter-branch the blob is still in the repository
blob
$ git update-ref -d refs/original/refs/heads/main    # remove filter-branch's backup
$ git reflog expire --expire=now --all               # forget the reflog
$ git gc -q --prune=now                              # delete unreachable objects
$ git cat-file -t $SECRET_BLOB
fatal: git cat-file: could not get object info
```

</details>

## 3. 🟡 Rewrite messages and email

**Task:** replace `app` with `application` in the messages and change the author's e-mail in all commits.

**Expected result:** the messages are changed, all commits have the same new address.

<details><summary>Hint</summary>

`--msg-filter` and `--env-filter`.

</details>

<details><summary>Solution</summary>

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

</details>

## 4. 🔴 Safe publishing

**Task:** reproduce a situation where `--force-with-lease` is rejected, then show how `fetch` removes the protection.

**Expected result:** the first `push` is `stale info`, the second is `forced update`.

<details><summary>Hint</summary>

You need two clones of one bare repository.

</details>

<details><summary>Solution</summary>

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

</details>

## 5. 🔴 Fix the author and compare

**Task:** fix the author in three commits with `rebase --root`, then compare the versions with `range-diff`.

**Expected result:** all commits have the right author; `range-diff` shows the changes.

<details><summary>Hint</summary>

Create a branch `old` before the rebase.

</details>

<details><summary>Solution</summary>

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

</details>
