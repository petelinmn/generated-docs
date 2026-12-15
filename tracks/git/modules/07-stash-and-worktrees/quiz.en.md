---
title: "Quiz: Stash and worktrees"
lang: en
track: git
kind: module
doc: quiz
slug: 07-stash-and-worktrees
part: 2
tags: [git, stash, worktree, context-switching]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Quiz: Stash and worktrees

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `git stash` do if the directory has only a new untracked file?

- A) Hides the file
- B) Reports that there are no local changes
- C) Deletes the file
- D) Commits the file

<details><summary>Answer</summary>

**B.** By default only changes to tracked files are hidden; new files need `-u`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How does `pop` differ from `apply`?

<details><summary>Answer</summary>

`pop` removes the entry after applying, `apply` keeps it.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How do you see the list of stashed entries?

- A) `git stash list`
- B) `git log stash`
- C) `git stash show -all`
- D) `git branch --stash`

<details><summary>Answer</summary>

**A.**
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `git worktree add ../hotfix -b hotfix` do?

<details><summary>Answer</summary>

It creates a working directory `../hotfix` with a new branch `hotfix` on the same object database; the main directory is untouched.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 A file was in the index; after `stash pop` it is "modified, not staged". How do you keep the index?

- A) `git stash pop --index`
- B) `git stash apply -f`
- C) `git add` after `pop`: there is no other way
- D) `git stash -u`

<details><summary>Answer</summary>

**A.**
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How do you stash including untracked and ignored files?

<details><summary>Answer</summary>

`git stash -a` (`--all`); `-u` hides only untracked ones.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 `git stash pop` conflicted. What happens to the entry?

- A) Deleted
- B) Stays on the stack
- C) Turned into a branch
- D) Committed

<details><summary>Answer</summary>

**B.** After resolving, remove it by hand: `git stash drop`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How do you stash just one file?

<details><summary>Answer</summary>

`git stash push -- path`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Why does `git worktree add ../x main` fail?

<details><summary>Answer</summary>

`main` is already checked out in another worktree; a branch can be held in only one.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 You deleted an additional worktree's directory with `rm -rf`. What does `git worktree list` show?

- A) Nothing changes
- B) The worktree is marked `prunable`
- C) The repository is corrupted
- D) The branch is deleted

<details><summary>Answer</summary>

**B.** `git worktree prune` removes the record.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 How many parents does a stash commit made with `-u` have?

<details><summary>Answer</summary>

Three: `HEAD`, the index commit and the untracked files commit.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 How do you get a stash entry back after `git stash drop`?

- A) You cannot
- B) `git fsck --unreachable`, then `git stash store`
- C) `git stash undo`
- D) `git reflog stash`

<details><summary>Answer</summary>

**B.** The entry is an ordinary commit until garbage is collected.
→ [Expert](expert.en.md)

</details>

## 13. 🔴 What remains after `git worktree remove ../hotfix`?

<details><summary>Answer</summary>

The branch `hotfix` and its commits: only the directory and registration are removed. The branch must be merged or deleted separately.
→ [Expert](expert.en.md)

</details>
