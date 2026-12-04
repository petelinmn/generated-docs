---
title: "Quiz: Build and test in CI"
lang: en
track: cicd
kind: module
doc: quiz
slug: 04-build-and-test
part: 1
tags: [ci,github-actions,matrix,caching,artifacts,test-reports,pytest]
versions: "GitHub Actions (setup-python@v7, cache@v6, upload-artifact@v7, download-artifact@v8), Python 3.12–3.14, pytest 9.2, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Quiz: Build and test in CI

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How many jobs does the matrix `os: [ubuntu-latest, windows-latest]`, `python: ["3.12", "3.13"]` create?

- A) 8
- B) 4
- C) 2
- D) 1

<details><summary>Answer</summary>

**B.** The Cartesian product 2 × 2.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Why does the report upload step need `if: always()`?

- A) To speed up the upload
- B) Without it no artifact is ever created
- C) So the report is saved even when tests fail
- D) So the step runs first

<details><summary>Answer</summary>

**C.** After a failed step the rest are skipped unless they have a condition.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which of these is an artifact, not a cache?

- A) The pip download cache
- B) NuGet packages between runs
- C) The downloaded Python in the toolcache
- D) The JUnit report of a particular run

<details><summary>Answer</summary>

**D.** An artifact is a run's result, a cache speeds up future runs.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Why are versions quoted in a matrix?

- A) YAML reads `3.10` as the number 3.1
- B) GitHub requires it for all values
- C) Otherwise the matrix does not expand
- D) For sorting jobs

<details><summary>Answer</summary>

**A.** A gotcha from module 03.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What does `timeout-minutes: 15` on a job give?

- A) Each step is limited to 15 seconds
- B) A hung job stops after 15 minutes instead of 360
- C) The job starts after 15 minutes
- D) The cache lives 15 minutes

<details><summary>Answer</summary>

**B.** The default is 360 minutes.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 A matrix `python: ["3.12", "3.13"]` and `include: [{python: "3.14"}]`. How many jobs?

- A) 4
- B) 6
- C) 3
- D) 2

<details><summary>Answer</summary>

**C.** `3.14` would overwrite an original value — so it is a new combination.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What happens to other matrix jobs when one fails if `fail-fast` is not set?

- A) They keep running
- B) They are restarted
- C) They are paused
- D) In-progress and queued ones are cancelled

<details><summary>Answer</summary>

**D.** The default is `fail-fast: true`; act does not reproduce it.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 The cache was restored via `restore-keys`. What is `cache-hit`?

- A) `false`
- B) `true`
- C) An empty string
- D) The key name

<details><summary>Answer</summary>

**A.** The third run: `cache-hit=false`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 The key `deps-Linux-<hash>` already exists, the job changed files in `path`. What happens to the entry?

- A) A duplicate is created
- B) It is not overwritten: saving is skipped
- C) It is overwritten at the end of the job
- D) It is deleted

<details><summary>Answer</summary>

**B.** `Cache hit occurred on the primary key …, not saving cache.`
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 How to pass the built `dist/` from job `build` to job `verify`?

- A) Files are visible automatically
- B) Through `GITHUB_ENV`
- C) `upload-artifact` in build, `download-artifact` in verify with `needs: build`
- D) Through `outputs`

<details><summary>Answer</summary>

**C.** Jobs run on different machines.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Why does the condition `cache-hit == 'false'` not fire in the first run?

- A) A cache is always found
- B) The comparison is case-sensitive
- C) `cache-hit` is a number
- D) On a full miss `cache-hit` is empty

<details><summary>Answer</summary>

**D.** That is why `!= 'true'` is used.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 A matrix job fails on `upload-artifact@v7` with an error about an existing artifact. The cause?

- A) One artifact name in all matrix jobs
- B) `retention-days` is not set
- C) There is no `checkout`
- D) The 10 GB limit is exceeded

<details><summary>Answer</summary>

**A.** Since v4 artifacts are immutable.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 A cache was saved on branch `feature-a`. Where can it be restored?

- A) Everywhere after 7 days
- B) Only in `feature-a` runs
- C) In `main` and all branches
- D) In the sibling `feature-c`

<details><summary>Answer</summary>

**B.** The current branch, the default branch and the PR base are available, but not child or sibling branches.
→ [Expert theory](expert.en.md)

</details>
