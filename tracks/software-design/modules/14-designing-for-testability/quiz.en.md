---
title: "Quiz: designing for testability"
lang: en
track: software-design
kind: module
doc: quiz
slug: 14-designing-for-testability
part: 3
tags: [testability,test-double,seam,pure-function,functional-core,dependency-injection,stub,spy,mock]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Quiz: designing for testability

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is a seam?

- A) A kind of exception
- B) A point where behavior is replaced without changing code
- C) A place where code is split into files
- D) An error in a test

<details><summary>Answer</summary>

**B.** The simplest seam is a parameter.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Why does `DateTime.Now` in logic hinder a test?

- A) It is forbidden in tests
- B) It requires the network
- C) It is a hidden dependency: the result depends on when it runs
- D) It is too slow

<details><summary>Answer</summary>

**C.** The clock should be passed in from outside.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How does a stub differ from a spy?

- A) They are synonyms
- B) A spy returns an answer, a stub records
- C) A stub works only with a database
- D) A stub returns a given answer, a spy records calls

<details><summary>Answer</summary>

**D.** In the example the spy saw only the valid address.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What is a fake?

- A) A simplified working implementation, for example an in-memory repository
- B) A test that always passes
- C) A double with no behavior
- D) A copy of the production database

<details><summary>Answer</summary>

**A.** A fake checks the result and is resistant to implementation changes.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What should a test check?

- A) Variable names
- B) Behavior: the result and observable effects
- C) The order of calling private methods
- D) The number of lines of code

<details><summary>Answer</summary>

**B.** Checking implementation details breaks on refactoring.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What is a pure function?

- A) A function that returns no value
- B) A function that calls no other functions
- C) The result depends only on the arguments, with no side effects
- D) A function without arguments

<details><summary>Answer</summary>

**C.** It is tested without doubles.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does "functional core, imperative shell" mean?

- A) The core is written in a functional language
- B) The shell is a command line
- C) All code must be stateless
- D) Rules in pure functions, I/O in a thin shell at the edges

<details><summary>Answer</summary>

**D.** This way most of the logic is tested without doubles.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What should be replaced with doubles?

- A) The boundaries of the system: time, network, database
- B) Every one of your own classes
- C) Standard types like a list
- D) Pure logic

<details><summary>Answer</summary>

**A.** A double of an internal class ties the test to the implementation.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 How do a mock and a fake differ in robustness?

- A) A fake breaks more often
- B) A mock is fragile: it breaks on refactoring that does not change behavior; a fake is resistant
- C) A mock is more robust than a fake
- D) There is no difference

<details><summary>Answer</summary>

**B.** A mock fixes the expected sequence of calls.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 What does the test pyramid say?

- A) There should be no integration tests
- B) All tests should be end-to-end
- C) Many fast unit tests, fewer integration ones, few end-to-end
- D) End-to-end tests should be the most numerous

<details><summary>Answer</summary>

**C.** A balance of speed and coverage.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 What is wrong with the default parameter `now=datetime.now()`?

- A) Nothing: it is customary
- B) It causes a compilation error
- C) It works only in Python 2
- D) The value is computed once when the function is defined, time freezes

<details><summary>Answer</summary>

**D.** The function `datetime.now` must be passed without parentheses.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why can a test with a mock pass while the system is broken?

- A) A mock checks your idea of the dependency, not the real dependency
- B) Mocks do not execute code
- C) It is a framework bug
- D) It happens only in C#

<details><summary>Answer</summary>

**A.** Complement unit tests with integration ones.
→ [Expert theory](expert.en.md)

</details>
