---
title: "Quiz: Performance and monorepos"
lang: en
track: cicd
kind: module
doc: quiz
slug: 17-performance-and-monorepos
part: 3
tags: [ci,github-actions,ci-performance,caching,monorepo,test-sharding,flaky-tests]
versions: "GitHub Actions, actions/cache@v6, act 0.2, Python 3.13"
status: draft
updated: 2026-12-04
---

# Quiz: Performance and monorepos

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Jobs: build 6 min; unit 8 (needs build); e2e 15 (needs build). How long does the pipeline take?

- A) 14 min
- B) 21 min
- C) 29 min
- D) 15 min

<details><summary>Answer</summary>

**B.** The critical path is build → e2e.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 In the same pipeline unit was sped up to 2 minutes. How long now?

- A) 8 min
- B) 23 min
- C) 21 min
- D) 15 min

<details><summary>Answer</summary>

**C.** unit is not on the critical path.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `concurrency` with `cancel-in-progress: true` give in a PR?

- A) Runs jobs in parallel
- B) Caches results
- C) Retries failed jobs
- D) Cancels the run for an old commit when a new one arrives

<details><summary>Answer</summary>

**D.** Saves minutes and waiting.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 A workflow with `paths: [docs/**]` is required in branch protection. A PR changes only `src/`. What happens?

- A) The check is Pending, merging is blocked
- B) The check passes
- C) The workflow runs
- D) The check fails

<details><summary>Answer</summary>

**A.** A skipped workflow creates no check.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 How long is a cache that is not accessed kept by default?

- A) Forever
- B) 7 days
- C) 24 hours
- D) 30 days

<details><summary>Answer</summary>

**B.** Plus the 10 GB limit per repository.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 Dependencies: api → core, web → api. `core` changed. What is affected?

- A) core and api
- B) Everything including docs
- C) core, api, web
- D) Only core

<details><summary>Answer</summary>

**C.** Dependents — transitively.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why does the aggregate job `ci-ok` need `if: always()`?

- A) So that it runs first
- B) So that the cache is saved
- C) It is not needed
- D) Otherwise, when test fails, it is skipped, and skipped counts as success

<details><summary>Answer</summary>

**D.** Check `needs.*.result`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Test files of 210, 180, 95, 90, 60 s. Why is splitting by count bad?

- A) Long files may land in one shard, the slowest sets the time
- B) It is forbidden
- C) The tests will fail
- D) It is not bad

<details><summary>Answer</summary>

**A.** Split by time.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 A test passes alone and fails after another test. The likely cause?

- A) Lack of memory
- B) Shared state between tests
- C) A slow runner
- D) The pip cache

<details><summary>Answer</summary>

**B.** `setUp` with a known state.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 Why `fetch-depth: 0` in a job that computes affected packages?

- A) For speed
- B) It is not needed
- C) `git diff base...HEAD` needs history up to the common ancestor
- D) For the cache

<details><summary>Answer</summary>

**C.** By default one commit is cloned.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 A workflow runs only on `pull_request` and saves a cache. Why do new PRs always miss?

- A) The key is too long
- B) The cache is removed after an hour
- C) `lookup-only` is needed
- D) A PR cache is not available to other PRs; main never saved a cache

<details><summary>Answer</summary>

**D.** Save from main.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Can a cache under an existing key be overwritten?

- A) No, a new key is needed
- B) Yes, always
- C) Yes, with `fail-on-cache-miss`
- D) Only in main

<details><summary>Answer</summary>

**A.** Entries are immutable.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 A PR changes 5000 files, the matching file is not in the first 3000. A workflow with `paths`?

- A) Runs twice
- B) Does not run
- C) Always runs
- D) Fails with an error

<details><summary>Answer</summary>

**B.** The diff limit is 3000 files.
→ [Expert theory](expert.en.md)

</details>
