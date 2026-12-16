---
title: "Quiz: testing fundamentals"
lang: en
track: testing
kind: module
doc: quiz
slug: 01-testing-basics
part: 1
tags: [testing, unit-testing, test-pyramid, arrange-act-assert, first-principles]
status: draft
updated: 2026-12-16
---

# Quiz: testing fundamentals

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does the first A in AAA mean?

- A) Arrange
- B) Assert
- C) Act
- D) Assume

<details><summary>Answer</summary>

**A.** Data is prepared first.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which tests should be the most numerous in the pyramid?

- A) Load
- B) Unit
- C) E2E
- D) Manual

<details><summary>Answer</summary>

**B.** They are fast and cheap.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How to check an expected exception in pytest?

- A) `pytest.skip`
- B) `print`
- C) `pytest.raises`
- D) `try` without `assert`

<details><summary>Answer</summary>

**C.** The test fails if there is no exception.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does a test without `assert` do if the code raises nothing?

- A) Fails
- B) Is skipped
- C) Gives a runner error
- D) Passes

<details><summary>Answer</summary>

**D.** There is nothing to check.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does 100% line coverage mean?

- A) All lines were executed
- B) There are no bugs
- C) All results are checked
- D) All inputs are tried

<details><summary>Answer</summary>

**A.** Coverage says nothing about checks.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why did the second test with a shared list fail?

- A) `len` counts from zero
- B) It sees the data of the first
- C) A wrong import
- D) pytest runs tests in parallel

<details><summary>Answer</summary>

**B.** Shared mutable state.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does xUnit v3 do between tests of one class?

- A) Restarts the process
- B) Clears static fields
- C) Creates a new instance
- D) Reuses the object

<details><summary>Answer</summary>

**C.** Static fields stay shared.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How to compare fractional results?

- A) `==` always
- B) `is`
- C) As strings
- D) `pytest.approx`

<details><summary>Answer</summary>

**D.** Binary arithmetic errors.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What can a set of tests not prove?

- A) The absence of bugs
- B) The presence of a bug
- C) That a particular case works
- D) That there is a regression

<details><summary>Answer</summary>

**A.** Only chosen inputs are checked.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why is computing the expected value with the same algorithm dangerous?

- A) AAA is broken
- B) The bug repeats on both sides
- C) The test gets slow
- D) It does not compile

<details><summary>Answer</summary>

**B.** The test confirms the code with itself.
→ [Expert](expert.en.md)

</details>
