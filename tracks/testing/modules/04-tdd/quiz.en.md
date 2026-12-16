---
title: "Quiz: TDD"
lang: en
track: testing
kind: module
doc: quiz
slug: 04-tdd
part: 1
tags: [tdd, red-green-refactor, unit-testing, refactoring]
status: draft
updated: 2026-12-16
---

# Quiz: TDD

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 The order of TDD steps?

- A) Code, test, debug
- B) Red, green, refactor
- C) Green, red, refactor
- D) Refactor, red, green

<details><summary>Answer</summary>

**B.** A failing test comes first.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is written at the "green" step?

- A) More tests
- B) Documentation
- C) The simplest code that passes
- D) All the functionality

<details><summary>Answer</summary>

**C.** Generalisation comes with later tests.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 May a constant be returned at the first step?

- A) No, that is cheating
- B) Only in C#
- C) Only for strings
- D) Yes, it is the fake it technique

<details><summary>Answer</summary>

**D.** The next example forces generalisation.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 When is refactoring done?

- A) On green tests
- B) On red ones
- C) Before the first test
- D) Only before a release

<details><summary>Answer</summary>

**A.** Tests protect the changes.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What to do first with a bug?

- A) Raise coverage
- B) Reproduce it with a test
- C) Fix the code
- D) Delete the function

<details><summary>Answer</summary>

**B.** The test protects against a repeat.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 A test is green at once. What does it mean?

- A) A runner error
- B) A mock is needed
- C) It did not check new behaviour
- D) All is perfect

<details><summary>Answer</summary>

**C.** Check whether it can fail.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why a test list?

- A) For a report
- B) To write them all at once
- C) For CI
- D) Not to keep cases in your head

<details><summary>Answer</summary>

**D.** They are done one by one.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `split()` without an argument do?

- A) Splits on any whitespace without empty parts
- B) Splits on every space
- C) Splits on commas
- D) Nothing

<details><summary>Answer</summary>

**A.** It is the fix of the bug in the example.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What changes in refactoring?

- A) Requirements
- B) Structure, not behaviour
- C) Behaviour
- D) Expected values of tests

<details><summary>Answer</summary>

**B.** Otherwise it is a new feature.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Outside-in starts from…

- A) Utilities
- B) Deployment
- C) The outer behaviour
- D) The database

<details><summary>Answer</summary>

**C.** Inner parts are replaced and refined later.
→ [Expert](expert.en.md)

</details>
