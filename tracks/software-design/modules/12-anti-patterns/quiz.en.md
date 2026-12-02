---
title: "Quiz: anti-patterns"
lang: en
track: software-design
kind: module
doc: quiz
slug: 12-anti-patterns
part: 3
tags: [anti-pattern,god-object,anemic-model,service-locator,golden-hammer,over-engineering,inheritance,exception-handling]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Quiz: anti-patterns

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is an anti-pattern?

- A) An outdated pattern from the GoF book
- B) A repeated solution that looks useful but causes problems
- C) Any pattern you dislike
- D) A compilation error

<details><summary>Answer</summary>

**B.** An anti-pattern has a known cause of harm and a way to fix it.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is a God Object?

- A) The base class of the whole hierarchy
- B) A class with a very long name
- C) A class that knows and does too much
- D) A class that implements the Singleton pattern

<details><summary>Answer</summary>

**C.** It violates SRP: any change touches it.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What is the problem with an anemic model?

- A) It does not support inheritance
- B) It runs slower
- C) It does not compile without a database
- D) The rules live outside the data and invariants can be bypassed

<details><summary>Answer</summary>

**D.** The balance went negative in the example.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Why is inheriting `List` for a stack bad?

- A) List operations that break the stack's contract leak out
- B) `List` cannot be inherited
- C) The stack will be slower
- D) Inheritance is always forbidden

<details><summary>Answer</summary>

**A.** Composition shows only `Push`, `Pop` and `Count`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What is dangerous about an empty `catch`?

- A) It causes a memory leak
- B) A failure turns into a "normal" value and cannot be told from a real one
- C) It slows the program down
- D) It does not compile

<details><summary>Answer</summary>

**B.** `ParseSwallow("abc")` and `ParseSwallow("0")` returned the same value.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 Why is Service Locator considered an anti-pattern?

- A) It is forbidden in .NET
- B) It does not work with interfaces
- C) The dependencies are hidden and tests depend on global state
- D) It is slower than constructor injection

<details><summary>Answer</summary>

**C.** The acceptable place is the composition root.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What is the golden hammer?

- A) The fastest sorting algorithm
- B) A pattern for creating objects
- C) A profiling tool
- D) Applying one familiar tool to every task

<details><summary>Answer</summary>

**D.** A tool is chosen for the task and trade-offs are recorded.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What is over-engineering?

- A) Abstractions and flexibility that are not needed now
- B) Overly detailed comments
- C) Too many tests
- D) Using patterns at all

<details><summary>Answer</summary>

**A.** An abstraction is added when a second reason to change appears.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 When does a Singleton become an anti-pattern?

- A) When it is created lazily
- B) When it serves as a hidden global variable accessed directly
- C) When it has one instance
- D) When it is thread-safe

<details><summary>Answer</summary>

**B.** The "one instance" lifetime is better left to the injection container.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 How do you fix an anti-pattern safely?

- A) Disable the tests during refactoring
- B) Combine with adding new features
- C) Cover with tests and change in small steps, running the tests after each
- D) Rewrite the module from scratch in one commit

<details><summary>Answer</summary>

**C.** Refactoring and behavior change are not mixed in one commit.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Is an anemic model always evil?

- A) Yes: it violates all OOP principles
- B) Yes, and it is forbidden in .NET
- C) No, but only in Python
- D) No: for simple data without rules it is acceptable

<details><summary>Answer</summary>

**D.** The harm is where rules exist but live outside the data.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Where is a universal `catch` acceptable?

- A) In the application's top-level handler that logs and completes the request
- B) In every method "so it does not crash"
- C) Inside data-processing loops
- D) Nowhere, ever

<details><summary>Answer</summary>

**A.** The problem is swallowing an exception in the middle of logic.
→ [Expert theory](expert.en.md)

</details>
