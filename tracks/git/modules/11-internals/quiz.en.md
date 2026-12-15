---
title: "Quiz: Internals"
lang: en
track: git
kind: module
doc: quiz
slug: 11-internals
part: 3
tags: [git, internals, objects, blob, tree, commit, refs, packfile, sha-256, plumbing]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Quiz: Internals

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is a Git object id made of?

- A) The file name
- B) A hash of `type size\0content`
- C) The creation date
- D) A sequence number

<details><summary>Answer</summary>

**B.** That is why identical content gives an identical hash.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does a `blob` store?

<details><summary>Answer</summary>

File content without a name; the name and mode live in the `tree`.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is a branch?

- A) A copy of the repository
- B) A file with the hash of one commit
- C) A list of all commits
- D) An object type

<details><summary>Answer</summary>

**B.** The file `.git/refs/heads/name`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `.git/HEAD` contain on branch `main`?

<details><summary>Answer</summary>

`ref: refs/heads/main`.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which command turns the index into a `tree` object?

- A) `commit-tree`
- B) `write-tree`
- C) `update-ref`
- D) `hash-object`

<details><summary>Answer</summary>

**B.** `commit-tree` creates a commit from a ready tree.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How does a lightweight tag differ from an annotated one?

<details><summary>Answer</summary>

A lightweight one is a reference to a commit; an annotated one is a separate `tag` object with an author, date and message.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why did `.git/objects` become much smaller after `git gc`?

- A) Commits were deleted
- B) Loose objects were packed into a pack and similar versions are stored as deltas
- C) The working tree was compressed
- D) Tags were deleted

<details><summary>Answer</summary>

**B.**
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is `packed-refs` for?

<details><summary>Answer</summary>

It stores many references in one file instead of thousands of small ones; Git looks at the reference file first, then in `packed-refs`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does stage `0` mean in `git ls-files -s`?

<details><summary>Answer</summary>

An ordinary entry with no conflict; `1`/`2`/`3` are the ancestor, our and their versions during a conflict.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 How do you get the hash of a commit's tree?

<details><summary>Answer</summary>

`git rev-parse HEAD^{tree}`.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 Why can't you commit an empty directory?

<details><summary>Answer</summary>

Directories exist only as `tree` entries and an empty tree is not created; add a `.gitkeep`.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Does a commit hash guarantee the author is genuine?

- A) Yes
- B) No: it protects integrity, and the author fields are arbitrary
- C) Only for tags
- D) Only in SHA-256

<details><summary>Answer</summary>

**B.** A signature gives authenticity.
→ [Expert](expert.en.md)

</details>

## 13. 🔴 What does mode `160000` in a tree mean?

<details><summary>Answer</summary>

A gitlink: an entry for a commit of another repository, which is how submodules are stored.
→ [Expert](expert.en.md)

</details>
