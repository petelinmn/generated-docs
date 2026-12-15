---
title: "Quiz: Submodules and subtrees"
lang: en
track: git
kind: module
doc: quiz
slug: 14-submodules-and-subtrees
part: 3
tags: [git, submodule, subtree, gitlink, dependencies, monorepo]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Quiz: Submodules and subtrees

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does the parent store about a submodule in the tree?

- A) A copy of the files
- B) A commit hash (a gitlink, mode `160000`)
- C) Only the URL
- D) An archive

<details><summary>Answer</summary>

**B.** The URL and path are in `.gitmodules`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How do you clone a project together with its submodules?

<details><summary>Answer</summary>

`git clone --recurse-submodules` or `git submodule update --init` after an ordinary clone.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What must be done in the parent after a `pull` inside a submodule?

- A) Nothing
- B) `git add path` and `commit`
- C) Recreate the submodule
- D) `git submodule deinit`

<details><summary>Answer</summary>

**B.** The new pointer enters the repository only after a commit.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `git diff --submodule` show?

<details><summary>Answer</summary>

The submodule commits that separate the old pointer from the new one.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does `+` mean in `git submodule status`?

- A) The submodule is not initialised
- B) The submodule is at a different commit than recorded in the parent
- C) There is a conflict
- D) The submodule is removed

<details><summary>Answer</summary>

**B.** `-` is not initialised, `U` is a conflict.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why are commits in a detached-HEAD submodule easy to lose?

<details><summary>Answer</summary>

No branch holds them; after `submodule update -f` they remain only in the reflog.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is `push.recurseSubmodules=check` for?

- A) To speed up push
- B) It refuses to push the parent if the submodule's commit is not published
- C) For encryption
- D) To remove a submodule

<details><summary>Answer</summary>

**B.**
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How do you run a command in all submodules?

<details><summary>Answer</summary>

`git submodule foreach 'command'`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does `--squash` do in `git subtree add`?

<details><summary>Answer</summary>

It collapses the library's history into one commit.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What advantage does a subtree have for newcomers on a team?

<details><summary>Answer</summary>

It clones like an ordinary repository, with no `--init`.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 Why does `git submodule add /tmp/lib path` fail with `transport 'file' not allowed`?

<details><summary>Answer</summary>

Since Git 2.38.1 the `file` transport is forbidden by default (`protocol.file.allow`) for security reasons.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What is left after `deinit` and `git rm`?

- A) Nothing
- B) The submodule's repository in `.git/modules/…`
- C) The tree entry
- D) A line in `.gitmodules`

<details><summary>Answer</summary>

**B.** It is deleted by hand.
→ [Expert](expert.en.md)

</details>

## 13. 🔴 What does `git submodule sync` do?

<details><summary>Answer</summary>

It copies the URL from `.gitmodules` into `.git/config` if it changed.
→ [Expert](expert.en.md)

</details>
