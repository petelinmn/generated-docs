---
title: "Undoing changes: basics"
lang: en
track: git
kind: module
doc: basics
slug: 04-undoing-changes
part: 1
tags: [git, restore, reset, revert, clean, undo, reflog]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Undoing changes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

## What this module is about

Mistakes are inevitable: the wrong file in the index, a bad commit, junk in the folder. From [module 01](../01-basics/basics.en.md) the three areas and `git restore` are known; from [module 03](../03-remotes/basics.en.md) that published history must not be rewritten. By the end of the module the reader can:

- determine where a change lives and choose the command;
- bring back a file (`restore`), move a branch (`reset`) and undo a commit without rewriting history (`revert`);
- safely remove untracked files (`clean -n`);
- tell commands after which data can be recovered from irreversible ones.

## The model: three places and three ways back

A change can be in three places: the working tree, the index or the commit history. The command depends on where you return from and to. **`restore`** works with files: it copies a version from the index or a commit into the working tree (or removes it from the index). **`reset`** moves the **branch pointer** back and depending on the mode touches the index and the working tree too. **`revert`** moves nothing back: it adds a **new commit** with the opposite change so history is kept. An analogy: an eraser, a time machine and a "correction" on top.

```mermaid
flowchart LR
  W["working tree"] <-->|"restore / add"| I["index"]
  I <-->|"commit / reset"| H["HEAD (branch)"]
  H -->|"revert: new commit on top"| H
```

## Where a change lives

An edit can be in three places: the working tree, the index, the history. The command depends on where you are returning from and to.

```mermaid
flowchart LR
    W[Working tree] -- git add --> I[Index]
    I -- git commit --> H[Commit HEAD]
    I -- "restore --staged" --> W
    H -- "restore" --> W
    H -- "reset --soft" --> I
```

## restore: bring a file back

```console
$ git status -s
M  a.txt
 M b.txt
$ git restore --staged a.txt        # unstage: the file stays modified
$ git status -s
 M a.txt
 M b.txt
$ git restore a.txt                 # discard the edit: back to the index version
$ git status -s
 M b.txt
$ git restore --source=HEAD~1 a.txt # take the file from an older commit
$ cat a.txt
a
$ git status -s
 M a.txt
 M b.txt
```

- `git restore file` takes the contents from the index and **overwrites** the edit in the working tree.
- `git restore --staged file` removes the file from the index; the edit stays in the working tree.
- `--source=commit` takes the contents from any commit or branch.

These are new commands in place of the overloaded `checkout -- file` and `reset file`; the old ones still work, but `restore` is clearer.

## reset: move the branch

```console
$ git log --oneline
570d4b4 Three
c3b8f84 Two
57fe232 One
$ git reset --soft HEAD~1           # only the branch moves
$ git status -s
M  a.txt
 M b.txt
$ git reset HEAD~1                  # mixed (default): the branch and the index move
$ git status -s
 M a.txt
 M b.txt
$ git reset --hard HEAD~1           # everything moves; edits are gone
HEAD is now at c3b8f84 Two
```

| Mode | Branch | Index | Working tree |
|---|---|---|---|
| `--soft` | moves | unchanged | unchanged |
| `--mixed` (default) | moves | reset | unchanged |
| `--hard` | moves | reset | reset |

`--hard` is the only mode that destroys uncommitted edits.

## revert: undo without erasing history

```console
$ git revert HEAD --no-edit
[main eeab6d9] Revert "Three"
 Date: Mon Dec 14 10:05:00 2026 +0000
 1 file changed, 1 deletion(-)
$ git log --oneline
eeab6d9 Revert "Three"
912b11d Three
c3b8f84 Two
57fe232 One
```

`revert` creates a new commit with the opposite change. The old commit stays in history, so the command is safe for branches other people use.

## clean: remove untracked files

```console
$ git clean -n                      # dry run: only untracked files
Would remove junk.txt
$ git clean -nd                     # directories too
Would remove junk.txt
Would remove tmpdir/
$ git clean -ndx                    # ignored files too
Would remove junk.txt
Would remove tmpdir/
Would remove x.log
$ git clean -fd                     # do it: x.log is ignored and survives
Removing junk.txt
Removing tmpdir/
```

By default `clean` refuses to run without `-f`, so look at `-n` first. Ignored files are removed only with `-x`.

## What to choose

| You need | Command |
|---|---|
| Bring back one file | `restore` |
| Drop the last local commit, keep the edits | `reset --soft HEAD~1` |
| Drop the last local commit and the edits | `reset --hard HEAD~1` |
| Undo a published commit | `revert` |

## A scenario: undo a commit from the middle of history

The promo is over and the price must be restored without touching later commits. `reset` does not fit here: it would drop everything after as well. `revert` creates a new commit with the opposite change and works for any commit.

```bash
git init -q shop && cd shop
printf 'price=100\n' > price.cfg
printf 'title=Shop\n' > site.cfg
git add . && git commit -qm "Initial"
printf 'price=80\n' > price.cfg && git commit -qam "Cut price to 80 (promo)"
printf 'title=Online Shop\n' > site.cfg && git commit -qam "Rename the site"
echo 'footer=2026' >> site.cfg && git commit -qam "Add footer"
git log --oneline
echo "--- the promo is over: undo the middle commit, keep the later ones"
git revert --no-edit HEAD~2 | head -1
cat price.cfg site.cfg
git log --oneline
echo "--- forgot a file in the last commit: amend (only before the push)"
echo 'ok' > checklist.txt
git add checklist.txt
git commit -q --amend --no-edit
git show --stat --oneline HEAD | head -4
echo "--- reset --hard cannot be undone for edits, but commits live in the reflog"
git reset -q --hard HEAD~2
git log --oneline
git reflog | head -3
```

```text
738db92 Add footer
97abad0 Rename the site
e7678bb Cut price to 80 (promo)
c700ae2 Initial
--- the promo is over: undo the middle commit, keep the later ones
[main 108b934] Revert "Cut price to 80 (promo)"
price=100
title=Online Shop
footer=2026
108b934 Revert "Cut price to 80 (promo)"
738db92 Add footer
97abad0 Rename the site
e7678bb Cut price to 80 (promo)
c700ae2 Initial
--- forgot a file in the last commit: amend (only before the push)
7400f43 Revert "Cut price to 80 (promo)"
 checklist.txt | 1 +
 price.cfg     | 2 +-
 2 files changed, 2 insertions(+), 1 deletion(-)
--- reset --hard cannot be undone for edits, but commits live in the reflog
97abad0 Rename the site
e7678bb Cut price to 80 (promo)
c700ae2 Initial
97abad0 HEAD@{0}: reset: moving to HEAD~2
7400f43 HEAD@{1}: commit (amend): Revert "Cut price to 80 (promo)"
108b934 HEAD@{2}: revert: Revert "Cut price to 80 (promo)"
```

### Walkthrough

- `git revert HEAD~2` undoes the price change: `price.cfg` is `price=100` again while the rename and the footer in `site.cfg` stay in place. A new commit `Revert "Cut price to 80 (promo)"` appeared in history and the old ones remained.
- `git commit --amend --no-edit` adds a forgotten file to the last commit without changing the message; the commit hash changes so this must not be done after `push` (see [module 03](../03-remotes/basics.en.md)).
- `git reset --hard HEAD~2` rolls the branch and the working tree back two commits. The commits themselves stay in `git reflog` so they can be brought back ([module 09](../09-recovery-and-bisect/basics.en.md)); but unsaved edits in files are destroyed by `--hard` for good.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| bring back one file | `git restore file` | `reset --hard` (loses everything) |
| remove a file from the index | `git restore --staged file` | `git rm` |
| the last local commit is bad | `reset --soft HEAD~1` or `commit --amend` | `revert` (an extra commit) |
| the commit is already published | `git revert` | `reset` + `push --force` |
| remove junk from the folder | `git clean -n`, then `-fd` | `rm -rf` blindly |

Comparison with analogues: These commands cover what other systems call "rollback" and "revision undo". In SVN `revert` means "discard local edits" (the analogue of `git restore`) and undoing a commit is a reverse merge; in Git `revert` is precisely a new reverse commit. For history that others already see only `revert` is safe; `reset` suits local work. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. How does `git reset --soft HEAD~1` differ from `git reset --hard HEAD~1` in the fate of edits?
2. What happens with `git revert HEAD~2` if later commits touched the same lines?
3. Why should `git clean -fd` be run only after `git clean -n`?

<details>
<summary>Answers</summary>

1. `--soft` moves only the branch: the changes of the last commit stay in the index; `--hard` moves the branch, the index and the working tree and the edits vanish.
2. Git tries to apply the reverse change to the current files and on overlapping lines stops at a conflict; it is solved like a merge conflict and then `git revert --continue`.
3. `clean` removes untracked files for good (they are not in history); `-n` shows the list so you can check that the needed one is not among them.

</details>

## Beginner mistakes

- ❌ `git reset --hard` "to fix everything" → ✅ run `git status` and `git stash` first: `--hard` destroys edits with no way back.
- ❌ `reset` on a branch colleagues already pulled → ✅ use `revert`.
- ❌ `git clean -fd` without `-n` → ✅ look at what will be removed first.

## Summary

- First determine where the change is: the working tree, the index or history.
- `restore` brings back files, `reset` moves the branch (`--soft`/`--mixed`/`--hard`) and `revert` creates a reverse commit.
- `revert` is safe for published history; `reset` and `amend` only for local history.
- `reset --hard` and `clean -f` are irreversible for unsaved and untracked data; before them `git status`, `git clean -n`.
- Committed work can be found in `git reflog` even if the branch has moved.

**Next:** how to find the needed commits and compare versions — `log`, `diff`, `show` — in [module 05](../05-exploring-history/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [01 · Git basics](../01-basics/basics.en.md)

## Sources

- [Pro Git: Undoing Things](https://git-scm.com/book/en/v2/Git-Basics-Undoing-Things)
- [git-restore](https://git-scm.com/docs/git-restore)
- [git-reset](https://git-scm.com/docs/git-reset)
- [git-revert](https://git-scm.com/docs/git-revert)
- [git-clean](https://git-scm.com/docs/git-clean)
