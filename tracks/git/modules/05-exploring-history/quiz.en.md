---
title: "Quiz: Exploring history"
lang: en
track: git
kind: module
doc: quiz
slug: 05-exploring-history
part: 1
tags: [git, log, diff, blame, pickaxe, history, revision]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Quiz: Exploring history

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How do you show only the last five commits, one line each?

- A) `git log --short 5`
- B) `git log --oneline -5`
- C) `git show -5`
- D) `git diff -5`

<details><summary>Answer</summary>

**B.** `--oneline` condenses the output, `-5` limits the number of commits.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 `git diff` shows nothing after `git add`. Why?

<details><summary>Answer</summary>

With no arguments the command compares the working tree with the index, and the changes are already in the index. You need `git diff --staged`.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How do you see a file as it was three commits ago?

- A) `git show HEAD~3:file`
- B) `git log HEAD~3 file`
- C) `git blame HEAD~3`
- D) `git diff HEAD~3`

<details><summary>Answer</summary>

**A.** `commit:path` prints the file contents in that commit.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `git log main..feature` do?

<details><summary>Answer</summary>

It shows the commits that are in `feature` but not in `main`.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which command shows what a branch brings, ignoring what appeared in `main` after the branch point?

- A) `git diff main..feature`
- B) `git diff main...feature`
- C) `git log main`
- D) `git show feature`

<details><summary>Answer</summary>

**B.** Three dots compare with the common ancestor. Two dots would also include the reverse changes from `main`.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 You are looking for the commit where the line `return b - a` disappeared. What do you use?

- A) `git log -S"return b - a"`
- B) `git grep`
- C) `git shortlog`
- D) `git diff --check`

<details><summary>Answer</summary>

**A.** `-S` finds commits where the number of occurrences of the string changed.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why does `git log -- new_file` not show the history before the rename?

<details><summary>Answer</summary>

A rename is computed, not stored, and `log` does not follow it by default. You need `--follow`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 `git blame` points at a "Reformat" commit. How do you find the real source?

<details><summary>Answer</summary>

`git blame -w` or `--ignore-rev <hash>`; for a team, `.git-blame-ignore-revs` and `blame.ignoreRevsFile`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 How does `-G` differ from `-S`?

- A) It does not
- B) `-G` matches a regex against changed lines, `-S` counts occurrences of a string
- C) `-G` searches by author
- D) `-S` searches by branch

<details><summary>Answer</summary>

**B.** That is why `-G` also finds a commit that replaced a string with another one, and `-S` does not.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 How do you view the history of one function?

<details><summary>Answer</summary>

`git log -L:function_name:file`.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What does `HEAD^2` mean?

<details><summary>Answer</summary>

The second parent of a merge commit (the tip of the merged branch). An ordinary commit has no second parent.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 `git shortlog -sn` prints nothing in CI. Why?

- A) There are no commits
- B) With no tty and no revision the command reads stdin
- C) It needs `--all`
- D) It needs administrator rights

<details><summary>Answer</summary>

**B.** Pass `HEAD`.
→ [Expert](expert.en.md)

</details>

## 13. 🔴 Does Git store information about a file rename?

<details><summary>Answer</summary>

No. A rename is detected during comparison by content similarity (50% threshold by default); `R100` in `--name-status` means an exact match.
→ [Expert](expert.en.md)

</details>
