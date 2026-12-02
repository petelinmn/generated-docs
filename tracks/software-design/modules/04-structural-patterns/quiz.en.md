---
title: "Quiz: structural patterns"
lang: en
track: software-design
kind: module
doc: quiz
slug: 04-structural-patterns
part: 1
tags: [gof,structural-patterns,adapter,bridge,composite,decorator,facade,flyweight,proxy]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Quiz: structural patterns

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How many structural patterns are in the GoF catalogue?

- A) Three
- B) Seven
- C) Five
- D) Eleven

<details><summary>Answer</summary>

**B.** Creational 5, structural 7, behavioural 11 (23 in total).
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is Adapter for?

- A) Create a family of objects
- B) Hide a complex subsystem behind one method
- C) Bring the interface of an existing class to what the client expects
- D) Add behaviour while keeping the interface

<details><summary>Answer</summary>

**C.** An adapter usually wraps foreign code that cannot be changed.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What do a file and a folder share in Composite?

- A) A shared base class with data
- B) The same size
- C) A shared list of children
- D) A shared interface (for example `Size`), so the client does not tell them apart

<details><summary>Answer</summary>

**D.** A folder delegates the call to its children recursively.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does Facade do?

- A) Gives a simple entry to a complex subsystem without forbidding direct access to it
- B) Replaces the subsystem with one class, hiding it completely
- C) Copies the subsystem objects
- D) Adds behaviour to every method

<details><summary>Answer</summary>

**A.** A facade only delegates, while the subsystem remains accessible.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What does Flyweight share between objects?

- A) Database connections
- B) Immutable shared ("intrinsic") state
- C) All fields, including mutable ones
- D) Only methods

<details><summary>Answer</summary>

**B.** Unique ("extrinsic") state is kept outside.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 How does Decorator differ from Adapter?

- A) They are the same in structure and purpose
- B) A decorator creates objects, an adapter copies them
- C) A decorator keeps the interface and adds behaviour, an adapter changes the interface
- D) A decorator changes the interface, an adapter keeps it

<details><summary>Answer</summary>

**C.** The structure is similar (a wrapper), the intent and the interface differ.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which pair differs mostly by intent, not by structure?

- A) Composite and Flyweight
- B) Facade and Bridge
- C) Adapter and Singleton
- D) Decorator and Proxy

<details><summary>Answer</summary>

**D.** Both hold an object with the same interface: a decorator adds behaviour, a proxy controls access.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does the chain "10% discount, then a fixed fee of 5" print for a price of 100?

- A) 95.00
- B) 94.50
- C) 100.00
- D) 105.00

<details><summary>Answer</summary>

**A.** 100·0.9 + 5 = 95; the reverse order gives (100 + 5)·0.9 = 94.50.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What problem appears if the shared Flyweight object is mutable?

- A) The factory throws an exception
- B) A change through one owner is visible to all the others
- C) The object stops being created
- D) Memory use grows

<details><summary>Answer</summary>

**B.** That is why `record` or a `frozen` dataclass is used.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 When is Bridge justified?

- A) When an object must be copied
- B) When a class has one implementation variant
- C) When there are two independent axes of variants and subclasses for each combination would explode
- D) When a single instance is needed

<details><summary>Answer</summary>

**C.** A bridge separates the abstraction from the implementation, and the axes grow independently.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Why does `len(proxy)` fail on a Python proxy implemented only through `__getattr__`?

- A) `__getattr__` does not work with lists
- B) `len` requires inheriting from `list`
- C) A proxy cannot be called by built-in functions
- D) Special methods are looked up on the type, not the instance, so `__getattr__` is not called

<details><summary>Answer</summary>

**D.** `__len__` must be defined in the proxy class itself.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Which design for a composite makes calling `Add` on a leaf fail to compile?

- A) Declare child management only in the composite class ("safety")
- B) Declare `Add` in the shared interface and throw in the leaf
- C) Make the leaf a subclass of the composite class
- D) Keep children in a static list

<details><summary>Answer</summary>

**A.** This is the "transparency against safety" trade-off.
→ [Expert theory](expert.en.md)

</details>
