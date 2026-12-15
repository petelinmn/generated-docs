---
title: "Quiz: Rewriting history"
lang: en
track: git
kind: module
doc: quiz
slug: 12-rewriting-history
part: 3
tags: [git, filter-branch, filter-repo, force-with-lease, history-rewriting, secrets, range-diff]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Quiz: Rewriting history

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Why does rewriting an old commit change its descendants' hashes?

- A) Git recomputes all hashes on every command
- B) A descendant stores the parent's hash, and a commit's hash is computed from its content
- C) That is how the `reflog` works
- D) Only the date changes

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which `filter-branch` filter is faster for removing a file: `--tree-filter` or `--index-filter`?

<details><summary>Answer</summary>

`--index-filter`: it does not check the tree out to disk.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Where does `filter-branch` keep the old version of a branch?

- A) `refs/original/…`
- B) `.git/backup`
- C) In notes
- D) Nowhere

<details><summary>Answer</summary>

**A.**
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How do you fix the author in the last few commits?

<details><summary>Answer</summary>

`git rebase --exec 'git commit --amend --no-edit --reset-author -q'` with a suitable base (or `--root` for all history).
→ [Basics](basics.en.md)

</details>

## 5. 🟡 A file was removed with `filter-branch`. Is its blob still reachable?

- A) No, it is deleted at once
- B) Yes, while `refs/original` and the reflog exist and `gc --prune=now` has not run
- C) Only on the server
- D) Only in the stash

<details><summary>Answer</summary>

**B.**
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What is the correct cleanup order?

<details><summary>Answer</summary>

Rewrite → delete `refs/original` → `reflog expire --expire=now --all` → `gc --prune=now`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does `--force-with-lease` do?

- A) The same as `--force`
- B) Pushes only if the server's branch matches what you know
- C) Locks the branch
- D) Makes a copy

<details><summary>Answer</summary>

**B.**
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why can `--force-with-lease` overwrite someone else's commit?

<details><summary>Answer</summary>

If a `fetch` was done and you did not review the new commits, the "expected" value is already updated. State the hash explicitly.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What is `git range-diff` for?

<details><summary>Answer</summary>

Comparing the old and new versions of a series of commits after a rebase or rewrite.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 A password reached a public repository. What is the first action?

- A) `filter-branch`
- B) Revoke the password
- C) Delete the repository
- D) `git revert`

<details><summary>Answer</summary>

**B.** The rest comes after: caches and forks keep a copy.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What happens to `git notes` on rewriting?

<details><summary>Answer</summary>

They stay attached to the old hashes unless copying is configured (`notes.rewriteRef`).
→ [Expert](expert.en.md)

</details>

## 12. 🔴 How does `filter-repo` differ fundamentally from `filter-branch` in implementation?

- A) It reads the `fast-export` stream and writes `fast-import`, with no process per commit
- B) It works only on the server
- C) It does not change hashes
- D) It rewrites objects in place

<details><summary>Answer</summary>

**A.**
→ [Expert](expert.en.md)

</details>

## 13. 🔴 When should you use `revert` instead of rewriting?

<details><summary>Answer</summary>

When the mistake is in a shared branch others rely on and no secret has to be removed.
→ [Expert](expert.en.md)

</details>
