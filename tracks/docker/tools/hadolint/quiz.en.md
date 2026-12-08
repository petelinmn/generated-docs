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
updated: 2026-12-08
---

# Quiz: hadolint

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Does hadolint need to build the image?

- A) Only in CI
- B) No
- C) Yes
- D) Only for `RUN`

<details><summary>Answer</summary>

**B.** The analysis is static.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What checks the shell in `RUN`?

- A) Python
- B) Nothing
- C) ShellCheck
- D) BuildKit

<details><summary>Answer</summary>

**C.** Hence the `SC` rules.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What is wrong with `FROM python:latest`?

- A) The tag does not exist
- B) It cannot be pulled
- C) Nothing
- D) The content changes over time

<details><summary>Answer</summary>

**D.** Builds are not reproducible.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What should copy local files?

- A) `COPY`
- B) `ADD`
- C) `RUN cp`
- D) `VOLUME`

<details><summary>Answer</summary>

**A.** `ADD` has surprising behaviour.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does `--failure-threshold error` change?

- A) Changes the format
- B) Only the exit code
- C) Disables checks
- D) Fixes the file

<details><summary>Answer</summary>

**B.** Findings are still reported.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `# hadolint ignore=DL3008` above a `RUN`:

- A) The whole project
- B) None
- C) That instruction only
- D) The whole file

<details><summary>Answer</summary>

**C.** `global` covers the file.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which format suits code scanning?

- A) `tty`
- B) `gnu`
- C) `png`
- D) `sarif`

<details><summary>Answer</summary>

**D.** Platforms understand SARIF.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `RUN curl … | sh` without pipefail, curl failed:

- A) The build may pass
- B) Always fails
- C) curl retries
- D) The layer is cancelled

<details><summary>Answer</summary>

**A.** The last command decides.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `docker build --check` on a file with findings:

- A) Fixes the file
- B) Returns a non-zero code
- C) Always 0
- D) Builds the image

<details><summary>Answer</summary>

**B.** The runs show it.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 The cost of pinning apt package versions:

- A) More layers
- B) None
- C) They need updating and old ones vanish
- D) Slower container start

<details><summary>Answer</summary>

**C.** Repositories do not keep everything.
→ [Expert theory](expert.en.md)

</details>
