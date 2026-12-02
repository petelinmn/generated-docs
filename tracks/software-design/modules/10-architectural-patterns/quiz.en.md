---
title: "Quiz: architectural patterns"
lang: en
track: software-design
kind: module
doc: quiz
slug: 10-architectural-patterns
part: 2
tags: [layered-architecture,hexagonal-architecture,onion-architecture,clean-architecture,ports-and-adapters,dependency-rule]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Quiz: architectural patterns

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 In which direction do dependencies point in clean, onion and hexagonal architectures?

- A) In all directions equally
- B) Inward, towards the domain
- C) Outward, towards the database
- D) Top to bottom, as in layers

<details><summary>Answer</summary>

**B.** The domain knows nothing about the outer rings.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is a port in hexagonal architecture?

- A) A class that works with a database
- B) A configuration file
- C) An interface the core defines for communicating with the outside world
- D) A network port of the application

<details><summary>Answer</summary>

**C.** An adapter implements a port for a specific technology.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What is the main drawback of simple layered architecture?

- A) There are too few layers
- B) It cannot be tested
- C) It does not work with interfaces
- D) The business layer usually depends on the data layer

<details><summary>Answer</summary>

**D.** This prevents testing the domain without storage.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does an architecture test do?

- A) Checks the dependency rules between parts of the application by code
- B) Checks the speed of the application
- C) Measures code coverage
- D) Checks the look of the interface

<details><summary>Answer</summary>

**A.** In the example it found that the domain refers to infrastructure.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 For which application is simple layered architecture enough?

- A) Only for microservices
- B) A small one, mostly CRUD
- C) Any with a database
- D) Only for console utilities

<details><summary>Answer</summary>

**B.** Rings and ports are justified for a complex domain and many integrations.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 How does an incoming port differ from an outgoing one?

- A) The outside world defines an outgoing one
- B) There is no difference
- C) An incoming one is called by the outside world (a scenario), an outgoing one is called by the core (storage)
- D) An adapter implements an incoming one, the core an outgoing one

<details><summary>Answer</summary>

**C.** The core defines the interface in both cases.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What is a pass-through layer?

- A) The layer with the fastest code
- B) A layer that contains only interfaces
- C) The top layer of the application
- D) A layer that merely calls the lower one with no logic of its own

<details><summary>Answer</summary>

**D.** It is merged with a neighbour or filled with meaning.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why are models (entity, storage model, DTO) converted at the boundaries between rings?

- A) So that changes outside (a table, an API format) do not change the core
- B) To make the code shorter
- C) To speed up serialization
- D) The compiler requires it

<details><summary>Answer</summary>

**A.** The cost is mapping code; in small applications it is sometimes postponed.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 How should a port be named?

- A) It does not matter
- B) After the domain's need (`IOrderRepository`)
- C) After the technology (`ISqlOrders`)
- D) After the library name

<details><summary>Answer</summary>

**B.** A port that repeats a library API isolates nothing.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 Where to start migrating from layered architecture?

- A) With replacing the database
- B) With adding a new layer
- C) With inverting the dependency on storage: an interface in the business layer
- D) With rewriting the whole application

<details><summary>Answer</summary>

**C.** Every step separately and under test protection.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 A domain class is marked with ORM attributes. What does that mean for "clean" architecture?

- A) Nothing: attributes do not count as a dependency
- B) It improves the cleanliness of the architecture
- C) It is acceptable only in Python
- D) The domain effectively depends on infrastructure and there is no isolation

<details><summary>Answer</summary>

**D.** The direction of dependencies matters, not folder names.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why is the dependency rule called a rule of "source" dependencies?

- A) A call may go outward (use case → presenter) but in the source code the core depends only on its own interface
- B) Because it concerns only source files
- C) Because the compiler defines dependencies
- D) Because calls always go inward

<details><summary>Answer</summary>

**A.** Dependency inversion creates such an interface in the core.
→ [Expert theory](expert.en.md)

</details>
