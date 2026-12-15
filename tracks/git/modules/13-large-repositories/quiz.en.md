---
title: "Quiz: Large repositories"
lang: en
track: git
kind: module
doc: quiz
slug: 13-large-repositories
part: 3
tags: [git, partial-clone, shallow-clone, sparse-checkout, monorepo, commit-graph, maintenance, lfs]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Quiz: Large repositories

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `git clone --depth 1` do?

- A) Downloads only one file
- B) Downloads only the latest commit
- C) Downloads one branch without history and objects
- D) Creates an empty repository

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How do you fetch the history of a shallow clone?

<details><summary>Answer</summary>

`git fetch --unshallow`.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `--filter=blob:none` not download?

- A) Commits
- B) Trees
- C) File contents
- D) Tags

<details><summary>Answer</summary>

**C.** They are fetched on `checkout`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `sparse-checkout` limit?

<details><summary>Answer</summary>

The set of files and folders in the working tree.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why did `--depth 1` not shrink `.git` in the test repository?

- A) A Git bug
- B) All files exist in the last commit and there are no old versions
- C) `--depth` does not work with `file://`
- D) `--filter` is needed

<details><summary>Answer</summary>

**B.**
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `commit-graph` store?

<details><summary>Answer</summary>

Commit metadata for fast history traversal.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is Git LFS for?

- A) It speeds up `git status`
- B) It keeps large files outside history, leaving a pointer in the repository
- C) It compresses commits
- D) It replaces `.gitignore`

<details><summary>Answer</summary>

**B.**
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Which clone mode should CI use if it needs only a snapshot?

<details><summary>Answer</summary>

`--depth 1`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Which combination suits a monorepo where you need one service?

<details><summary>Answer</summary>

`--filter=blob:none --sparse`, then `sparse-checkout set path`.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 How do you see which objects are missing in a partial clone?

<details><summary>Answer</summary>

`git rev-list --objects --all --missing=print`.
→ [Expert](expert.en.md)

</details>

## 11. 🔴 Why can `incremental-repack` fail in a fresh repository?

<details><summary>Answer</summary>

There are no pack files to index; `git gc` is needed first.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Does `sparse-checkout` reduce the size of objects in `.git`?

- A) Yes, always
- B) No: only together with a partial clone are they not downloaded
- C) Only for tags
- D) Only with `--depth`

<details><summary>Answer</summary>

**B.**
→ [Expert](expert.en.md)

</details>

## 13. 🔴 What happens to `git blame` in a `blob:none` clone offline?

<details><summary>Answer</summary>

It needs the missing blobs of older versions, so the command fails.
→ [Expert](expert.en.md)

</details>
