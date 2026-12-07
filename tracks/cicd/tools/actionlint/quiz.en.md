---
title: "Quiz: actionlint"
lang: en
track: cicd
kind: library
doc: quiz
slug: actionlint
part: 2
tags: [cicd, actionlint, github-actions, static-analysis, linting]
versions: "actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Quiz: actionlint

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Is GitHub access needed?

- A) Yes, always online
- B) No
- C) Yes, a token
- D) Only for private repositories

<details><summary>Answer</summary>

**B.** The analysis is static.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What exit code means findings?

- A) 100
- B) Always 0
- C) 1
- D) 0

<details><summary>Answer</summary>

**C.** CI fails.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What will actionlint catch?

- A) A wrong password in a secret
- B) A failing unit test
- C) A full runner disk
- D) `branch` instead of `branches`

<details><summary>Answer</summary>

**D.** It is a schema error.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 Why is `run: echo "${{ github.event.issue.title }}"` dangerous?

- A) The text becomes part of the script
- B) It floods the log
- C) It leaks a secret by itself
- D) Quotes make it safe

<details><summary>Answer</summary>

**A.** Substitution happens before the shell.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A job reads `needs.build.outputs.x` without `needs`:

- A) The value comes from a cache
- B) actionlint reports it
- C) It works
- D) GitHub adds the dependency

<details><summary>Answer</summary>

**B.** The `needs` context is empty.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How to declare the `gpu-large` label?

- A) With a workflow comment
- B) Impossible
- C) In `self-hosted-runner.labels` of the config
- D) In secrets

<details><summary>Answer</summary>

**C.** Otherwise the label is unknown.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `-oneline` do?

- A) Checks the first line
- B) Merges files
- C) Only the first error
- D) One line per error

<details><summary>Answer</summary>

**D.** Handy for programs.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A clean actionlint report means:

- A) No static errors were found
- B) The workflow will surely work
- C) Secrets are configured
- D) Tests will pass

<details><summary>Answer</summary>

**A.** Nothing is executed.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Why pin the version in CI?

- A) To disable expressions
- B) New checks will not break builds unexpectedly
- C) Old ones are faster
- D) GitHub requires it

<details><summary>Answer</summary>

**B.** Reproducibility.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 How to disable the shellcheck integration?

- A) Delete `run`
- B) It cannot be
- C) `-shellcheck=`
- D) `-no-shell`

<details><summary>Answer</summary>

**C.** An empty command name.
→ [Expert theory](expert.en.md)

</details>
