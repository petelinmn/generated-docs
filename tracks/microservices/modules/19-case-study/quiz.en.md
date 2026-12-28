---
title: "Quiz: A whole-system walkthrough"
lang: en
track: microservices
kind: module
doc: quiz
slug: 19-case-study
part: 3
tags: [case-study, architecture, saga, outbox, idempotency, modular-monolith]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Quiz: A whole-system walkthrough

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does an idempotency key do?

- A) Encrypts the request
- B) A repeat with the same key returns the first result without a duplicate
- C) Speeds up the request
- D) Selects the service

<details><summary>Answer</summary>

**B.**

→ [Basics](basics.en.md)

</details>

## 2. 🟢 What happens when payment is declined in the end-to-end model?

- A) The order is confirmed
- B) A compensation runs: the stock reservation is released and the order rejected
- C) The stock does not change
- D) An event is published

<details><summary>Answer</summary>

**B.**

→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is the outbox for?

- A) For a cache
- B) So an event is not lost between the state write and publication
- C) For encryption
- D) For balancing

<details><summary>Answer</summary>

**B.**

→ [Basics](basics.en.md)

</details>

## 4. 🟢 Which patterns are needed for an operation across several services?

- [ ] A) A saga
- [ ] B) Idempotency
- [ ] C) Outbox
- [ ] D) A shared database

<details><summary>Answer</summary>

**A, B, C.**

→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is a sensible place to start the move?

- A) Straight to microservices
- B) A modular monolith and a platform
- C) Regions
- D) A mesh

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 When are microservices justified?

- A) Always
- B) Many teams, clear boundaries and a mature platform
- C) One team
- D) No platform

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What reveals wrong service boundaries?

- A) A high share of releases and changes touching several services or teams
- B) Few logs
- C) Much memory
- D) New language versions

<details><summary>Answer</summary>

**A.**

→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why does the client create the idempotency key?

- A) It is faster
- B) A repeat must carry the same key so the service recognises it
- C) The service cannot
- D) It is a broker requirement

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why is "consistency later" dangerous?

- A) It is expensive
- B) Duplicates and data loss are hard to fix after release
- C) No metrics
- D) No broker

<details><summary>Answer</summary>

**B.**

→ [Expert](expert.en.md)

</details>

## 10. 🔴 Explain why the microservice patterns form a chain rather than a set of independent techniques.

<details><summary>Answer</summary>

Each pattern answers a problem created by the previous decision: the network is unreliable → timeouts and retries → duplicates → idempotency; no shared transaction → sagas → reliable publication is needed → outbox; state is scattered → observability; many boundaries → contracts and compatible evolution.

→ [Expert](expert.en.md)

</details>
