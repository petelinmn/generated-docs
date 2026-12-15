---
title: "Recovery and bisect: expert"
lang: en
track: git
kind: module
doc: expert
slug: 09-recovery-and-bisect
part: 2
tags: [git, reflog, recovery, bisect, fsck, regression, gc]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Recovery and bisect: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**The reflog** is the files `.git/logs/HEAD` and `.git/logs/refs/heads/<branch>`: for every movement a line "old hash, new hash, author, time, message". It exists **only** in the local repository and is not copied on `clone` or `push`. A bare repository has the reflog disabled by default (`core.logAllRefUpdates`).

**Reachability.** Garbage collection treats as reachable the objects that branches, tags, `stash` **and reflog entries** point at. When a reflog entry expires the commit becomes unreachable and eligible for deletion at `git gc` (after `gc.pruneExpire`).

**Default periods:**

| Setting | Value |
|---|---|
| `gc.reflogExpire` | 90 days (reachable entries) |
| `gc.reflogExpireUnreachable` | 30 days (entries pointing at unreachable commits) |
| `gc.pruneExpire` | 2 weeks (loose unreachable objects) |

`git gc` runs automatically, so in long-lived repositories "nothing is lost" holds only for the length of these periods.

**Bisect** is a binary search over the graph. For a linear history of N commits about `log₂ N` checks are needed; for a branching graph Git picks the commit that splits the set of suspects as evenly as possible. The state lives in `.git/BISECT_*` and in the `refs/bisect/*` references.

## Reference

### reflog

| Command | Effect |
|---|---|
| `git reflog [show] [ref]` | the journal of `HEAD` or a reference |
| `git reflog expire --expire=<time> [--all]` | remove old entries |
| `git reflog delete ref@{n}` | remove an entry |
| `ref@{n}`, `ref@{time}` | the n-th movement; the position at a moment (`HEAD@{yesterday}`) |
| `git log -g` | the reflog in `log` format |

### bisect

| Command | Effect |
|---|---|
| `start [bad [good…]] [-- path]` | begin |
| `good`, `bad`, `skip` (`old`, `new`) | mark a commit |
| `run <command>` | automatically (codes `0`, `1–127`, `125`, `>127`) |
| `log`, `replay <file>` | save and repeat |
| `visualize`, `view` | show the suspects |
| `reset [commit]` | finish |
| `--term-old`, `--term-new`; `terms` | your own terms |
| `--first-parent` | follow the main line |
| `--no-checkout` | do not check out the working tree |

### fsck and gc

| Command | Effect |
|---|---|
| `git fsck [--lost-found] [--unreachable] [--no-reflogs]` | integrity check, finding unreachable objects |
| `git gc [--prune=<time>]` | garbage collection |
| `git prune` | delete unreachable loose objects |
| `git reflog expire --expire=now --all && git gc --prune=now` | delete immediately (irreversible) |

## Gotchas

### The reflog is not on the server

If a colleague deleted a branch on a shared server, their reflog will not help you: look for the commits at someone who did a `fetch` (`origin/branch` in their copy) or in your own reflog if you saw the branch yourself.

### Unreachable objects live for a limited time

```console
$ git reflog expire --expire=now --all    # forget what the reflog remembers
$ git fsck --unreachable | grep commit | cut -c1-30
unreachable commit ce855a89f85
unreachable commit d0a9a8dbf90
unreachable commit dda292b95b6
unreachable commit 6d2a0868a11
$ git gc --prune=now -q                   # and delete the objects
$ git cat-file -t ce855a89f8598e916f3a3d83dd604dae85b2bc21
fatal: git cat-file: could not get object info
```

After `reflog expire --expire=now` and `gc --prune=now` the object is gone for good. Do not do it until you are sure nothing is needed.

### bisect and merge commits

If the "bad" commit is inside a merged branch, `bisect` honestly reaches it through the graph. But if the check depends on several branches, you may need `--first-parent`.

### A test that does not depend on the code

If the script checks external data or is nondeterministic (flaky), `bisect` will point to a random commit. Mark commits that do not build as `skip` and re-check the result.

### A script inside the repository

A tracked script also changes when commits are checked out; for `bisect run` keep it outside the working directory.

## Trade-offs and alternatives

| Approach | Plus | Minus |
|---|---|---|
| `reflog` | brings back almost everything local | a time limit, not on the server |
| A backup branch | reliable and explicit | you must remember it |
| Manual `bisect` | no script | slow for complex checks |
| `bisect run` | automatic, reproducible | needs a deterministic test |
| `git log -S` | finds where a line changed | does not find a behavioral regression |

## Interview questions

**1. What is the reflog and how does it differ from `git log`?**

<details><summary>Answer</summary>

A local journal of `HEAD` and branch movements. `git log` shows the reachable commit history; the reflog shows what happened to the pointers, including discarded commits.

</details>

**2. How do you get a deleted branch back?**

<details><summary>Answer</summary>

Find the hash of its last commit in `git reflog` and run `git branch name <hash>`.

</details>

**3. How do you get work back after `git reset --hard`?**

<details><summary>Answer</summary>

Committed work: `git reset --hard HEAD@{n}` or `ORIG_HEAD`. Uncommitted work that was not staged cannot be recovered.

</details>

**4. How many checks does `bisect` need for 1000 commits?**

<details><summary>Answer</summary>

About ten (`log₂ 1000 ≈ 10`).

</details>

**5. What do the exit codes mean in `bisect run`?**

<details><summary>Answer</summary>

`0` is good, `1–127` except `125` is bad, `125` is skip, above `127` aborts.

</details>

**6. What is a dangling blob?**

<details><summary>Answer</summary>

A file object with no references: for example one added to the index and then reset. Found with `git fsck --lost-found`.

</details>

**7. How long is the reflog kept?**

<details><summary>Answer</summary>

By default 90 days for reachable entries and 30 for entries pointing at unreachable commits; then the objects themselves are deleted at `gc` (`gc.pruneExpire`, 2 weeks).

</details>

**8. Gotcha: `git bisect` pointed at a strange commit although the test is unstable. Why?**

<details><summary>Answer</summary>

A nondeterministic test breaks the assumption of binary search, so the result is random. You need a stable test; mark doubtful commits `skip`.

</details>

**9. How do you undo a rebase that has already finished?**

<details><summary>Answer</summary>

`git reset --hard ORIG_HEAD` right after it, or use the `reflog` and go back to the entry before `rebase (start)`.

</details>

**10. Can you recover a commit deleted on the server?**

<details><summary>Answer</summary>

Not with your own reflog: you have no entries for it. You need someone's copy (`origin/branch` at a colleague's) or a server backup.

</details>

**11. How do you limit bisect to one directory?**

<details><summary>Answer</summary>

`git bisect start -- path`: only commits that change that path are considered.

</details>

**12. How do you permanently delete unreachable objects?**

<details><summary>Answer</summary>

`git reflog expire --expire=now --all`, then `git gc --prune=now`; irreversible.

</details>

## Cheat sheet

```bash
git reflog
git branch name <hash>            # bring back a deleted branch
git reset --hard HEAD@{1}         # return to the position before a command
git reset --hard ORIG_HEAD        # after rebase / merge / reset
git fsck --lost-found             # lost objects
git bisect start HEAD <good>
git bisect run ./test.sh
git bisect reset
```

## Related materials

- [Quiz](quiz.en.md)
- [04 · Undoing changes](../04-undoing-changes/expert.en.md)

## Sources

- [git-gc](https://git-scm.com/docs/git-gc)
- [git-config: gc.reflogExpire](https://git-scm.com/docs/git-config#Documentation/git-config.txt-gcreflogExpire)
- [git-reflog](https://git-scm.com/docs/git-reflog)
- [git-bisect](https://git-scm.com/docs/git-bisect)
