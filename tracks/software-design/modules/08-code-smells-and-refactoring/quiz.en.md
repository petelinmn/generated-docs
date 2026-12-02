---
title: "Quiz: code smells and refactoring"
lang: en
track: software-design
kind: module
doc: quiz
slug: 08-code-smells-and-refactoring
part: 2
tags: [code-smells,refactoring,characterization-test,extract-method,primitive-obsession,technical-debt]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Quiz: code smells and refactoring

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is refactoring?

- A) Optimizing speed at any cost
- B) Changing the structure of code without changing observable behaviour
- C) Adding new functionality
- D) Rewriting a module from scratch

<details><summary>Answer</summary>

**B.** It is done in small steps under test protection.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is a code smell?

- A) A run-time exception
- B) A security analyzer warning
- C) A superficial sign of a possible design problem
- D) A compilation error

<details><summary>Answer</summary>

**C.** It is a reason to look closer, not necessarily a bug.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which technique cures a long method?

- A) Inline Class
- B) Replace Primitive with Object
- C) Hide Delegate
- D) Extract Method

<details><summary>Answer</summary>

**D.** A fragment is extracted into a method with a telling name.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does "primitive obsession" mean?

- A) Using `string`, `decimal` and `int` where a domain concept exists
- B) Too many primitive types in the language
- C) A ban on using numbers in code
- D) Keeping all data in arrays

<details><summary>Answer</summary>

**A.** Cured with a value object (money, email, range).
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What must be done before refactoring?

- A) Add new features
- B) Pin the behaviour with tests
- C) Rewrite the code in a new language
- D) Delete all comments

<details><summary>Answer</summary>

**B.** Without tests you cannot know that behaviour is preserved.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What is a characterization test?

- A) A load test
- B) A UI test
- C) A test that pins the actual behaviour of existing code to notice when it changes
- D) A test that checks conformance to a specification

<details><summary>Answer</summary>

**C.** It is needed for safe refactoring of legacy code.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 The old function put 90 points into "B" (`> 90`). What to do during refactoring?

- A) Fix it to `>= 90` at once
- B) Remove the check
- C) Rewrite the function without tests
- D) Keep the behaviour and discuss and do the fix as a separate step

<details><summary>Answer</summary>

**D.** Refactoring does not change behaviour, even odd behaviour.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What happens when a loop is replaced with a lazy LINQ expression that has side effects?

- A) The side effects are deferred and repeated on every enumeration
- B) The side effects run exactly once immediately
- C) The expression will not compile
- D) The result will always be empty

<details><summary>Answer</summary>

**A.** Materialize the result (`ToList()`) if this matters.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What does the "two hats" rule mean?

- A) Have two repositories
- B) Do not mix adding features and refactoring in one step
- C) Work in pairs with two programmers
- D) Write two tests for every method

<details><summary>Answer</summary>

**B.** It is easier to find the cause if something breaks.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 When is it better to keep a `switch` on a type rather than replace it with polymorphism?

- A) When the language has no classes
- B) Never: `switch` is always a smell
- C) When there are few variants and they do not grow
- D) Always: `switch` beats polymorphism

<details><summary>Answer</summary>

**C.** Polymorphism is justified when variants multiply or each has its own behaviour.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Why do `(0.1 + 0.2) + 0.3` and `0.1 + (0.2 + 0.3)` give different results for `double`?

- A) The compiler parses parentheses incorrectly
- B) `double` cannot add fractions
- C) It is a bug only in Python
- D) Floating-point addition is not associative because of rounding

<details><summary>Answer</summary>

**D.** So "simplifying" such expressions without tests is dangerous; for money use `decimal`.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why can an automated IDE rename miss some usages?

- A) Names in strings (serialization, configuration, SQL) are invisible to the semantic model
- B) The IDE cannot work with several files
- C) A rename works only within one class
- D) The compiler forbids renaming public members

<details><summary>Answer</summary>

**A.** Such places are checked with a text search.
→ [Expert theory](expert.en.md)

</details>
