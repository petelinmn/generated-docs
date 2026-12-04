---
title: "Quiz: GitLab CI/CD"
lang: en
track: cicd
kind: module
doc: quiz
slug: 12-gitlab-ci
part: 2
tags: [ci,cd,gitlab-ci,pipelines,rules,ci-components,review-apps]
versions: "GitLab CI/CD 19.x, GitLab Runner, python:3.12-slim, docker:29"
status: draft
updated: 2026-12-04
---

# Quiz: GitLab CI/CD

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How do jobs of one stage run?

- A) Only manually
- B) In parallel; the next stage waits for them to succeed
- C) One by one in file order
- D) In one container

<details><summary>Answer</summary>

**B.** Order between stages, parallelism inside.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 None of a job's `rules` matched. What happens?

- A) The pipeline fails
- B) The job becomes manual
- C) The job is not added to the pipeline
- D) The job runs with `on_success`

<details><summary>Answer</summary>

**C.** The first matching rule decides; no match — no job.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Why does a push to a branch with an open MR create two pipelines?

- A) A GitLab bug
- B) Because of `interruptible`
- C) Because of two runners
- D) A branch pipeline and an MR pipeline without `workflow:rules` to separate them

<details><summary>Answer</summary>

**D.** The template with `$CI_OPEN_MERGE_REQUESTS`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How do artifacts differ from a cache?

- A) Artifacts are guaranteed to pass to later stages; a cache is an optional speed-up
- B) Nothing
- C) The cache passes to later stages, artifacts do not
- D) Artifacts live forever

<details><summary>Answer</summary>

**A.** A cache may not be found.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 An MR pipeline from a feature branch does not see the `DEPLOY_KEY` variable. Likely reason?

- A) Variables are unavailable in MRs
- B) The variable is protected, and the branch is not
- C) The variable is masked
- D) `needs` is required

<details><summary>Answer</summary>

**B.** Protected — only protected branches and tags.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What does `needs: []` do?

- A) The job waits for all stages
- B) The job gets no variables
- C) The job starts right when the pipeline is created
- D) The job never runs

<details><summary>Answer</summary>

**C.** An empty dependency list.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How many jobs does `parallel:matrix` with `PYTHON_VERSION: [3.12, 3.13]` and `DB: [postgres, sqlite]` create?

- A) 2
- B) 1
- C) 8
- D) 4

<details><summary>Answer</summary>

**D.** All combinations, at most 200.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why `strategy: mirror` on a trigger job?

- A) So that the trigger job's status mirrors the child pipeline's status
- B) To mirror the repository
- C) To run the pipeline twice
- D) To copy variables

<details><summary>Answer</summary>

**A.** Without it the trigger succeeds right after the child pipeline is created.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 How do you insert a component input into its configuration?

- A) `%inputs.stage%`
- B) `$[[ inputs.stage ]]`
- C) `${{ inputs.stage }}`
- D) `$INPUT_STAGE`

<details><summary>Answer</summary>

**B.** `${{ }}` is GitHub Actions syntax.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 How do you remove a review app after the MR is merged?

- A) `resource_group`
- B) Delete `.gitlab-ci.yml`
- C) `on_stop` with a job that has `environment.action: stop`, and `auto_stop_in`
- D) `when: always` on deploy

<details><summary>Answer</summary>

**C.** GitLab runs the stop job when the branch is deleted or by timer.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 The `lint` job failed: `sh: 1: ruff: not found`, although ruff was installed in `test`. Why?

- A) ruff does not work in GitLab
- B) `needs: [test]` is needed
- C) `cache: policy: push` is needed
- D) Every job is a new container; installed tools do not carry over

<details><summary>Answer</summary>

**D.** Exit code 127 — command not found.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 A scheduled pipeline runs a job with `rules: - changes: [src/**/*]` every time. Why?

- A) Without a push event `changes` is always true; `compare_to` is needed
- B) The pattern is wrong
- C) Schedules ignore rules
- D) `when: never` is needed

<details><summary>Answer</summary>

**A.** The same for new branches, tags, manual runs.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 Can `rules` use a variable that a job wrote to a dotenv artifact?

- A) Only in `workflow:rules`
- B) No: rules are evaluated when the pipeline is created
- C) Yes, in the next stage
- D) Yes, through `needs`

<details><summary>Answer</summary>

**B.** Jobs have not run at that point yet.
→ [Expert theory](expert.en.md)

</details>
