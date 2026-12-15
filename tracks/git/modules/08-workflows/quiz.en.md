---
title: "Quiz: Workflows"
lang: en
track: git
kind: module
doc: quiz
slug: 08-workflows
part: 2
tags: [git, workflow, trunk-based, release-branch, cherry-pick, squash-merge, pull-request]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Quiz: Workflows

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `git merge --no-ff` do?

- A) Forbids merging
- B) Creates a merge commit even when a fast-forward is possible
- C) Deletes the branch
- D) Performs a rebase

<details><summary>Answer</summary>

**B.** The branch stays visible in the graph.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How many commits does `git merge --squash topic` add when `topic` has two commits?

<details><summary>Answer</summary>

None by itself: the changes go into the index and you create the one resulting commit yourself.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Why should branches live briefly?

<details><summary>Answer</summary>

The longer a branch diverges from `main`, the more conflicts and the harder the review.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is a pull request?

- A) A Git command
- B) A hosting feature: a proposal to merge a branch with review and checks
- C) A kind of tag
- D) A synonym for `git pull`

<details><summary>Answer</summary>

**B.** Git itself does not know PRs; under them are ordinary branches and merges.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How do you carry one fix from `main` to `release/1.0`?

- A) `git merge main`
- B) `git cherry-pick -x <hash>` on `release/1.0`
- C) `git rebase main`
- D) `git revert <hash>`

<details><summary>Answer</summary>

**B.** `A` would bring all the other changes too.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `-` mean in the output of `git cherry -v`?

<details><summary>Answer</summary>

An equivalent patch is already in the branch; `+` means the commit has not been carried over yet.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why does `git branch -d topic` refuse after a squash merge?

<details><summary>Answer</summary>

The branch's commits are not reachable from `main`; Git does not consider it merged. You need `-D`.
→ [Basics](basics.en.md)

</details>

## 8. 🟡 What does `git describe` show on a commit one after `v1.1`?

- A) `v1.1`
- B) `v1.1-1-g<hash>`
- C) `1.1`
- D) An error

<details><summary>Answer</summary>

**B.** The tag, the number of commits after it and a hash.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 How do you hand over a commit without a shared server?

<details><summary>Answer</summary>

`git format-patch`, then `git am`.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What does `-x` do in `cherry-pick`?

<details><summary>Answer</summary>

It appends "(cherry picked from commit …)" with the original's hash to the message.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 How does Git flow differ from trunk-based in branch lifetime?

<details><summary>Answer</summary>

In Git flow `develop` and `release/*` are long-lived; in trunk-based all task branches are short and there is a single main branch.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 `git describe` fails in a repository with lightweight tags. Why?

- A) There are none at all
- B) By default only annotated tags are considered
- C) `git gc` is needed
- D) The tags were not pushed

<details><summary>Answer</summary>

**B.** Use `--tags` or `--always`.
→ [Expert](expert.en.md)

</details>

## 13. 🔴 Why does `cherry-pick` of a merge commit without `-m` fail?

<details><summary>Answer</summary>

A merge has two parents and Git does not know against which to take the change. `-m 1` means against the first.
→ [Expert](expert.en.md)

</details>
