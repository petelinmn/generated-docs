---
title: "Quiz: Workflow syntax"
lang: en
track: cicd
kind: module
doc: quiz
slug: 05-workflow-syntax
part: 1
tags: [github-actions,expressions,contexts,concurrency,path-filters,workflow]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Quiz: Workflow syntax

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `LEVEL` is set at the workflow, job and step level. What does the step see?

- A) A duplicate error
- B) The step-level value
- C) The workflow-level value
- D) The job-level value

<details><summary>Answer</summary>

**B.** The closest level wins: `LEVEL=step`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which quotes are used for strings in expressions?

- A) Any
- B) Backticks
- C) Only single
- D) Only double

<details><summary>Answer</summary>

**C.** Double quotes in an expression are an error.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does accessing the missing property `github.event.foo` return?

- A) A run error
- B) `null` with a warning
- C) `false`
- D) An empty string

<details><summary>Answer</summary>

**D.** A missing property is an empty string.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Can `branches` and `branches-ignore` be set for one event?

- A) No, use `branches` with `!` patterns
- B) Yes, both apply
- C) Yes, `branches-ignore` wins
- D) Only for tags

<details><summary>Answer</summary>

**A.** The documentation forbids combining them.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What does `${{ join(fromJSON('[1, 2, 3]'), '+') }}` print?

- A) `1,2,3`
- B) `1+2+3`
- C) `6`
- D) `[1, 2, 3]`

<details><summary>Answer</summary>

**B.** `join` joins elements with a separator.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 With `--input dry-run=false` (boolean), does a step with `if: github.event.inputs.dry-run` run?

- A) A type error
- B) Only in act
- C) Yes: it holds the string `'false'`, which is truthy
- D) No: the value is `false`

<details><summary>Answer</summary>

**C.** Use `inputs.dry-run`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `test` failed. Which condition runs `report`, but not when the run is cancelled?

- A) `needs.test.result == 'failure'`
- B) `success()`
- C) No condition is needed
- D) `${{ !cancelled() }}`

<details><summary>Answer</summary>

**D.** Without a status function the implicit `success()` applies.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What is wrong with `paths-ignore: ['**.md']` for a required check?

- A) A PR with only `.md` will wait for the check in Pending
- B) The check turns green without running
- C) The workflow fails
- D) Nothing

<details><summary>Answer</summary>

**A.** A skipped workflow does not create a check.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What does `concurrency` without `cancel-in-progress` do when three runs arrive in a row?

- A) All three in parallel
- B) The first runs, the second pending one is cancelled, the third waits
- C) All three run in turn
- D) The first one is cancelled

<details><summary>Answer</summary>

**B.** By default `queue: single` — one pending.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 How to pass a computed list of shards to a matrix?

- A) A matrix cannot be dynamic
- B) Through an artifact
- C) JSON in `$GITHUB_OUTPUT` → `outputs` → `fromJSON(needs.plan.outputs.shards)`
- D) Through `GITHUB_ENV`

<details><summary>Answer</summary>

**C.** The `Pipeline` example gave three shards.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 What does the `Empty string in the ternary idiom` step from the Pitfall example print?

- A) `suffix=[]`
- B) `suffix=[true]`
- C) An expression error
- D) `suffix=[fallback]`

<details><summary>Answer</summary>

**D.** `''` is falsy, so the right operand becomes the result.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why does `if: !cancelled()` not work?

- A) In YAML `!` is a tag, the value becomes empty
- B) There is no `cancelled` function
- C) Negation is forbidden
- D) `always()` is needed

<details><summary>Answer</summary>

**A.** actionlint: `string should not be empty`.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 Why does actionlint complain about `if: matrix.os == 'linux'` on a job?

- A) An actionlint bug
- B) A job condition is evaluated before the matrix is expanded
- C) `matrix` cannot be compared with a string
- D) `${{ }}` is needed

<details><summary>Answer</summary>

**B.** In `jobs.<id>.if` `github`, `needs`, `vars`, `inputs` are available.
→ [Expert theory](expert.en.md)

</details>
