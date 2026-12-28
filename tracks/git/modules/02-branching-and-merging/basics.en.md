---
title: "Branching and merging: basics"
lang: en
track: git
kind: module
doc: basics
slug: 02-branching-and-merging
part: 1
tags: [git, branching, merge, merge-conflict, fast-forward]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Branching and merging: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/examples/)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Code:** [`examples/01-fast-forward.sh`](code/examples/01-fast-forward.sh), [`examples/02-merge-commit.sh`](code/examples/02-merge-commit.sh). The scripts create everything in a temporary folder and clean up after themselves, so paths may differ from the ones in the text; the behavior and output are the same.

## What this module is about

In [module 01](../01-basics/basics.en.md) history was a single line of commits. Real work is parallel: a feature, a bug fix and an experiment go on at the same time. Branches let them be kept apart and merged later. By the end of the module the reader can:

- create branches, switch between them and delete them;
- explain that a branch is a pointer to a commit;
- tell a fast-forward from a merge commit;
- resolve a simple merge conflict.

## The model: a bookmark in a book

A **branch** is not a copy of files but a "bookmark": a file with the hash of one commit. A new commit moves the bookmark of the current branch forward. `HEAD` is a pointer to the current branch, that is "where you are now". That is why creating branches is cheap: it is a record of a few bytes and not a copy of the project. A **merge** joins two lines of history. If one line simply continues the other the bookmark moves (**fast-forward**). If both moved ahead Git joins them with a **merge commit** with two parents.

```mermaid
flowchart LR
  A["base"] --> B["main: tax 15"]
  A --> C["feature: tax 12"]
  B --> M["merge commit"]
  C --> M
```

## What a branch is

```mermaid
flowchart LR
    A[25ecb04] --> B[907322b]
    M((main)) -.-> B
    H((HEAD)) -.-> M
```

A branch is a file with a commit hash. A new commit moves the current branch to it.

| Command | Effect |
|---|---|
| `git branch` | list branches, `*` marks the current one |
| `git switch name` | move to it |
| `git switch -c name` | create and move |
| `git merge name` | merge a branch into the current one |
| `git branch -d name` | delete a merged branch |

`git checkout` does the same and much more; `switch` and `restore` split those jobs.

## Branch and merge

```console
$ git switch -c feature
Switched to a new branch 'feature'
$ echo 'login' > login.txt; git add .; git commit -qm "Add login"
$ git switch main
Switched to branch 'main'
$ ls
app.cfg
$ git merge feature
Updating 25ecb04..907322b
Fast-forward
 login.txt | 1 +
 1 file changed, 1 insertion(+)
 create mode 100644 login.txt
$ git branch -d feature
Deleted branch feature (was 907322b).
```

After switching to `main` there is no `login.txt`: the working tree matches the branch. The merge did a **fast-forward** — `main` had no commits of its own, so the pointer simply moved.

## A scenario: two branches changed the same line

A fast-forward is possible only if `main` has no commits of its own. If both branches advanced Git creates a merge commit; and if they changed the same lines the merge stops at a conflict and a person decides.

```bash
git init -q shop && cd shop
printf 'currency=USD\ntax=10\n' > app.cfg
git add . && git commit -qm "Initial config"
git switch -qc feature
sed -i 's/tax=10/tax=12/' app.cfg
git commit -qam "Raise tax to 12"
git switch -q main
sed -i 's/tax=10/tax=15/' app.cfg
git commit -qam "Raise tax to 15"
echo "--- diverged: a merge is needed"
git log --oneline --graph --all
echo "--- merge"
git merge feature
echo "--- status during a conflict"
git status --short
cat app.cfg
echo "--- resolve: choose a value, mark as resolved, finish"
printf 'currency=USD\ntax=15\n' > app.cfg
git add app.cfg
git commit -qm "Merge feature: keep tax 15"
git log --oneline --graph
git branch -d feature
```

```text
--- diverged: a merge is needed
* 42ce94c Raise tax to 15
| * ca7af16 Raise tax to 12
|/  
* 04e040a Initial config
--- merge
Auto-merging app.cfg
CONFLICT (content): Merge conflict in app.cfg
Automatic merge failed; fix conflicts and then commit the result.
--- status during a conflict
UU app.cfg
currency=USD
<<<<<<< HEAD
tax=15
=======
tax=12
>>>>>>> feature
--- resolve: choose a value, mark as resolved, finish
*   06aa7a2 Merge feature: keep tax 15
|\  
| * ca7af16 Raise tax to 12
* | 42ce94c Raise tax to 15
|/  
* 04e040a Initial config
Deleted branch feature (was ca7af16).
```

### Walkthrough

- `git log --graph --all` shows the divergence: two commits growing from a common parent. A simple pointer move is impossible: a new commit with two parents is needed.
- `git merge feature` reports `CONFLICT (content)`: both branches changed the line `tax`. The merge is stopped, the status marks the file `UU` (changed by both sides) and the file contains the markers `<<<<<<<` (our version), `=======`, `>>>>>>>` (their version).
- A conflict is resolved by editing: keep the needed lines, remove the markers, then `git add` (marks the file as resolved) and `git commit`. The merge can be aborted with `git merge --abort`.
- The final graph shows a merge commit with two parents; the branch `feature` can be deleted afterwards: all its commits are reachable from `main`.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a new feature or fix that must not disturb `main` | a branch per task | working directly in `main` |
| a branch only continues `main` | a fast-forward merge | an extra merge commit |
| both branches changed | merge (a merge commit) | copying files by hand |
| a linear history is wanted | rebase ([module 06](../06-rebase/basics.en.md)) | merge if history does not matter |
| an already merged branch | `git branch -d` | piling up dead branches |

Comparison with analogues: In centralized systems (SVN) a branch is a copy of a directory on the server and creating one is expensive. In Git a branch is a pointer so branching is used constantly ([module 08](../08-workflows/basics.en.md) on typical workflows). A merge keeps history as it is while rebase rebuilds it linearly; the choice depends on team agreements. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What happens if in the scenario the branch `feature` is removed with `git branch -D feature` before the merge?
2. Why are the files created in `feature` absent from the working tree after `git switch main`?
3. How to cancel a started merge with a conflict?

<details>
<summary>Answers</summary>

1. The commit "Raise tax to 12" stops being reachable by a branch name: it stays in the repository but can be found only by its hash or through `git reflog` ([module 09](../09-recovery-and-bisect/basics.en.md)).
2. The working tree always matches the current branch: Git swaps files at the switch; the commits of `feature` stay in the repository.
3. `git merge --abort` returns the state to before the merge.

</details>

## Beginner mistakes

- ❌ Started working in `main` → ✅ `git switch -c feature`: uncommitted changes move with you.
- ❌ Merged in the wrong direction: `merge` always changes the **current** branch.
- ❌ Dozens of dead branches → delete the merged ones.

## Summary

- A branch is a pointer to a commit; creating one is cheap.
- `git switch -c name` creates a branch and moves to it; `git branch -d` deletes a merged one.
- A merge does a fast-forward if the branch simply continues the current one and otherwise creates a merge commit.
- A conflict arises when the same lines changed: edit the file, `git add`, `git commit`; `git merge --abort` cancels.
- `merge` changes the current branch: check where you are before merging.

**Next:** how to share branches with other people — remote repositories, `push` and `pull` — in [module 03](../03-remotes/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [01 · Git basics](../01-basics/basics.en.md)

## Sources

- [Pro Git: Basic Branching and Merging](https://git-scm.com/book/en/v2/Git-Branching-Basic-Branching-and-Merging)
- [git-switch](https://git-scm.com/docs/git-switch)
