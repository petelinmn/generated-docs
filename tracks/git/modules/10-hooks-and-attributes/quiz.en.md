---
title: "Quiz: Hooks and attributes"
lang: en
track: git
kind: module
doc: quiz
slug: 10-hooks-and-attributes
part: 2
tags: [git, hooks, pre-commit, gitattributes, line-endings, crlf, filters]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Quiz: Hooks and attributes

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where do hooks live by default?

- A) `.git/hooks`
- B) `.githooks`
- C) `~/.gitconfig`
- D) `hooks/` in the project root

<details><summary>Answer</summary>

**A.** `.githooks` is a common name for a shared folder, but Git does not use it without `core.hooksPath`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What must `pre-commit` return to stop a commit?

<details><summary>Answer</summary>

A non-zero exit code, with the reason printed to stderr.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Are hooks transferred on `git clone`?

- A) Yes
- B) No, only the samples
- C) Only server ones
- D) Only `pre-commit`

<details><summary>Answer</summary>

**B.** That is why a team needs `core.hooksPath` and a folder in the repository.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `* text=auto` do in `.gitattributes`?

<details><summary>Answer</summary>

Git detects text files itself and stores them with `LF`.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How do you skip `pre-commit` for a single commit?

- A) `git commit --force`
- B) `git commit --no-verify`
- C) `git commit -x`
- D) Delete the hook

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 6. 🟡 The hook is written but its execute bit is off. What happens?

<details><summary>Answer</summary>

Git ignores the hook and prints a hint (`The ... hook was ignored because it's not set as executable`).
→ [Basics](basics.en.md)

</details>

## 7. 🟡 What does `git ls-files --eol` show?

- A) File permissions
- B) Line endings in the index, working tree and the applied attribute
- C) Sizes
- D) Authors

<details><summary>Answer</summary>

**B.**
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `pre-push` get on stdin?

<details><summary>Answer</summary>

Lines `<local ref> <hash> <remote ref> <hash>` for each reference being pushed; the arguments are the remote's name and address.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 How do you exclude the `tests/` directory from `git archive`?

<details><summary>Answer</summary>

`tests/ export-ignore` in `.gitattributes`.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 After adding `* text=auto` the repository still has CRLF files. How do you fix them?

<details><summary>Answer</summary>

`git add --renormalize .` and a separate commit.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 How does `binary` differ from `-diff`?

<details><summary>Answer</summary>

`binary` = `-diff -merge -text`: it also forbids automatic merging and normalization; `-diff` disables only the line-by-line diff.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why does `merge=ours` in `.gitattributes` do nothing?

- A) A typo in the name
- B) The `merge.ours.driver` driver is not defined
- C) It only works on the server
- D) It is obsolete

<details><summary>Answer</summary>

**B.** The driver must be set in the configuration.
→ [Expert](expert.en.md)

</details>

## 13. 🔴 How do you make mandatory a check that can be bypassed with `--no-verify`?

<details><summary>Answer</summary>

Duplicate it on the server: a `pre-receive` server hook, branch protection and CI checks.
→ [Expert](expert.en.md)

</details>
