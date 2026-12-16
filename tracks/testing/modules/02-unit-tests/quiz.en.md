---
title: "Quiz: unit tests"
lang: en
track: testing
kind: module
doc: quiz
slug: 02-unit-tests
part: 1
tags: [unit-testing, pytest, xunit, parametrized-tests, fixtures]
status: draft
updated: 2026-12-16
---

# Quiz: unit tests

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How many tests does a function with three sets in `parametrize` give?

- A) One
- B) Six
- C) Zero
- D) Three

<details><summary>Answer</summary>

**D.** Every set is a separate test.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How does a test get a fixture in pytest?

- A) By the parameter name
- B) With `import`
- C) Through inheritance
- D) By calling `new`

<details><summary>Answer</summary>

**A.** The parameter name matches the fixture name.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 The counterpart of `parametrize` in xUnit?

- A) `[Collection]`
- B) `[Theory]`
- C) `[Fact]`
- D) `[Trait]`

<details><summary>Answer</summary>

**B.** `InlineData` and `MemberData` give the data.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `tmp_path` give?

- A) The home folder
- B) An environment variable
- C) A temporary folder of the test
- D) The project path

<details><summary>Answer</summary>

**C.** Every test has its own folder.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does `yield` do in a fixture?

- A) Makes the test asynchronous
- B) Repeats the test
- C) Skips the test
- D) Separates setup and teardown

<details><summary>Answer</summary>

**D.** The code after `yield` is the teardown.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 The default `scope`?

- A) `function`
- B) `module`
- C) `session`
- D) `class`

<details><summary>Answer</summary>

**A.** A new object for every test.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 When are `monkeypatch` changes undone?

- A) Only on success
- B) After the test
- C) After the whole run
- D) Never

<details><summary>Answer</summary>

**B.** Cleanup is automatic.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 One object for all tests of a class in xUnit?

- A) `[Theory]`
- B) `[Trait]`
- C) `IClassFixture<T>`
- D) A class field

<details><summary>Answer</summary>

**C.** A field is created anew.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Which xUnit tests run in parallel?

- A) All in one class
- B) None
- C) Only `Theory`
- D) Those of different collections

<details><summary>Answer</summary>

**D.** Inside a collection they run in turn.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Can a `session` fixture depend on a `function` fixture?

- A) No
- B) Yes
- C) Only with `yield`
- D) Only in `conftest.py`

<details><summary>Answer</summary>

**A.** pytest reports a scope mismatch.
→ [Expert](expert.en.md)

</details>
