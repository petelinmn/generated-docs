---
title: "Quiz: GitHub Actions basics"
lang: en
track: cicd
kind: module
doc: quiz
slug: 03-github-actions-basics
part: 1
tags: [github-actions,workflow,runner,ci,yaml,github-token]
versions: "GitHub Actions (actions/checkout@v7, setup-python@v7), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Quiz: GitHub Actions basics

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where must workflow files be?

- A) `ci/`
- B) `.github/workflows/`
- C) `.github/actions/`
- D) In the repository root

<details><summary>Answer</summary>

**B.** Elsewhere GitHub will not see them.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How do two jobs without `needs` run?

- A) Alphabetically
- B) Only the first one
- C) In parallel on different machines
- D) One after another on one machine

<details><summary>Answer</summary>

**C.** `act -l` showed both in stage 0.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Why are there no repository files in a job?

- A) There is no `runs-on`
- B) The runner is Windows
- C) `fetch-depth: 0` is needed
- D) There is no `actions/checkout` step

<details><summary>Answer</summary>

**D.** Without checkout the working folder is empty.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which `pull_request` activity types trigger a workflow by default?

- A) `opened`, `synchronize`, `reopened`
- B) All types
- C) Only `opened`
- D) `closed`

<details><summary>Answer</summary>

**A.** Others via `types`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 Why is there no Run workflow button for `workflow_dispatch` added in a feature branch?

- A) A self-hosted runner is needed
- B) The file must be in the default branch
- C) A `schedule` is needed
- D) Inputs are needed

<details><summary>Answer</summary>

**B.** The same applies to `schedule`.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 A step wrote `BUILD_MODE=release` to `$GITHUB_ENV`. When is the variable visible?

- A) In all jobs
- B) Only in `outputs`
- C) From the next step of the same job
- D) Immediately in this step

<details><summary>Answer</summary>

**C.** The first step printed `unset`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How does job `deploy` get the version from job `build`?

- A) `steps.ver.outputs.version`
- B) Through `GITHUB_ENV`
- C) There is no way
- D) `needs.build.outputs.version` with declared `outputs`

<details><summary>Answer</summary>

**D.** `steps` are visible only inside their own job.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Step 4 of 7 failed. Which steps run next?

- A) Only those with `if: failure()` or `always()`
- B) All
- C) None
- D) Only the last one

<details><summary>Answer</summary>

**A.** The implicit step condition is `success()`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What does `continue-on-error: true` on a step do?

- A) Skips the step
- B) The step failure does not fail the job
- C) Retries the step
- D) Hides the log

<details><summary>Answer</summary>

**B.** `step 3` ran after `exit 1`.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 How to hide a value computed at run time?

- A) `::debug::`
- B) `GITHUB_ENV`
- C) `::add-mask::value`
- D) `::group::`

<details><summary>Answer</summary>

**C.** The log showed `token is ***`.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Why does a step `false | echo hi` without `shell` succeed?

- A) GitHub ignores pipes
- B) `echo` always succeeds
- C) An act bug
- D) The default shell is `bash -e {0}` without `pipefail`

<details><summary>Answer</summary>

**D.** With `shell: bash` the step fails.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What does `echo ${{ matrix.v }}` print with `v: [3.10]`?

- A) `3.1`
- B) `3.10`
- C) A YAML error
- D) An empty string

<details><summary>Answer</summary>

**A.** YAML reads `3.10` as a number.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 What permissions does `GITHUB_TOKEN` have in a PR from a fork?

- A) Those of the fork owner
- B) Read-only, secrets are not passed
- C) Full
- D) There is no token

<details><summary>Answer</summary>

**B.** Protection against malicious PRs.
→ [Expert theory](expert.en.md)

</details>
