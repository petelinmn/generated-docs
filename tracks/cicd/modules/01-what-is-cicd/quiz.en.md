---
title: "Quiz: What is CI/CD"
lang: en
track: cicd
kind: module
doc: quiz
slug: 01-what-is-cicd
part: 1
tags: [ci-cd,ci,continuous-delivery,continuous-deployment,pipeline,artifact,trunk-based-development]
versions: "GitHub Actions (actions/checkout@v7, setup-python@v7), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Quiz: What is CI/CD

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How does continuous delivery differ from continuous deployment?

- A) Deployment does not run tests
- B) In delivery the release is a manual decision, in deployment it is automatic
- C) Delivery is tests only, deployment is build only
- D) They are synonyms

<details><summary>Answer</summary>

**B.** Both practices require a green build.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What stops a pipeline?

- A) A linter warning in the log
- B) A long log
- C) A non-zero step exit code
- D) Any output to stderr

<details><summary>Answer</summary>

**C.** `0` is success, anything else is failure.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Why `set -euo pipefail` in a pipeline script?

- A) To speed up the script
- B) To hide output
- C) To enable debugging
- D) To stop at the first error, including errors in pipes

<details><summary>Answer</summary>

**D.** Otherwise an error in the middle goes unnoticed.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Where is a GitHub Actions pipeline stored?

- A) In `.github/workflows/*.yml` in the repository
- B) In the CI server settings
- C) In the wiki
- D) Only in the web UI

<details><summary>Answer</summary>

**A.** The pipeline is code and goes through review.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What is a build artifact?

- A) The runner configuration
- B) The build result: an archive, a package, an image
- C) The build log
- D) The source code

<details><summary>Answer</summary>

**B.** The artifact is promoted through environments.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 Why not rebuild the artifact for production?

- A) GitHub forbids it
- B) The cache breaks
- C) You get a different artifact than the one checked on staging
- D) It takes longer

<details><summary>Answer</summary>

**C.** The 'build once' principle.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How do jobs on different runners pass a file?

- A) Through a shared runner folder
- B) Through an environment variable
- C) They cannot
- D) Through an artifact: upload-artifact → download-artifact

<details><summary>Answer</summary>

**D.** Every job runs on a clean machine.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does a feature flag give in trunk-based development?

- A) Merging unfinished code without enabling it
- B) Disables CI
- C) Creates a branch
- D) Speeds up tests

<details><summary>Answer</summary>

**A.** Releasing is separated from enabling.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Which order of checks gives the fastest feedback?

- A) Order does not matter
- B) Linter → unit tests → integration → build → deployment
- C) Deployment → tests
- D) Integration → linter

<details><summary>Answer</summary>

**B.** Cheap first.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 Why did the first checksum version in the example fail?

- A) A wrong SHA
- B) No permissions
- C) `SHA256SUMS` recorded the path `dist/…` while the file was in the root
- D) act is broken

<details><summary>Answer</summary>

**C.** The fix is `cd dist` before `sha256sum`.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 A test failed but the job is green. A possible cause?

- A) The test is too fast
- B) The runner is Linux
- C) No cache
- D) The exit code is suppressed, e.g. by `|| true`

<details><summary>Answer</summary>

**D.** `continue-on-error` and a pipe without `pipefail` work the same way.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Locally on Windows a test passes, in CI on Linux — `FileNotFoundError`. The cause?

- A) Case in the file name
- B) Encoding
- C) Python version
- D) No network

<details><summary>Answer</summary>

**A.** Linux distinguishes `Data.txt` and `data.txt`.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 Why does a step in act see a file that is not in the commit?

- A) It is a Docker bug
- B) Checkout in act copies the working folder
- C) act runs git pull
- D) The file is in the GitHub cache

<details><summary>Answer</summary>

**B.** On GitHub the same step fails.
→ [Expert theory](expert.en.md)

</details>
