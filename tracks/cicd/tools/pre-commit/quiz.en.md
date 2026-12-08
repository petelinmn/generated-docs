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
updated: 2026-12-08
---

# Quiz: pre-commit

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where is the configuration?

- A) `setup.cfg`
- B) `.pre-commit-config.yaml`
- C) `.git/config`
- D) `.github/hooks.yml`

<details><summary>Answer</summary>

**B.** A file in the repository root.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which files does a commit check?

- A) Only new ones
- B) Ignored files
- C) The staged ones
- D) All files

<details><summary>Answer</summary>

**C.** It is fast.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `rev` set?

- A) The Python version
- B) The project branch
- C) The run number
- D) The hook repository version

<details><summary>Answer</summary>

**D.** A tag or a hash.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What to do after `files were modified by this hook`?

- A) Review, `git add`, retry
- B) Delete the hook
- C) Reinstall
- D) `git reset --hard`

<details><summary>Answer</summary>

**A.** The fixes are in the files.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does `language: fail` do?

- A) Disables the hook
- B) Fails when files match
- C) Always fails, even with no files
- D) Runs tests

<details><summary>Answer</summary>

**B.** Handy for banning files.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How to skip one hook?

- A) `NOHOOK=id`
- B) Only by removing it
- C) `SKIP=id`
- D) `--skip id`

<details><summary>Answer</summary>

**C.** An environment variable.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does a custom script receive?

- A) A diff on stdin
- B) Nothing
- C) JSON
- D) File names as arguments

<details><summary>Answer</summary>

**D.** Unless `pass_filenames` is off.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does a commit message hook need?

- A) `stages: [commit-msg]` and installing that type
- B) A plain `pre-commit install` only
- C) A git server
- D) `always_run`

<details><summary>Answer</summary>

**A.** `default_install_hook_types` helps.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why repeat the checks in CI?

- A) It is not needed
- B) A local hook can be skipped or not installed
- C) CI is faster
- D) Hooks fail on Linux

<details><summary>Answer</summary>

**B.** Enforcement is server-side.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A secret was committed with `--no-verify`. What now?

- A) Enable the hook
- B) Nothing
- C) Revoke the secret
- D) Deleting the file is enough

<details><summary>Answer</summary>

**C.** It stays in history.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 A new hook is added; old violations:

- A) Fix themselves
- B) Break every commit
- C) Are ignored forever
- D) Show up only with `--all-files` or when a file changes

<details><summary>Answer</summary>

**D.** Changed files are checked.
→ [Expert theory](expert.en.md)

</details>
