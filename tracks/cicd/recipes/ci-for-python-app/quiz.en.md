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
updated: 2026-12-07
---

# Quiz: CI for a Python project

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where does pytest belong?

- A) Nowhere
- B) In the `dev` dependency group
- C) In `dependencies`
- D) In `build-system`

<details><summary>Answer</summary>

**B.** Package users do not need it.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `ruff format --check` check?

- A) Tests
- B) Vulnerabilities
- C) Formatting without changing files
- D) Types

<details><summary>Answer</summary>

**C.** Meant for CI.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Why a Python matrix?

- A) To speed up one test
- B) To replace the lock
- C) For publishing
- D) To check every supported version

<details><summary>Answer</summary>

**D.** Behaviour differs.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 A dependency was added without `uv lock`; `--locked`:

- A) Fails
- B) Installs silently
- C) Updates the lock
- D) Skips tests

<details><summary>Answer</summary>

**A.** The lock must be current.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 And `--frozen`?

- A) Deletes the lock
- B) Installs the old lock, without the new dependency
- C) Also fails
- D) Installs the new dependency

<details><summary>Answer</summary>

**B.** Freshness is not checked.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does ruff's `--output-format github` give?

- A) A report on PyPI
- B) Nothing
- C) Annotations on the pull request
- D) Auto fixes

<details><summary>Answer</summary>

**C.** These are workflow commands.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why upload reports with `!cancelled()`?

- A) It is faster
- B) Otherwise access is denied
- C) It is mandatory
- D) They matter most on failure

<details><summary>Answer</summary>

**D.** The default condition is success.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 pytest collected no tests. The code:

- A) 5
- B) 0
- C) 1
- D) 2

<details><summary>Answer</summary>

**A.** A dedicated code.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What does the PyPI publishing job need?

- A) A personal computer
- B) `id-token: write` and a Trusted Publisher
- C) A password in the repository
- D) `contents: write`

<details><summary>Answer</summary>

**B.** The token comes through OIDC.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why are building and publishing separate?

- A) PyPI requires two workflows
- B) No reason
- C) Build code gets no publishing rights
- D) It is faster

<details><summary>Answer</summary>

**C.** Least privilege.
→ [Expert theory](expert.en.md)

</details>
