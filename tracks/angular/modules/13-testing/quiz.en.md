---
title: "Quiz: 13 · Testing"
lang: en
track: angular
kind: module
doc: quiz
slug: 13-testing
part: 2
tags: [angular, testing, testbed, vitest]
versions: "Angular 22.3; Angular CDK 22; Vitest 5.1"
status: draft
updated: 2026-12-08
---

# Quiz: 13 · Testing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 The test runner of a new Angular 22 project:

- A) Mocha
- B) Vitest
- C) Karma
- D) Jest

<details><summary>Answer</summary>

**B.** The `ng test` default.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 After `button.click()` the DOM check fails with the old value. What is missing?

- A) `vi.restoreAllMocks()`
- B) A second click
- C) `await fixture.whenStable()`
- D) `TestBed.resetTestingModule()`

<details><summary>Answer</summary>

**C.** The screen updates later.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How to replace a service in a test?

- A) Rewrite the import in the file
- B) Edit the original class
- C) Impossible
- D) With a provider in `configureTestingModule`

<details><summary>Answer</summary>

**D.** That is what DI gives.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 A component declares `providers: [Clock]`; the test replaces `Clock` at module level. What does it get?

- A) The real `Clock`
- B) The fake
- C) An error
- D) `null`

<details><summary>Answer</summary>

**A.** The nearest provider wins.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Which provider order is right?

- A) Order does not matter
- B) `provideHttpClient()`, `provideHttpClientTesting()`
- C) `provideHttpClientTesting()`, `provideHttpClient()`
- D) Only `provideHttpClient()`

<details><summary>Answer</summary>

**B.** The testing one replaces the backend.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A service with an `effect`: when does it run in a test without a component?

- A) Never
- B) After `expect`
- C) After `TestBed.tick()`
- D) Immediately in the constructor

<details><summary>Answer</summary>

**C.** Effects are asynchronous.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How to test a 3-second `setTimeout`?

- A) By really waiting
- B) `fakeAsync` without zone.js
- C) `TestBed.tick(3000)`
- D) `vi.useFakeTimers` and `advanceTimersByTime`

<details><summary>Answer</summary>

**D.** Fast and deterministic.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 The main benefit of a component harness:

- A) Only the harness knows the markup
- B) Tests run in a browser
- C) No `TestBed` needed
- D) Generated assertions

<details><summary>Answer</summary>

**A.** Markup changes touch one class.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What cannot be checked reliably in jsdom?

- A) Output calls
- B) Element sizes and positions
- C) Text in the DOM
- D) Attributes

<details><summary>Answer</summary>

**B.** There is no layout engine.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 How to see the `@loading` state of a `defer` block?

- A) Wait a second
- B) Call `detectChanges` twice
- C) Render it by hand via `getDeferBlocks`
- D) Scroll the jsdom window

<details><summary>Answer</summary>

**C.** The `Manual` behaviour.
→ [Expert theory](expert.en.md)

</details>
