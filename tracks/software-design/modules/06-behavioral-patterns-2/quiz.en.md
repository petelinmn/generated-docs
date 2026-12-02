---
title: "Quiz: behavioural patterns, part 2"
lang: en
track: software-design
kind: module
doc: quiz
slug: 06-behavioral-patterns-2
part: 2
tags: [gof,behavioral-patterns,iterator,chain-of-responsibility,mediator,memento,visitor,interpreter]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Quiz: behavioural patterns, part 2

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is Iterator for?

- A) Evaluating expressions
- B) Going over elements without knowing the collection's structure
- C) Copying a collection
- D) Saving an object's state

<details><summary>Answer</summary>

**B.** In C# it is `IEnumerable<T>` and `yield return`, in Python `__iter__` and generators.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does Chain of Responsibility do?

- A) Copies the request to all handlers at once
- B) Chooses a strategy by the request type
- C) Passes a request along a chain of handlers until someone handles it
- D) Creates a chain of objects with one owner

<details><summary>Answer</summary>

**C.** The sender does not know who will handle it; the order of links is part of the logic.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What problem does Mediator solve?

- A) A lack of memory with many objects
- B) A foreign class with no interface
- C) The impossibility of undoing an action
- D) "Everyone with everyone" links between interacting objects

<details><summary>Answer</summary>

**D.** Participants know only the mediator.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does Memento store?

- A) An immutable snapshot of an object's state
- B) Only the last performed action
- C) A reference to the mutable original
- D) A list of subscribers

<details><summary>Answer</summary>

**A.** A snapshot lets you restore the object later.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What does Interpreter describe?

- A) Broadcasting notifications
- B) Representing sentences of a language as a tree of objects and evaluating them
- C) Splitting text into tokens
- D) Traversing a collection

<details><summary>Answer</summary>

**B.** Turning text into a tree is the job of a parser, not of the pattern itself.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What happens in Python when an element is removed from a list during a `for` traversal?

- A) The element is visited twice
- B) The traversal restarts
- C) The next element is silently skipped
- D) A `RuntimeError` is raised

<details><summary>Answer</summary>

**C.** The elements shift while the iterator goes by index. A dictionary raises, but a list does not.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does C# throw when a `List<T>` is modified during `foreach`?

- A) `IndexOutOfRangeException`
- B) `NullReferenceException`
- C) Nothing: the traversal continues
- D) `InvalidOperationException`

<details><summary>Answer</summary>

**D.** The list keeps a version and checks it on every step.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How does Mediator differ from Observer?

- A) A mediator knows all participants and holds the logic; an Observer source does not know subscribers
- B) Observer is always synchronous, a mediator asynchronous
- C) A mediator uses no interfaces
- D) There is no difference

<details><summary>Answer</summary>

**A.** Both decouple participants but distribute knowledge differently.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 When is Visitor a bad choice?

- A) When the structure is a tree
- B) When element types are added often
- C) When new operations must be added
- D) When there is a single operation and it does not grow

<details><summary>Answer</summary>

**B.** Adding a type requires changing all visitors.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 What is better for rolling back a complex state that is hard to split into separate changes?

- A) Observer
- B) Chain of Responsibility
- C) Memento (a snapshot)
- D) Command with an inverse action

<details><summary>Answer</summary>

**C.** A snapshot stores the full state; a command suits simple changes.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 What will `functools.singledispatch` choose if there is no registered function for the argument's type?

- A) The alphabetically nearest function
- B) A function for `object` that always returns `None`
- C) A compile error occurs
- D) The base (unregistered) implementation, which in the example raises `TypeError`

<details><summary>Answer</summary>

**D.** The choice is by the type of the first argument with MRO taken into account, otherwise the base.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why is double dispatch needed for Visitor in C# but not in Python with `singledispatch`?

- A) In C# overloads are chosen by the static type, so the element must call `Visit(this)`; `singledispatch` chooses by the run-time type
- B) C# has no method overloading
- C) Python has no types
- D) It is the same, there is no difference

<details><summary>Answer</summary>

**A.** `Accept` restores the exact element type that would otherwise be lost behind an interface reference.
→ [Expert theory](expert.en.md)

</details>
