---
title: "Quiz: pre-commit"
lang: en
track: cicd
kind: library
doc: quiz
slug: pre-commit
part: 2
tags: [cicd, pre-commit, git-hooks, linting, quality-gates]
versions: "pre-commit 4.7.0, pre-commit-hooks 6.0.0"
status: draft
updated: 2026-12-07
---

# Quiz: pre-commit

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which files does a commit check?

- A) Ignored files
- B) The staged ones
- C) All files
- D) Only new ones

<details><summary>Answer</summary>

**B.** It is fast.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `rev` set?

- A) The project branch
- B) The run number
- C) The hook repository version
- D) The Python version

<details><summary>Answer</summary>

**C.** A tag or a hash.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What to do after `files were modified by this hook`?

- A) Delete the hook
- B) Reinstall
- C) `git reset --hard`
- D) Review, `git add`, retry

<details><summary>Answer</summary>

**D.** The fixes are in the files.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 What does `language: fail` do?

- A) Fails when files match
- B) Always fails, even with no files
- C) Runs tests
- D) Disables the hook

<details><summary>Answer</summary>

**A.** Handy for banning files.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 How to skip one hook?

- A) Only by removing it
- B) `SKIP=id`
- C) `--skip id`
- D) `NOHOOK=id`

<details><summary>Answer</summary>

**B.** An environment variable.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does a custom script receive?

- A) Nothing
- B) JSON
- C) File names as arguments
- D) A diff on stdin

<details><summary>Answer</summary>

**C.** Unless `pass_filenames` is off.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does a commit message hook need?

- A) A plain `pre-commit install` only
- B) A git server
- C) `always_run`
- D) `stages: [commit-msg]` and installing that type

<details><summary>Answer</summary>

**D.** `default_install_hook_types` helps.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Why repeat the checks in CI?

- A) A local hook can be skipped or not installed
- B) CI is faster
- C) Hooks fail on Linux
- D) It is not needed

<details><summary>Answer</summary>

**A.** Enforcement is server-side.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 A secret was committed with `--no-verify`. What now?

- A) Nothing
- B) Revoke the secret
- C) Deleting the file is enough
- D) Enable the hook

<details><summary>Answer</summary>

**B.** It stays in history.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A new hook is added; old violations:

- A) Break every commit
- B) Are ignored forever
- C) Show up only with `--all-files` or when a file changes
- D) Fix themselves

<details><summary>Answer</summary>

**C.** Changed files are checked.
→ [Expert theory](expert.en.md)

</details>
