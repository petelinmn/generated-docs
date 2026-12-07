---
title: "Quiz: Trivy"
lang: en
track: kubernetes
kind: library
doc: quiz
slug: trivy
part: 2
tags: [trivy,security-scanning,vulnerabilities,misconfiguration,sbom]
versions: "Trivy (docs of the main branch)"
status: draft
updated: 2026-12-07
---

# Quiz: Trivy

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which command scans an image?

- A) `trivy check NAME`
- B) `trivy image NAME`
- C) `trivy scan NAME`
- D) `trivy docker NAME`

<details><summary>Answer</summary>

**B.** The subcommand sets the target type.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `trivy config` check?

- A) Performance
- B) The cluster network
- C) Misconfigurations in IaC and manifests
- D) Only package vulnerabilities

<details><summary>Answer</summary>

**C.** Vulnerabilities are `image` and `fs`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How to show only serious findings?

- A) `--level 4`
- B) `--only-bad`
- C) `--min HIGH`
- D) `--severity HIGH,CRITICAL`

<details><summary>Answer</summary>

**D.** The wanted levels are listed.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `trivy fs .` do?

- A) Scans project files including lock files
- B) Checks a cluster node's file system
- C) Formats a disk
- D) Builds an image

<details><summary>Answer</summary>

**A.** `fs` is a file target.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What happens in CI without `--exit-code` when CRITICAL findings exist?

- A) No report is created
- B) The step succeeds
- C) The step fails
- D) The image is deleted

<details><summary>Answer</summary>

**B.** The default exit code is 0.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Where are accepted exceptions declared?

- A) `.gitignore`
- B) `trivy.lock`
- C) `.trivyignore`
- D) `.dockerignore`

<details><summary>Answer</summary>

**C.** With a justification comment.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `--ignore-unfixed` do?

- A) Fixes them
- B) Lowers severity
- C) Disables secret checks
- D) Hides vulnerabilities with no fix

<details><summary>Answer</summary>

**D.** The risk remains.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Why does the same image give different reports on different days?

- A) The vulnerability database is updated
- B) The image changes by itself
- C) Scanner randomness
- D) Docker changes

<details><summary>Answer</summary>

**A.** The database is updated regularly.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What does "0 findings" mean for a static binary in `scratch`?

- A) The image is empty
- B) Little to analyse, not a safety guarantee
- C) The image is completely safe
- D) Trivy is broken

<details><summary>Answer</summary>

**B.** There is no package database.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A secret is added in layer 2 and removed in layer 3. Is it accessible?

- A) Only to root
- B) Only until the first run
- C) Yes, in layer 2
- D) No

<details><summary>Answer</summary>

**C.** Layers are immutable.
→ [Expert theory](expert.en.md)

</details>
