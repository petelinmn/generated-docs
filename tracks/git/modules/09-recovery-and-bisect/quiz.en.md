---
title: "Quiz: Recovery and bisect"
lang: en
track: git
kind: module
doc: quiz
slug: 09-recovery-and-bisect
part: 2
tags: [git, reflog, recovery, bisect, fsck, regression, gc]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Quiz: Recovery and bisect

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `git reflog` show?

- A) A branch's commit history
- B) A journal of `HEAD` and branch movements
- C) A list of tags
- D) The server's journal

<details><summary>Answer</summary>

**B.** It is a local journal, including discarded commits.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 You ran `git branch -D feature`. What do you do?

<details><summary>Answer</summary>

Find the hash of the last commit in `git reflog` and run `git branch feature <hash>`.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `git bisect` do?

- A) Splits a repository in two
- B) Finds the first "bad" commit by binary search through history
- C) Merges two branches
- D) Deletes old commits

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What must you run after a bisect?

<details><summary>Answer</summary>

`git bisect reset`: return to the original branch.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How do you get a commit back after `git reset --hard HEAD~2`?

- A) Impossible
- B) `git reset --hard HEAD@{1}`
- C) `git revert HEAD`
- D) `git pull`

<details><summary>Answer</summary>

**B.** The entry `HEAD@{1}` is the position before the reset.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 What does the script exit code `125` mean in `bisect run`?

<details><summary>Answer</summary>

The commit cannot be tested: skip it.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Where can you find a file that was staged and then wiped by `reset --hard`?

- A) In `git log`
- B) As a dangling blob via `git fsck --lost-found`
- C) In `git stash list`
- D) Nowhere

<details><summary>Answer</summary>

**B.** The file stays in the object database with no references.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How do you undo a finished rebase?

<details><summary>Answer</summary>

`git reset --hard ORIG_HEAD` right after it, or the `reflog` and a return to the entry before `rebase (start)`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 The script for `bisect run` is in the repository and "vanished". Why?

<details><summary>Answer</summary>

A tracked script changes when commits are checked out, and older ones may not have it. Keep it outside the repository.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 How do you save and repeat a bisect session?

<details><summary>Answer</summary>

`git bisect log > file`, then `git bisect replay file`.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 By default, how long are reflog entries kept for reachable and unreachable commits?

- A) 90 and 30 days
- B) 30 and 90 days
- C) forever
- D) 7 days

<details><summary>Answer</summary>

**A.** (`gc.reflogExpire` and `gc.reflogExpireUnreachable`.)
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why will the reflog not help recover a branch deleted by a colleague on the server?

<details><summary>Answer</summary>

The reflog is local and is not transferred on `push`/`clone`; your reflog does not contain actions on the server.
→ [Expert](expert.en.md)

</details>

## 13. 🔴 Why does an unstable test break `bisect run`?

<details><summary>Answer</summary>

Binary search assumes a deterministic result; a flaky test leads to a random "first bad" commit.
→ [Expert](expert.en.md)

</details>
