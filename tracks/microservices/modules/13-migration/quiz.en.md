---
title: "Quiz: Migrating from a monolith"
lang: en
track: microservices
kind: module
doc: quiz
slug: 13-migration
part: 3
tags: [migration, strangler-fig, anti-corruption-layer, branch-by-abstraction, shadow-mode, monolith]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Quiz: Migrating from a monolith

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does the facade do in strangler fig?

- A) Stores data
- B) Routes requests to the monolith or a new service by route
- C) Encrypts traffic
- D) Builds images

<details><summary>Answer</summary>

**B.** Switching a route is instant and rollbackable.

→ [Basics](basics.en.md)

</details>

## 2. 🟢 Why is a big rewrite from scratch dangerous?

- A) It is not
- B) Value only at the end, hidden rules are lost, rollback is almost impossible
- C) Too fast
- D) Flags are needed

<details><summary>Answer</summary>

**B.**

→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is an anti-corruption layer?

- A) An antivirus
- B) A translator between the old and new models
- C) A balancer
- D) A store

<details><summary>Answer</summary>

**B.** Knowledge of the old format is concentrated in one place.

→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is true about shadow mode?

- [ ] A) The new code receives real requests
- [ ] B) The new code's result is returned to the user
- [ ] C) Differences from the old are recorded
- [ ] D) The new code's side effects are disabled

<details><summary>Answer</summary>

**A, C, D.** The user gets the old implementation's result.

→ [Basics](basics.en.md)

</details>

## 5. 🟡 Where is it better to start the extraction?

- A) With the core of the business
- B) With a part with clear boundaries that benefits from independent release
- C) With the most tangled part
- D) With the database

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What is done before switching writes to the new service?

- A) Delete the monolith
- B) Reconcile the answers of both data copies
- C) Disable monitoring
- D) Change the language

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How to organise a dual write correctly?

- A) Two independent writes
- B) One source of truth, the others receive data by events (outbox)
- C) Do nothing
- D) Through a shared cache

<details><summary>Answer</summary>

**B.** Otherwise the systems diverge.

→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is wrong with extracting "by tables"?

- A) It is too fast
- B) It produces reference-data services and distributed joins
- C) It cannot be tested
- D) A service mesh is needed

<details><summary>Answer</summary>

**B.** Business capabilities are extracted with their data.

→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What is needed for a migration to really finish?

- A) Start the new service
- B) Decommission the old code and data by criteria and a deadline
- C) Nothing
- D) Buy a licence

<details><summary>Answer</summary>

**B.** Otherwise the costs of two systems remain.

→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why does shadow mode find errors that tests do not?

<details><summary>Answer</summary>

It compares implementations on real requests and data, while the hidden rules of the old system (roundings, order, exceptions) are rarely described in tests and specifications.

→ [Expert](expert.en.md)

</details>
