---
title: "Quiz: Git for CI/CD"
lang: en
track: cicd
kind: module
doc: quiz
slug: 02-git-workflows
part: 1
tags: [git,branching-strategy,pull-request,trunk-based-development,git-tags,semver,conventional-commits,branch-protection]
versions: "Git 2.53, GitHub (rulesets, branch protection)"
status: draft
updated: 2026-12-04
---

# Quiz: Git for CI/CD

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 When does `git merge` do a fast-forward?

- A) Only with `--squash`
- B) When the target branch has not moved since the branch point
- C) Always
- D) On a conflict

<details><summary>Answer</summary>

**B.** The pointer just moves; `--no-ff` forces a merge commit.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `git merge --abort` do during a conflict?

- A) Deletes the branch
- B) Commits with markers
- C) Restores the state before the merge
- D) Takes our version

<details><summary>Answer</summary>

**C.** `git status --short` is empty after it.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which tags does `git describe` without `--tags` see?

- A) Only lightweight ones
- B) All of them
- C) Only signed ones
- D) Only annotated ones

<details><summary>Answer</summary>

**D.** With only a lightweight tag it fails with a `try --tags` hint.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `v1.0.0-1-g055e575` mean?

- A) Tag v1.0.0, 1 commit after it, hash 055e575
- B) Version 1.0.0-1
- C) The first build
- D) Branch g055e575

<details><summary>Answer</summary>

**A.** The `git describe` format.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 Why a pull request in CI/CD?

- A) It replaces CI
- B) The point where CI checks a change and review happens before the merge
- C) To download code
- D) To create a tag

<details><summary>Answer</summary>

**B.** Required checks block a red PR.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 Why is a branch not in `git branch --merged` after a squash merge?

- A) A Git bug
- B) A `git fetch` is needed
- C) Its commits are not in `main`, there is a new commit
- D) Squash deletes the branch

<details><summary>Answer</summary>

**C.** Delete with `git branch -D`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What happened with `git push --force-with-lease` answering `stale info`?

- A) The branch was overwritten
- B) No network
- C) `--force` is required
- D) The server has commits you have not seen, the push was rejected

<details><summary>Answer</summary>

**D.** `--force` in the same situation would erase someone else's commit.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Which Conventional Commit type bumps the MINOR version?

- A) `feat`
- B) `fix`
- C) `docs`
- D) `chore`

<details><summary>Answer</summary>

**A.** `fix` → PATCH, `!`/`BREAKING CHANGE` → MAJOR.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What does a workflow need to work with a merge queue?

- A) Nothing
- B) The `merge_group` event
- C) The `schedule` event
- D) `fetch-depth: 0`

<details><summary>Answer</summary>

**B.** Otherwise checks in the queue do not run.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 How many branch protection rules apply to one branch at a time?

- A) None if there are rulesets
- B) Two
- C) One; rulesets — any number, together with it
- D) Any number

<details><summary>Answer</summary>

**C.** In a conflict the most restrictive rule applies.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Why does `git describe` say `No names found` in CI?

- A) No permissions
- B) Tags are not supported in CI
- C) Another Git version is needed
- D) Checkout fetches one commit without tags by default

<details><summary>Answer</summary>

**D.** `fetch-depth: 0` fixes it.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Which commit is checked in a `pull_request` run?

- A) On the test merge commit `refs/pull/N/merge`
- B) On the last commit of the PR branch
- C) On `main`
- D) On a tag

<details><summary>Answer</summary>

**A.** This checks the result of the future merge.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 Two PRs are green separately, after both merges `main` is red. What protects against this?

- A) `fetch-depth: 0`
- B) A merge queue or requiring an up-to-date branch
- C) Squash
- D) Lightweight tags

<details><summary>Answer</summary>

**B.** Each PR is checked together with the current target.
→ [Expert theory](expert.en.md)

</details>
