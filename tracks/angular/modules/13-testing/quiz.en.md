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

## 1. 🟢 After `button.click()` the DOM check fails with the old value. What is missing?

- A) A second click
- B) `await fixture.whenStable()`
- C) `TestBed.resetTestingModule()`
- D) `vi.restoreAllMocks()`

<details><summary>Answer</summary>

**B.** The screen updates later.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How to replace a service in a test?

- A) Edit the original class
- B) Impossible
- C) With a provider in `configureTestingModule`
- D) Rewrite the import in the file

<details><summary>Answer</summary>

**C.** That is what DI gives.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 A component declares `providers: [Clock]`; the test replaces `Clock` at module level. What does it get?

- A) The fake
- B) An error
- C) `null`
- D) The real `Clock`

<details><summary>Answer</summary>

**D.** The nearest provider wins.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 Which provider order is right?

- A) `provideHttpClient()`, `provideHttpClientTesting()`
- B) `provideHttpClientTesting()`, `provideHttpClient()`
- C) Only `provideHttpClient()`
- D) Order does not matter

<details><summary>Answer</summary>

**A.** The testing one replaces the backend.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A service with an `effect`: when does it run in a test without a component?

- A) After `expect`
- B) After `TestBed.tick()`
- C) Immediately in the constructor
- D) Never

<details><summary>Answer</summary>

**B.** Effects are asynchronous.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How to test a 3-second `setTimeout`?

- A) `fakeAsync` without zone.js
- B) `TestBed.tick(3000)`
- C) `vi.useFakeTimers` and `advanceTimersByTime`
- D) By really waiting

<details><summary>Answer</summary>

**C.** Fast and deterministic.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 The main benefit of a component harness:

- A) Tests run in a browser
- B) No `TestBed` needed
- C) Generated assertions
- D) Only the harness knows the markup

<details><summary>Answer</summary>

**D.** Markup changes touch one class.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 What cannot be checked reliably in jsdom?

- A) Element sizes and positions
- B) Text in the DOM
- C) Attributes
- D) Output calls

<details><summary>Answer</summary>

**A.** There is no layout engine.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 How to see the `@loading` state of a `defer` block?

- A) Call `detectChanges` twice
- B) Render it by hand via `getDeferBlocks`
- C) Scroll the jsdom window
- D) Wait a second

<details><summary>Answer</summary>

**B.** The `Manual` behaviour.
→ [Expert theory](expert.en.md)

</details>
