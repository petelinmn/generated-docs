---
title: "Quiz: Rebase"
lang: en
track: git
kind: module
doc: quiz
slug: 06-rebase
part: 2
tags: [git, rebase, interactive-rebase, autosquash, history-rewriting]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Quiz: Rebase

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What happens to commit hashes during a rebase?

- A) They do not change
- B) They change: copies with new parents are created
- C) They are deleted for good
- D) They become a tag

<details><summary>Answer</summary>

**B.** The old commits stay in the reflog.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What do you do if a rebase stopped on a conflict and you got confused?

<details><summary>Answer</summary>

`git rebase --abort` returns the branch to its original state.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Whose commits must not be rewritten with rebase?

- A) Not yet pushed
- B) Already pulled by others
- C) Any local ones
- D) The first commit

<details><summary>Answer</summary>

**B.** Others' copies stay with the old hashes.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How do you continue a rebase after resolving a conflict?

<details><summary>Answer</summary>

`git add` the files and `git rebase --continue`.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How do you combine the last three commits into one interactively?

- A) `git rebase -i HEAD~3`, `squash` on the second and third
- B) `git merge HEAD~3`
- C) `git revert HEAD~3`
- D) `git cherry-pick HEAD~3`

<details><summary>Answer</summary>

**A.** `fixup` does the same without editing the message.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What are `git commit --fixup <hash>` and `rebase --autosquash` for?

<details><summary>Answer</summary>

The commit gets the subject `fixup! …`, and autosquash places it under the right commit and melds it.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does `git rebase --onto main dev feat` do?

- A) Moves `feat` entirely onto `main`
- B) Moves the commits of `feat` that are not in `dev` onto `main`
- C) Merges `dev` into `feat`
- D) Deletes `dev`

<details><summary>Answer</summary>

**B.** It is needed when `feat` grew out of `dev` and only its own part must move.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How do you check that every commit of a series passes a test?

<details><summary>Answer</summary>

`git rebase main --exec 'command'`; the rebase stops at the first commit where the command fails.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What do you need to push a branch after a rebase?

- A) A plain `git push`
- B) `git push --force-with-lease`
- C) `git pull`
- D) Nothing

<details><summary>Answer</summary>

**B.** The history diverged; a plain push is rejected.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What does `rebase.autoStash` do?

<details><summary>Answer</summary>

It stashes uncommitted edits for the duration of the rebase and restores them afterwards.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 On a conflict during a rebase, `git checkout --theirs file` gives…

- A) the base's version
- B) the version of the commit being replayed (yours)
- C) the common ancestor
- D) an empty file

<details><summary>Answer</summary>

**B.** The sides are swapped: "ours" is the base, "theirs" is your commit.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why did the merge commit disappear after rebasing a branch with a merge?

<details><summary>Answer</summary>

Without `--rebase-merges` rebase drops merge commits and lines the rest up linearly.
→ [Expert](expert.en.md)

</details>

## 13. 🔴 How do you undo a rebase that just finished?

<details><summary>Answer</summary>

`git reset --hard ORIG_HEAD`, or find the position before `rebase (start)` in `git reflog`.
→ [Expert](expert.en.md)

</details>
