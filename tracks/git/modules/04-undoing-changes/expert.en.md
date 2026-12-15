---
title: "Undoing changes: expert"
lang: en
track: git
kind: module
doc: expert
slug: 04-undoing-changes
part: 1
tags: [git, restore, reset, revert, clean, undo, reflog]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Undoing changes: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Git's three "trees" are `HEAD` (the last commit), the index and the working tree. Every undo command rewrites some of them:

| Command | HEAD (branch) | Index | Working tree |
|---|---|---|---|
| `reset --soft` | yes | no | no |
| `reset [--mixed]` | yes | yes | no |
| `reset --hard` | yes | yes | yes |
| `restore --staged` | no | yes | no |
| `restore` (`--worktree`) | no | no | yes |
| `restore -SW` | no | yes | yes |
| `revert` | new commit | yes | yes |

`reset` moves a reference: commits stay in the object database until garbage collection (`git gc`) removes them; while a reflog entry points at them they count as reachable. `revert` runs a three-way merge: the base is the reverted commit, "theirs" is its parent, "ours" is `HEAD`; that is why a revert can conflict.

## Reference

### restore

| Option | Effect |
|---|---|
| `--staged` (`-S`) | restore the index (from `HEAD` or `--source`) |
| `--worktree` (`-W`) | restore the working tree; the default when `--staged` is absent |
| `--source=<tree-ish>` | where the contents come from; without it, the index (for `-W`) or `HEAD` (for `-S`) |
| `-p`, `--patch` | choose hunks interactively |
| `--ours`, `--theirs` | pick a side during a conflict |

### reset

| Mode | Notes |
|---|---|
| `--soft`, `--mixed`, `--hard` | see the table above |
| `--keep` | like `--hard`, but aborts if a file with your local edits would be overwritten |
| `--merge` | resets the index and files that differ between the commit and `HEAD`; keeps edits not touched by the index |
| `reset <commit> -- path` | only the index at that path; the branch does not move |

### revert

| Option | Effect |
|---|---|
| `-m n`, `--mainline n` | parent number when reverting a merge |
| `-n`, `--no-commit` | do not create a commit |
| `--no-edit` | do not open the editor |
| `-s`, `--signoff` | add `Signed-off-by` |
| `--continue`, `--skip`, `--abort`, `--quit` | control a stopped revert |

### clean

| Option | Effect |
|---|---|
| `-n` | show what would be removed |
| `-f` | allow removal (required by default because of `clean.requireForce`) |
| `-d` | include directories |
| `-x` | include ignored files |
| `-X` | only ignored files |
| `-e pattern` | exclude |
| `-i` | interactive mode |

## Gotchas

### restore --staged in an empty repository

```console
$ git init -q e && cd e && echo x > x && git add x
$ git restore --staged x            # there is no commit yet to restore from
fatal: could not resolve 'HEAD'
$ git rm --cached x                 # this works
$ git status -s
?? x
```

No commit means no source to restore the index from. Use `git rm --cached`.

### reset --hard does not touch untracked files

`reset --hard` rolls back tracked files, but a new file never added to the index stays. To clean that too you need `git clean`.

### Reverting a merge and merging again

```console
$ git revert -m 1 HEAD --no-edit
[main 2825f1c] Revert "Merge branch 'feature'"
$ git merge feature                 # bring the branch back
Already up to date.
$ ls
base.txt
m.txt
$ git revert HEAD --no-edit         # revert the revert instead
[main 68c6f15] Reapply "Merge branch 'feature'"
$ ls
base.txt
f.txt
m.txt
```

`revert` does not "remove" the merge commit: it stays an ancestor, so `git merge` sees the branch as already merged.

### The "lost" index

```console
$ echo precious > a.txt; git add a.txt
$ git reset --hard
HEAD is now at b3fe701 One
$ cat a.txt
base
$ git fsck --lost-found
dangling blob fbbdf22a3483e250b1a1ffe75e0dab4e58d7af3c
$ git show fbbdf22
precious
```

The contents of a file added to the index live on as a dangling blob, but garbage collection deletes it after the retention period (`gc.pruneExpire`, two weeks by default).

### reset after publishing

If you did `reset` and `push --force-with-lease` on a shared branch, colleagues get a divergence and may bring the old commits back. For shared branches use `revert` only.

## Trade-offs and alternatives

| Approach | Plus | Minus |
|---|---|---|
| `reset` + force push | clean history | breaks other people's copies |
| `revert` | safe for shared branches | noise in history |
| `commit --amend` | quick for the last commit | the same rewriting effect |
| `stash` | temporary protection for edits | easy to forget |

## Interview questions

**1. How does reset differ from revert?**

<details><summary>Answer</summary>

`reset` moves the branch back and rewrites history; `revert` adds a commit with the opposite change and keeps history. Published work is undone with `revert`.

</details>

**2. How do `--soft`, `--mixed` and `--hard` differ?**

<details><summary>Answer</summary>

`--soft` moves only the branch; `--mixed` also resets the index; `--hard` also resets the working tree (edits are lost).

</details>

**3. How do you remove a file from the index and keep the edits?**

<details><summary>Answer</summary>

`git restore --staged file` (or `git reset file`).

</details>

**4. How do you recover from an accidental `reset --hard`?**

<details><summary>Answer</summary>

Committed work: through `git reflog` and `git reset --hard HEAD@{n}` (or `ORIG_HEAD`). Edits that were neither saved nor added to the index cannot be recovered.

</details>

**5. What does `git revert -m 1` do?**

<details><summary>Answer</summary>

It reverts a merge commit, treating the first parent as the mainline, that is the branch that was merged into.

</details>

**6. Why can't you just merge the branch again after reverting its merge?**

<details><summary>Answer</summary>

The merge commit stays in history, and Git considers the branch's changes accounted for. You need to revert the revert commit itself.

</details>

**7. Why is `git restore .` dangerous?**

<details><summary>Answer</summary>

It overwrites all uncommitted edits in tracked files; they cannot be recovered.

</details>

**8. How do you use `git clean` safely?**

<details><summary>Answer</summary>

`-n` first (dry run), then `-f`; `-d` for directories, and `-x` for ignored files only when you mean it.

</details>

**9. Gotcha: `git restore --staged x` fails in a new repository. Why?**

<details><summary>Answer</summary>

There is no `HEAD` to restore the index from. Use `git rm --cached x`.

</details>

**10. How do you undo the last three commits with one commit?**

<details><summary>Answer</summary>

`git revert -n HEAD~3..HEAD`, then a single `git commit`.

</details>

**11. What is ORIG_HEAD?**

<details><summary>Answer</summary>

A reference where `reset`, `merge`, `rebase` and some other commands save the previous `HEAD` so you can go back.

</details>

**12. How does `reset --keep` differ from `--hard`?**

<details><summary>Answer</summary>

`--keep` does not overwrite files with local edits: if such a file would have to be overwritten, the command aborts.

</details>

## Cheat sheet

```bash
git restore --staged file        # out of the index
git restore file                 # discard edits
git reset --soft HEAD~1          # undo a commit, keep the edits staged
git reset --hard ORIG_HEAD       # return after a failed command
git revert -n HEAD~3..HEAD       # undo a range with one commit
git revert -m 1 <merge>          # undo a merge
git clean -nd                    # see what would disappear
```

## Related materials

- [Quiz](quiz.en.md)
- [02 · Branching and merging](../02-branching-and-merging/expert.en.md)

## Sources

- [git-restore](https://git-scm.com/docs/git-restore)
- [git-reset](https://git-scm.com/docs/git-reset)
- [git-clean](https://git-scm.com/docs/git-clean)
- [git-gc: gc.pruneExpire](https://git-scm.com/docs/git-gc)
