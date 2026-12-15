---
title: "Quiz: Undoing changes"
lang: en
track: git
kind: module
doc: quiz
slug: 04-undoing-changes
part: 1
tags: [git, restore, reset, revert, clean, undo, reflog]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Quiz: Undoing changes

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which command removes a file from the index but keeps the edits?

- A) `git restore file`
- B) `git restore --staged file`
- C) `git clean file`
- D) `git revert file`

<details><summary>Answer</summary>

**B.** `restore file` overwrites the edits, `clean` works on untracked files, `revert` works on commits.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which `reset` mode destroys uncommitted edits?

- A) `--soft`
- B) `--mixed`
- C) `--hard`
- D) all of them

<details><summary>Answer</summary>

**C.** Only `--hard` resets the working tree.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Why is `git revert` safe for a shared branch?

<details><summary>Answer</summary>

It adds a new commit and does not rewrite history, so nothing diverges for colleagues.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `git clean -n` show?

- A) Deletes files
- B) Shows which untracked files would be removed
- C) Shows ignored files
- D) Deletes directories

<details><summary>Answer</summary>

**B.** It is a dry run; without `-d` directories are untouched, and without `-x` so are ignored files.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 You ran `git reset --hard HEAD~1` and regret it. How do you get the commit back?

<details><summary>Answer</summary>

`git reset --hard ORIG_HEAD`, or find the commit in `git reflog` and `git reset --hard HEAD@{n}`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What happens with `git revert HEAD` if `HEAD` is a merge commit?

- A) The merge is undone
- B) An error: `-m` is required
- C) Only the last file is reverted
- D) A branch is created

<details><summary>Answer</summary>

**B.** Git does not know which parent to treat as the mainline; you need `-m 1`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 You reverted the merge of `feature` and ran `git merge feature` again. What do you get?

<details><summary>Answer</summary>

`Already up to date.`: the merge commit stays in history. To bring the branch back, revert the revert commit itself.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How do you undo the last three commits with one commit?

- A) `git reset --hard HEAD~3`
- B) `git revert -n HEAD~3..HEAD`, then `git commit`
- C) `git restore HEAD~3`
- D) `git clean -fd`

<details><summary>Answer</summary>

**B.** `A` rewrites history, `C` and `D` solve other problems.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What should you do when `git revert` stops on a conflict?

<details><summary>Answer</summary>

Resolve the conflict, `git add`, `git revert --continue`; or `git revert --abort`.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 Can you find the contents of a file that was added to the index and then wiped by `reset --hard`?

<details><summary>Answer</summary>

Yes, until garbage collection: `git fsck --lost-found` lists the dangling blob and `git show <hash>` prints it.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 How does `reset --keep` differ from `--hard`?

<details><summary>Answer</summary>

`--keep` aborts if it would have to overwrite a file with local edits; `--hard` overwrites silently.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why does `git restore --staged x` fail in a brand-new repository?

- A) The `-f` flag is needed
- B) There is no `HEAD`, so nothing to restore the index from
- C) The file is untracked
- D) The command is forbidden

<details><summary>Answer</summary>

**B.** Use `git rm --cached x`.
→ [Expert](expert.en.md)

</details>

## 13. 🔴 Why can `revert` conflict although it "just undoes" a commit?

<details><summary>Answer</summary>

It is a three-way merge (base: the reverted commit, "theirs": its parent, "ours": `HEAD`). If the lines changed later, Git does not know how to apply the inverse change.
→ [Expert](expert.en.md)

</details>
