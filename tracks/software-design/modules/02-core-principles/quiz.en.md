---
title: "Quiz: core principles"
lang: en
track: software-design
kind: module
doc: quiz
slug: 02-core-principles
part: 1
tags: [dry,kiss,yagni,law-of-demeter,tell-dont-ask,composition-over-inheritance,coupling,cohesion,grasp]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Quiz: core principles

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does DRY mean?

- A) Do not use inheritance
- B) Every piece of knowledge has a single authoritative representation
- C) Never write identical lines
- D) Make code as short as possible

<details><summary>Answer</summary>

**B.** DRY is about knowledge (a rule, a formula), not about matching text.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 The name length rule is written in two places and diverged (12 against 20). What is violated?

- A) YAGNI
- B) ISP
- C) DRY: one piece of knowledge is duplicated
- D) LSP

<details><summary>Answer</summary>

**C.** The rule must be moved to one place.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does YAGNI say?

- A) Implement everything in advance
- B) Do not write tests
- C) Never use interfaces
- D) Do not implement until needed

<details><summary>Answer</summary>

**D.** Flexibility "for growth" is a payment for a hypothesis.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which code violates the Law of Demeter?

- A) `order.Customer.Address.City.Name` in business logic
- B) `builder.Method("POST").Url("x").Build()`
- C) `items.Where(...).Select(...).ToList()`
- D) `this.Total()`

<details><summary>Answer</summary>

**A.** The caller knows the whole chain of structure; a builder and LINQ are not violations.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What is wrong with a public `Balance` setter with checks in the caller?

- A) It violates DRY by definition
- B) The invariant multiplies across callers: one forgot the check (balance −50)
- C) Setters are slow
- D) Setters are forbidden in C#

<details><summary>Answer</summary>

**B.** Tell, Don't Ask: the `TryWithdraw` method guards the invariant.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Why is composition better than inheritance for the duck's behaviour combinations?

- A) Inheritance is forbidden
- B) There is no polymorphism in composition
- C) A new combination is a new set of parts, not a new class
- D) Composition is faster

<details><summary>Answer</summary>

**C.** The "silent rocket" appeared without a new class.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What is the rule of three?

- A) Classes must not have more than three methods
- B) Every method is called three times
- C) Three layers in an architecture
- D) Tolerate two copies, extract the common part at the third

<details><summary>Answer</summary>

**D.** By the third case it is clear what is truly common; an early abstraction risks being wrong.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What characterises high cohesion?

- A) Everything inside a module belongs to one topic
- B) The module depends on many others
- C) The module has many lines
- D) The module has no public methods

<details><summary>Answer</summary>

**A.** Cohesion is unity inside, coupling is dependencies outward.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Which GRASP heuristic says "give the responsibility to whoever has the data"?

- A) Indirection
- B) Information Expert
- C) Pure Fabrication
- D) Creator

<details><summary>Answer</summary>

**B.** The account knows the balance, so it decides whether money can be withdrawn.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 One constant `12` for the name length and the number of months. Is that good DRY?

- A) Yes, less code
- B) No, because constants are forbidden
- C) No: they are different knowledge, and the constant binds them hidden
- D) Yes: the number is the same

<details><summary>Answer</summary>

**C.** DRY measures knowledge, not text.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 What to choose if KISS and OCP conflict?

- A) Always OCP
- B) Always KISS and never extend
- C) Toss a coin
- D) While there is one variant — the simple; introduce the extension point at the second variant

<details><summary>Answer</summary>

**D.** The principles are heuristics with a price: the history of changes decides.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why can removing duplication worsen a design?

- A) Shared code binds everyone who uses it and grows flags when requirements diverge
- B) Duplication is always useful
- C) Because shared code is always slower
- D) Because shared code cannot be tested

<details><summary>Answer</summary>

**A.** The stability of the shared knowledge must be assessed.
→ [Expert theory](expert.en.md)

</details>
