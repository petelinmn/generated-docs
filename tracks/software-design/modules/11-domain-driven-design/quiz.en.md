---
title: "Quiz: domain-driven design"
lang: en
track: software-design
kind: module
doc: quiz
slug: 11-domain-driven-design
part: 3
tags: [ddd,domain-driven-design,entity,value-object,aggregate,domain-event,bounded-context,ubiquitous-language]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Quiz: domain-driven design

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How does a value object differ from an entity?

- A) There is no difference
- B) A value object is defined by values and is immutable; an entity by identity
- C) A value object is stored in the database, an entity is not
- D) An entity is immutable, a value object is mutable

<details><summary>Answer</summary>

**B.** Five euros equal five euros; a customer stays the same after a rename.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is an aggregate?

- A) A database table
- B) A set of independent services
- C) A group of objects that change together, with a root that protects invariants
- D) Any collection of objects

<details><summary>Answer</summary>

**C.** Changes are made only through the root.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What is a bounded context?

- A) A limit on class size
- B) An access restriction
- C) A separate database
- D) A boundary inside which the model and terms are unambiguous

<details><summary>Answer</summary>

**D.** A "product" in sales and in shipping are different models.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How is a domain event named?

- A) In the past tense: `OrderPlaced`
- B) In the imperative: `PlaceOrder`
- C) After a table name
- D) Arbitrarily

<details><summary>Answer</summary>

**A.** An event is a fact that has already happened.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 When is DDD justified?

- A) Only for high-load systems
- B) When business logic is complex and has many rules
- C) For any application with a database
- D) Only for microservices

<details><summary>Answer</summary>

**B.** For simple CRUD it adds needless layers.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 How should an aggregate reference another aggregate?

- A) Through a global variable
- B) Through a shared base class
- C) By identifier
- D) By a direct reference to the object

<details><summary>Answer</summary>

**C.** This keeps aggregates small and independent.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What consistency is there between two aggregates?

- A) Immediate, in one transaction
- B) Consistency is not needed
- C) Only through a shared table
- D) Eventual, through domain events

<details><summary>Answer</summary>

**D.** The rule "one transaction — one aggregate".
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does an anti-corruption layer do?

- A) Translates a foreign model into your own at the boundary of contexts
- B) Encrypts data between contexts
- C) Replaces the database
- D) Caches requests

<details><summary>Answer</summary>

**A.** The model of one context does not "leak" into another.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 In which subdomain is full DDD worth applying?

- A) In all equally
- B) In the core
- C) In a supporting one
- D) In a generic one

<details><summary>Answer</summary>

**B.** Generic tasks (payments, mail) are usually bought.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 How does a domain service differ from an application service?

- A) They are synonyms
- B) An application service contains domain rules
- C) A domain one contains domain rules outside entities; an application service coordinates a scenario and a transaction
- D) A domain one works with the database, an application one with the UI

<details><summary>Answer</summary>

**C.** An application service holds no domain rules.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Why can't a `dataclass` with `eq=True` without `frozen` be put into a `set`?

- A) A `set` accepts only numbers and strings
- B) A `dataclass` does not support comparison
- C) It is a limitation of version 3.15 only
- D) Python disables `__hash__`: a mutable object with equality by values is unsafe as a key

<details><summary>Answer</summary>

**D.** `frozen=True` makes the class hashable.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What happens if a dictionary key is modified after it was added?

- A) Its hash changes and a lookup does not find the entry
- B) The dictionary automatically updates the entry
- C) An exception is raised on the change
- D) Nothing: the lookup works as before

<details><summary>Answer</summary>

**A.** That is why keys and value objects must be immutable.
→ [Expert theory](expert.en.md)

</details>
