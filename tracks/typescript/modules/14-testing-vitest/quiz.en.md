---
title: "Quiz: Testing: vitest"
lang: en
track: typescript
kind: module
doc: quiz
slug: 14-testing-vitest
part: 2
tags: [typescript,vitest,testing,mocking,coverage,type-testing,expect-type-of]
versions: "TypeScript 7.0.2, Node.js 24.15, vitest 5.1.2"
status: draft
updated: 2026-12-04
---

# Quiz: Testing: vitest

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which command runs the tests once and exits?

- A) `vitest init`
- B) `vitest run`
- C) `vitest`
- D) `vitest watch`

<details><summary>Answer</summary>

**B.** `vitest` without `run` stays in watch mode.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which extension is written in the import of the file under test `calc.ts` with `nodenext`?

- A) `./calc`
- B) `calc`
- C) `./calc.js`
- D) `./calc.ts`

<details><summary>Answer</summary>

**C.** The extension of the output file.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How to check an exception correctly?

- A) `expect(f()).toThrow()`
- B) `expect(f).toBe(Error)`
- C) `expect(f()).toBe(Error)`
- D) `expect(() => f()).toThrow()`

<details><summary>Answer</summary>

**D.** `f()` must be called inside the wrapper.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does the `-t adds` flag do?

- A) Runs the tests whose name matches the pattern
- B) Enables typing
- C) Measures time
- D) Runs tests one by one

<details><summary>Answer</summary>

**A.** The others are skipped.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does `expect({ a: 1, b: undefined }).toEqual({ a: 1 })` do?

- A) A warning, the test is skipped
- B) Passes
- C) Fails
- D) Throws a syntax error

<details><summary>Answer</summary>

**B.** `toStrictEqual` would fail.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Why does `vi.mock` work on imports written above it?

- A) It is a bug
- B) vitest restarts the file
- C) The call is hoisted to the top of the file
- D) Imports run lazily

<details><summary>Answer</summary>

**C.** Hoisting at transformation time.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What is needed to use `test` and `expect` without imports and without `tsc` errors?

- A) Only `globals: true`
- B) Only `types`
- C) Nothing
- D) `globals: true` and `types: ["vitest/globals"]`

<details><summary>Answer</summary>

**D.** Both the runtime and declarations for the compiler are needed.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What happens if you do not call `vi.useRealTimers()` after `vi.useFakeTimers()`?

- A) Other tests may get fake timers
- B) The test fails
- C) Timers come back by themselves
- D) Nothing

<details><summary>Answer</summary>

**A.** The state is not reset automatically.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Does vitest check types in normal mode?

- A) Only for `*.test.ts`
- B) No, it only erases them
- C) Yes, `strict`
- D) Only in `watch`

<details><summary>Answer</summary>

**B.** For types — `tsc` or `--typecheck`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What result does `it.fails("bug", () => { expect(1).toBe(2); })` give?

- A) The test is skipped
- B) A syntax error
- C) The test counts as passed (expected failure)
- D) The test fails

<details><summary>Answer</summary>

**C.** The failure is expected.
→ [Expert theory](expert.en.md)

</details>
