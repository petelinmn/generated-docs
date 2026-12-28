---
title: "Quiz: Microservices anti-patterns"
lang: en
track: microservices
kind: module
doc: quiz
slug: 17-antipatterns
part: 3
tags: [anti-patterns, distributed-monolith, nanoservices, chatty-services, shared-database, microservice-premium]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Quiz: Microservices anti-patterns

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a distributed monolith?

- A) A monolith in several regions
- B) Services that cannot be deployed independently
- C) A monolith with a cache
- D) A set of databases

<details><summary>Answer</summary>

**B.**

→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which is a sign of a distributed monolith?

- A) Independent releases
- B) A shared database and coordinated releases
- C) Many teams
- D) Metrics

<details><summary>Answer</summary>

**B.**

→ [Basics](basics.en.md)

</details>

## 3. 🟢 Why is chattiness dangerous?

- A) It is cheaper
- B) Latency accumulates and the chain's availability drops
- C) It cannot be tested
- D) It cannot be deployed

<details><summary>Answer</summary>

**B.**

→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is characteristic of nanoservices?

- [ ] A) Fixed costs for each service
- [ ] B) Chattiness
- [ ] C) Simple operation
- [ ] D) Many interfaces

<details><summary>Answer</summary>

**A, B, D.**

→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which metric helps to detect a distributed monolith?

- A) Image size
- B) The share of joint releases and change coupling
- C) Lines of code
- D) Language version

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why is a shared library with business logic a problem?

- A) It is slow
- B) Changing it requires releasing all consumers
- C) It encrypts data
- D) It cannot be tested

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How to break a dependency cycle?

- A) Add a cache
- B) Extract the common part, merge services or replace a dependency with events
- C) Add retries
- D) Restart

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is the microservice premium?

- A) A paid version
- B) The price of complexity that pays off only for a sufficiently complex system
- C) A discount
- D) A licence type

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why does replacing calls with messages not remove coupling?

- A) Messages are slow
- B) The logical dependency remains: changing an event breaks consumers
- C) The broker is unreliable
- D) mTLS is needed

<details><summary>Answer</summary>

**B.**

→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why is treating chattiness with caches and retries fighting the symptom?

<details><summary>Answer</summary>

They ease the pain but not the cause: if a scenario needs a dozen calls, the service boundary is drawn wrongly. Services should be merged or data aggregated.

→ [Expert](expert.en.md)

</details>
