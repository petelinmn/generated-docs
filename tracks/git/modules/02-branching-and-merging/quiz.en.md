---
title: "Quiz: Branching and merging"
lang: en
track: git
kind: module
doc: quiz
slug: 02-branching-and-merging
part: 1
tags: [git, branching, merge, merge-conflict, fast-forward]
versions: "Git 2.53"
status: draft
updated: 2026-12-14
---

# Quiz: Branching and merging

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is a branch?

- A) A copy of all files
- B) A pointer to a commit
- C) A separate repository
- D) A list of changes

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `git merge feature` change?

- A) `feature`
- B) The current branch
- C) Both branches
- D) The server

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How do you create a branch and move to it at once?

<details><summary>Answer</summary>

`git switch -c name`.
→ [Basics](basics.en.md)

</details>

## 4. 🟡 When does a merge commit appear?

- A) Always
- B) When both branches have commits of their own
- C) Only on a conflict
- D) Only with `--squash`

<details><summary>Answer</summary>

**B.** Otherwise a fast-forward happens by default.
→ [Advanced](advanced.en.md)

</details>

## 5. 🟡 What is between `<<<<<<< HEAD` and `=======`?

<details><summary>Answer</summary>

The version of the current branch.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why does `git branch -d` refuse after `merge --squash`?

<details><summary>Answer</summary>

The new commit is not connected to the branch: its commits did not become ancestors of `main`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does the last command print?

```console
$ git merge --squash f3 && git status --short
Automatic merge went well; stopped before committing as requested
Squash commit -- not updating HEAD
A  three.txt
$ git commit -qm "Squash three"
$ git branch -d f3
error: the branch 'f3' is not fully merged
hint: If you are sure you want to delete it, run 'git branch -D f3'
hint: Disable this message with "git config set advice.forceDeleteBranch false"
$ git cat-file -p HEAD | grep -c ^parent
1
```

<details><summary>Answer</summary>

`1`: a squash commit is an ordinary one with one parent.
→ [Advanced](advanced.en.md)

</details>

## 8. 🔴 Select the correct statements

- [ ] A) `-X ours` ignores the other branch completely
- [ ] B) `-s ours` records a merge without changes from the other branch
- [ ] C) In a rebase “ours” is the branch you replay onto
- [ ] D) `git add` marks a conflict as resolved

<details><summary>Answer</summary>

**B, C, D.**
→ [Expert](expert.en.md)

</details>

## 9. 🔴 A merge finished without conflicts. Does it mean the code works?

<details><summary>Key points of a good answer</summary>

- no: Git compares text;
- semantic conflicts are found by the build and tests.

</details>

## 10. 🔴 You made three commits in detached HEAD and switched to `main`. How do you get them back?

<details><summary>Answer</summary>

Find the hash of the last one in the warning or `git reflog` and run `git branch name <hash>`.
→ [Expert](expert.en.md)

</details>
