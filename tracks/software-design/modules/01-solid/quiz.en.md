---
title: "Quiz: SOLID"
lang: en
track: software-design
kind: module
doc: quiz
slug: 01-solid
part: 1
tags: [solid,srp,ocp,lsp,isp,dip,design-principles]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Quiz: SOLID

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does "S" in SOLID stand for?

- A) Stateless service: a service with no state
- B) Single responsibility: a class has one reason to change
- C) Single instance: a class has one instance
- D) Simple structure: a simple structure

<details><summary>Answer</summary>

**B.** A "reason to change" is a source of requirements (an actor), not a number of methods.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How should a new kind of discount be added under OCP?

- A) By copying the calculator
- B) By making all fields public
- C) As a new class or function, without changing the calculator
- D) By adding a branch to the existing `switch`

<details><summary>Answer</summary>

**C.** The calculator is closed for modification and open for extension.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Why does `Square : Rectangle` with mutable sides violate LSP?

- A) A square cannot be a rectangle in geometry
- B) Inheritance is forbidden by C# rules
- C) Because of the parameterless constructor
- D) Code correct for `Rectangle` breaks on `Square` (50 against 25)

<details><summary>Answer</summary>

**D.** The expectation is broken: the sides are independent.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which symptom points to an ISP violation?

- A) An implementation throws `NotSupportedException` in interface methods
- B) The interface has too few methods
- C) The class has no interface
- D) A method is called through a base type reference

<details><summary>Answer</summary>

**A.** A fat interface forces a class to "pretend".
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Which contract change in a subclass violates LSP?

- A) Preserving an invariant
- B) Strengthening a precondition (accepts less than the base)
- C) Weakening a precondition
- D) Strengthening a postcondition

<details><summary>Answer</summary>

**B.** `PdfStorage`, accepting only `*.pdf`, broke the caller.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What happened in C# on `Animal[] a = new Cat[2]; a[0] = new Dog();`?

- A) The element was silently replaced
- B) The array became `Dog[]`
- C) It compiled and failed with `ArrayTypeMismatchException`
- D) It did not compile

<details><summary>Answer</summary>

**C.** Arrays are unsafely covariant; `IReadOnlyList<out T>` is safe.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `Protocol` do in Python?

- A) Forbids creating objects at run time
- B) Forces inheriting from a base class
- C) Switches on a DI container
- D) Describes a shape for a static checker without requiring inheritance

<details><summary>Answer</summary>

**D.** The mismatch is found by `mypy`, not by the interpreter.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Where should the `IMessageSender` interface live under DIP?

- A) Next to its consumer (the orders module)
- B) Next to the SMTP implementation
- C) In a separate library with no dependencies
- D) In the database

<details><summary>Answer</summary>

**A.** The high level owns the abstraction, otherwise the dependency is just hidden.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 How does dependency injection (DI) differ from dependency inversion (DIP)?

- A) DIP is a DI container
- B) DI is a technique for passing dependencies, DIP is a principle of dependency direction
- C) They are the same
- D) DI is a GoF pattern, DIP is a programming language

<details><summary>Answer</summary>

**B.** You can inject dependencies without inverting their direction.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 A class with ten methods, all changed at the accounting department's request. Is SRP violated?

- A) Yes: it must be split per method
- B) It cannot be determined without code
- C) No: one reason to change (one actor)
- D) Yes: too many methods

<details><summary>Answer</summary>

**C.** SRP is defined by sources of requirements, not size.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Every class got an interface lying next to its implementation, but tests still need a real database. What is wrong?

- A) Too few interfaces
- B) A different DI container is needed
- C) The tests are written in another language
- D) Concrete classes are created inside the logic: the dependency is not inverted

<details><summary>Answer</summary>

**D.** DIP is about direction and ownership of the abstraction, not the number of interfaces.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 When is it better not to apply SOLID?

- A) When there is no pain from change: a script, a prototype, a single variant
- B) Never: always apply them
- C) Only in Python
- D) Only in multithreaded code

<details><summary>Answer</summary>

**A.** Principles are heuristics for lowering the cost of change.
→ [Expert theory](expert.en.md)

</details>
