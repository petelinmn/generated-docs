---
title: "Quiz: vitest"
lang: en
track: typescript
kind: library
doc: quiz
slug: vitest
part: 2
tags: [vitest,testing,test-runner,mocks,typescript]
versions: "vitest 5.1.2, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Quiz: vitest

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `vitest run` do?

- A) Coverage
- B) A single run, then exit
- C) Watch mode
- D) Only types

<details><summary>Answer</summary>

**B.** Suited for CI.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How do you run tests whose name contains `adds`?

- A) `adds.ts`
- B) `--grep-file`
- C) `-t adds`
- D) `--only adds`

<details><summary>Answer</summary>

**C.** The others are skipped.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does the word after `run` (`vitest run calc`) do?

- A) Chooses the reporter
- B) Sets the project
- C) Turns on coverage
- D) Filters files by a path substring

<details><summary>Answer</summary>

**D.** Verified in the basics.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What happens to a test file outside `include`?

- A) It will not run
- B) It runs with a warning
- C) An error
- D) It runs last

<details><summary>Answer</summary>

**A.** It is silently ignored.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 How do you declare the type of a custom matcher?

- A) `as any`
- B) Augment `Matchers` through `declare module "vitest"`
- C) Nothing is needed
- D) Import from jest

<details><summary>Answer</summary>

**B.** Otherwise `tsc` reports an error.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Why is `vi.unstubAllEnvs` needed in `afterEach`?

- A) Turns on globals
- B) Creates mocks
- C) Restores the environment between tests
- D) Speeds tests up

<details><summary>Answer</summary>

**C.** Otherwise the value leaks.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What are `projects` for?

- A) A package manager
- B) Parallel threads
- C) Coverage
- D) Named test sets with their own configuration

<details><summary>Answer</summary>

**D.** One is run with `--project`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Does vitest check types at run time?

- A) No, types are erased
- B) Yes
- C) Only `strict`
- D) Only in CI

<details><summary>Answer</summary>

**A.** Use `tsc --noEmit`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 When do `setupFiles` run?

- A) Never
- B) Before every test file
- C) Once per run
- D) After all tests

<details><summary>Answer</summary>

**B.** For one-time preparation use `globalSetup`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why is `vitest` without `run` dangerous in CI?

- A) It does not read the config
- B) It always fails
- C) It stays in watch mode and does not exit
- D) It skips tests

<details><summary>Answer</summary>

**C.** The job hangs.
→ [Expert theory](expert.en.md)

</details>
