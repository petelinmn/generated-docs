---
title: "Quiz: creational patterns"
lang: en
track: software-design
kind: module
doc: quiz
slug: 03-creational-patterns
part: 1
tags: [gof,creational-patterns,singleton,factory-method,abstract-factory,builder,prototype]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Quiz: creational patterns

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How many creational patterns are in the GoF catalogue?

- A) Eleven
- B) Five
- C) Three
- D) Seven

<details><summary>Answer</summary>

**B.** Creational 5, structural 7, behavioural 11 (23 in total).
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does Factory Method do?

- A) Copies a ready object
- B) Guarantees one instance
- C) A subclass decides which product to create, while the algorithm stays in the base
- D) Creates a family of products

<details><summary>Answer</summary>

**C.** It is a special case of Template Method.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What is Abstract Factory for?

- A) Creating a single instance
- B) Copying objects
- C) Assembling an object step by step
- D) Creating a matching family of products (a light or dark theme)

<details><summary>Answer</summary>

**D.** The client does not know concrete classes, so families are not mixed.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What happens when you edit a shallow copy with a nested list?

- A) The list is shared with the original: the original changes too
- B) The original does not change
- C) The list is copied automatically
- D) An exception is raised

<details><summary>Answer</summary>

**A.** In the example `original.tags` became `[draft, shared?]`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 How do you make a lazy Singleton thread safe in C#?

- A) Keep the instance in a `List<T>`
- B) Use `Lazy<T>` or a static initialiser
- C) Check `if (_instance == null)` without a lock
- D) Make the class `static` and drop the constructor

<details><summary>Answer</summary>

**B.** `Lazy<T>` is thread safe by default.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Why is "one instance in a container" better than the classic Singleton?

- A) It needs no constructor
- B) It creates more instances
- C) No global access: the dependency is visible and can be substituted in tests
- D) It is faster

<details><summary>Answer</summary>

**C.** The "exactly one" requirement stays, the hidden dependency goes.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 When is a Builder justified rather than excessive?

- A) Three parameters with no checks
- B) Exactly one object must be created
- C) The object cannot be copied
- D) Step-by-step assembly with validation across parameters and an immutable result

<details><summary>Answer</summary>

**D.** For simple data an initialiser or kwargs is enough.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `copy.deepcopy` do in Python?

- A) Copies nested objects recursively
- B) Copies only the top level
- C) Creates a reference to the same object
- D) Serialises the object to JSON

<details><summary>Answer</summary>

**A.** Editing a deep copy does not affect the original.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Why is `ICloneable` not recommended in public APIs?

- A) It forbids inheritance
- B) It does not define whether the copy is deep or shallow
- C) It is obsolete and removed from .NET
- D) It works only with structs

<details><summary>Answer</summary>

**B.** Explicit `DeepCopy` and `ShallowCopy` methods are better.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 A factory `dict` registry received an unknown key. What is right to do?

- A) Silently create a default object
- B) Terminate the program
- C) Throw a clear exception naming the key
- D) Return `null`

<details><summary>Answer</summary>

**C.** In the example: "unknown format 'xml'".
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Why does Singleton violate SRP?

- A) It has many methods
- B) It has no constructor
- C) It is too fast
- D) The class solves its task and is also responsible for its own uniqueness

<details><summary>Answer</summary>

**D.** A container should control the number of instances.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why is Factory Method linked to Template Method?

- A) The skeleton of the algorithm is in the base, creating the product is an abstract step
- B) Both create a single instance
- C) Both copy objects
- D) They are the same pattern under different names

<details><summary>Answer</summary>

**A.** Factory Method is a Template Method whose varying step is creation.
→ [Expert theory](expert.en.md)

</details>
