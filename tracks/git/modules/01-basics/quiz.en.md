---
title: "Quiz: Git basics"
lang: en
track: git
kind: module
doc: quiz
slug: 01-basics
part: 1
tags: [git, version-control, commit, staging-area, gitignore]
versions: "Git 2.53"
status: draft
updated: 2026-12-14
---

# Quiz: Git basics

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `git add` do?

- A) Creates a commit
- B) Copies the current file content into the index
- C) Sends the file to a server
- D) Starts following all future changes

<details><summary>Answer</summary>

**B.** Later changes have to be added again.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `??` mean in `git status --short`?

<details><summary>Answer</summary>

The file is untracked.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Which command shows what will go into the commit?

- A) `git diff`
- B) `git diff --staged`
- C) `git log`
- D) `git show`

<details><summary>Answer</summary>

**B.** `git diff` shows what is not added yet.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is `HEAD~1`?

<details><summary>Answer</summary>

The parent of the current commit.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does `git commit --amend` do?

- A) Edits the commit, keeping the hash
- B) Creates a new commit in place of the last one
- C) Adds a commit on top
- D) Undoes the commit

<details><summary>Answer</summary>

**B.** The old commit stays in the reflog.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 A file was added to `.gitignore` but its changes are still shown. What do you do?

<details><summary>Answer</summary>

`git rm --cached file` and commit: the file is already tracked.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does a blob store?

- A) The name and content of a file
- B) Only the content
- C) The list of files of a directory
- D) Changes relative to the previous version

<details><summary>Answer</summary>

**B.** The name is stored in a tree.
→ [Advanced](advanced.en.md)

</details>

## 8. 🔴 What does this print?

```bash
mkdir empty
git status --short
```

<details><summary>Answer</summary>

Nothing: Git does not track empty directories.
→ [Expert](expert.en.md)

</details>

## 9. 🔴 A password was committed and removed by the next commit. Is it safe now?

<details><summary>Key points of a good answer</summary>

- no: it can be read from the old commit;
- rewriting history does not recall clones and caches;
- the password must be changed.

</details>

## 10. 🔴 Select the correct statements about `git reset`

- [ ] A) `--soft` keeps the changes in the index
- [ ] B) Without an option `--mixed` applies
- [ ] C) `--hard` removes uncommitted changes of tracked files
- [ ] D) `reset` creates an inverse commit

<details><summary>Answer</summary>

**A, B, C.** An inverse commit is created by `revert`.
→ [Expert](expert.en.md)

</details>
