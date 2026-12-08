---
title: "Quiz: CI for a Python project"
lang: en
track: cicd
kind: recipe
doc: quiz
slug: ci-for-python-app
part: 2
tags: [cicd, github-actions, python, uv, pytest, ruff]
versions: "uv 0.13.13, Python 3.15 and 3.14, actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# Quiz: CI for a Python project

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `uv sync` do?

- A) Publishes the package
- B) Brings the environment in line with the project
- C) Pushes to git
- D) Runs tests

<details><summary>Answer</summary>

**B.** Installation from the lock file.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where does pytest belong?

- A) In `build-system`
- B) Nowhere
- C) In the `dev` dependency group
- D) In `dependencies`

<details><summary>Answer</summary>

**C.** Package users do not need it.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `ruff format --check` check?

- A) Types
- B) Tests
- C) Vulnerabilities
- D) Formatting without changing files

<details><summary>Answer</summary>

**D.** Meant for CI.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Why a Python matrix?

- A) To check every supported version
- B) To speed up one test
- C) To replace the lock
- D) For publishing

<details><summary>Answer</summary>

**A.** Behaviour differs.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 A dependency was added without `uv lock`; `--locked`:

- A) Skips tests
- B) Fails
- C) Installs silently
- D) Updates the lock

<details><summary>Answer</summary>

**B.** The lock must be current.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 And `--frozen`?

- A) Installs the new dependency
- B) Deletes the lock
- C) Installs the old lock, without the new dependency
- D) Also fails

<details><summary>Answer</summary>

**C.** Freshness is not checked.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does ruff's `--output-format github` give?

- A) Auto fixes
- B) A report on PyPI
- C) Nothing
- D) Annotations on the pull request

<details><summary>Answer</summary>

**D.** These are workflow commands.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why upload reports with `!cancelled()`?

- A) They matter most on failure
- B) It is faster
- C) Otherwise access is denied
- D) It is mandatory

<details><summary>Answer</summary>

**A.** The default condition is success.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 pytest collected no tests. The code:

- A) 2
- B) 5
- C) 0
- D) 1

<details><summary>Answer</summary>

**B.** A dedicated code.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does the PyPI publishing job need?

- A) `contents: write`
- B) A personal computer
- C) `id-token: write` and a Trusted Publisher
- D) A password in the repository

<details><summary>Answer</summary>

**C.** The token comes through OIDC.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Why are building and publishing separate?

- A) It is faster
- B) PyPI requires two workflows
- C) No reason
- D) Build code gets no publishing rights

<details><summary>Answer</summary>

**D.** Least privilege.
→ [Expert theory](expert.en.md)

</details>
