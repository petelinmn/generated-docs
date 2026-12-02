---
title: "Quiz: patterns and language idioms"
lang: en
track: software-design
kind: module
doc: quiz
slug: 13-patterns-and-language-idioms
part: 3
tags: [design-patterns,idioms,first-class-functions,closure,decorator,iterator,generator,pattern-matching,strategy]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Quiz: patterns and language idioms

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is a convenient replacement for Strategy in Python?

- A) A metaclass
- B) A function passed as a parameter
- C) An abstract class with one subclass
- D) A global variable

<details><summary>Answer</summary>

**B.** A class without state and with one method is a function.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `functools.wraps` do?

- A) Makes the function asynchronous
- B) Caches the result
- C) Copies the name and docs of the original function onto the wrapper
- D) Speeds up the function call

<details><summary>Answer</summary>

**C.** `square.__name__` stayed `square`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does it mean that a generator is lazy?

- A) It runs in a separate thread
- B) It is slower than an ordinary function
- C) It keeps all elements in memory
- D) The body does not run until elements are requested

<details><summary>Answer</summary>

**D.** `created` was printed before `producing 0`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which C# construct gives a lazy sequence without an iterator class?

- A) `yield return`
- B) `lock`
- C) `checked`
- D) `unsafe`

<details><summary>Answer</summary>

**A.** The compiler builds the iterator class itself.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What is a closure?

- A) A private module variable
- B) A function that remembers variables from its enclosing scope
- C) A function without arguments
- D) A private method of a class

<details><summary>Answer</summary>

**B.** A closure replaces a class with one method and state.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 How does pattern matching replace Visitor?

- A) Lets you add types without changing code
- B) Requires a base class
- C) Handles the types of a closed set in one place without `Accept`
- D) Speeds up calls

<details><summary>Answer</summary>

**C.** A new type requires fixing every `switch`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What is the expression problem?

- A) An error during expression evaluation
- B) A problem with lambda syntax
- C) Running out of memory while computing
- D) It is hard to extend both types and operations equally easily

<details><summary>Answer</summary>

**D.** Polymorphism eases adding types, matching eases adding operations.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What plays the role of a Singleton in Python?

- A) A module: its code runs once on import
- B) The `__new__` class method, always
- C) The `id` function
- D) Only the `sys` module

<details><summary>Answer</summary>

**A.** A classic Singleton is almost never needed in Python.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 When is a class better than a function?

- A) Only in Python
- B) When there is state, several operations and an invariant
- C) Always: functions are bad
- D) Never: functions are better

<details><summary>Answer</summary>

**B.** A closure with mutable state is a class without a name.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 What gives Observer in C#?

- A) `record`
- B) `readonly`
- C) `event` and delegates
- D) `yield return`

<details><summary>Answer</summary>

**C.** Handlers are callables in a list.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 What does `[f() for f in [lambda: i for i in range(3)]]` print in Python?

- A) `[0, 1, 2]`
- B) `[0, 0, 0]`
- C) A `NameError`
- D) `[2, 2, 2]`

<details><summary>Answer</summary>

**D.** Lambdas capture the variable `i`, not its value; the fix is `lambda i=i: i`.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What happens when an exhausted generator is iterated again?

- A) It yields nothing: it is single-use
- B) It starts over
- C) It raises an exception on every call
- D) It returns the last element

<details><summary>Answer</summary>

**A.** Create the generator again or materialize the result into a list.
→ [Expert theory](expert.en.md)

</details>
