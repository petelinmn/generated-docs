---
title: "Quiz: hadolint"
lang: en
track: docker
kind: library
doc: quiz
slug: hadolint
part: 2
tags: [docker, hadolint, dockerfile, linting, best-practices]
versions: "hadolint 2.16.0 (docs only), Docker 29.6.1"
status: draft
updated: 2026-12-07
---

# Quiz: hadolint

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What checks the shell in `RUN`?

- A) Nothing
- B) ShellCheck
- C) BuildKit
- D) Python

<details><summary>Answer</summary>

**B.** Hence the `SC` rules.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is wrong with `FROM python:latest`?

- A) It cannot be pulled
- B) Nothing
- C) The content changes over time
- D) The tag does not exist

<details><summary>Answer</summary>

**C.** Builds are not reproducible.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What should copy local files?

- A) `ADD`
- B) `RUN cp`
- C) `VOLUME`
- D) `COPY`

<details><summary>Answer</summary>

**D.** `ADD` has surprising behaviour.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 What does `--failure-threshold error` change?

- A) Only the exit code
- B) Disables checks
- C) Fixes the file
- D) Changes the format

<details><summary>Answer</summary>

**A.** Findings are still reported.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `# hadolint ignore=DL3008` above a `RUN`:

- A) None
- B) That instruction only
- C) The whole file
- D) The whole project

<details><summary>Answer</summary>

**B.** `global` covers the file.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Which format suits code scanning?

- A) `gnu`
- B) `png`
- C) `sarif`
- D) `tty`

<details><summary>Answer</summary>

**C.** Platforms understand SARIF.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 `RUN curl … | sh` without pipefail, curl failed:

- A) Always fails
- B) curl retries
- C) The layer is cancelled
- D) The build may pass

<details><summary>Answer</summary>

**D.** The last command decides.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 `docker build --check` on a file with findings:

- A) Returns a non-zero code
- B) Always 0
- C) Builds the image
- D) Fixes the file

<details><summary>Answer</summary>

**A.** The runs show it.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 The cost of pinning apt package versions:

- A) None
- B) They need updating and old ones vanish
- C) Slower container start
- D) More layers

<details><summary>Answer</summary>

**B.** Repositories do not keep everything.
→ [Expert theory](expert.en.md)

</details>
