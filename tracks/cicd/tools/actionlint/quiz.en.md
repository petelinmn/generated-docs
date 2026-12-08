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
updated: 2026-12-08
---

# Quiz: actionlint

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does actionlint check without arguments?

- A) Nothing
- B) All workflows of the repository
- C) Only `ci.yml`
- D) Every YAML on disk

<details><summary>Answer</summary>

**B.** It looks for `.github/workflows`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Is GitHub access needed?

- A) Only for private repositories
- B) Yes, always online
- C) No
- D) Yes, a token

<details><summary>Answer</summary>

**C.** The analysis is static.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What exit code means findings?

- A) 0
- B) 100
- C) Always 0
- D) 1

<details><summary>Answer</summary>

**D.** CI fails.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What will actionlint catch?

- A) `branch` instead of `branches`
- B) A wrong password in a secret
- C) A failing unit test
- D) A full runner disk

<details><summary>Answer</summary>

**A.** It is a schema error.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Why is `run: echo "${{ github.event.issue.title }}"` dangerous?

- A) Quotes make it safe
- B) The text becomes part of the script
- C) It floods the log
- D) It leaks a secret by itself

<details><summary>Answer</summary>

**B.** Substitution happens before the shell.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A job reads `needs.build.outputs.x` without `needs`:

- A) GitHub adds the dependency
- B) The value comes from a cache
- C) actionlint reports it
- D) It works

<details><summary>Answer</summary>

**C.** The `needs` context is empty.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How to declare the `gpu-large` label?

- A) In secrets
- B) With a workflow comment
- C) Impossible
- D) In `self-hosted-runner.labels` of the config

<details><summary>Answer</summary>

**D.** Otherwise the label is unknown.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `-oneline` do?

- A) One line per error
- B) Checks the first line
- C) Merges files
- D) Only the first error

<details><summary>Answer</summary>

**A.** Handy for programs.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 A clean actionlint report means:

- A) Tests will pass
- B) No static errors were found
- C) The workflow will surely work
- D) Secrets are configured

<details><summary>Answer</summary>

**B.** Nothing is executed.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why pin the version in CI?

- A) GitHub requires it
- B) To disable expressions
- C) New checks will not break builds unexpectedly
- D) Old ones are faster

<details><summary>Answer</summary>

**C.** Reproducibility.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 How to disable the shellcheck integration?

- A) `-no-shell`
- B) Delete `run`
- C) It cannot be
- D) `-shellcheck=`

<details><summary>Answer</summary>

**D.** An empty command name.
→ [Expert theory](expert.en.md)

</details>
