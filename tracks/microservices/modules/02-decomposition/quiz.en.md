---
title: "Quiz: Decomposition"
lang: en
track: microservices
kind: module
doc: quiz
slug: 02-decomposition
part: 1
tags: [decomposition, bounded-context, business-capability, ddd, change-coupling]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Quiz: Decomposition

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which criterion is best for cutting a system into services?

- A) By technical layers (interface, logic, data)
- B) By tables: a service per table
- C) By business capabilities
- D) By programming languages

<details><summary>Answer</summary>

**C.** Capabilities are stable, and most operations stay inside a service. Layers (A) and tables (B) give network chains for every operation, language (D) has nothing to do with business boundaries.

→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is a bounded context?

- A) A limit on service size
- B) An area inside which terms and the model have one meaning
- C) A restriction of access rights
- D) A set of tables of one database

<details><summary>Answer</summary>

**B.** It is the boundary of a model: inside it "product" means one thing. The other options are different concepts.

→ [Basics](basics.en.md)

</details>

## 3. 🟢 In the shop example the cut by entities gave 12 services. How many of the eight operations were inside one service?

- A) 0
- B) 4
- C) 8
- D) 2

<details><summary>Answer</summary>

**A.** None: every operation touches at least two services. The cut by capabilities gave 4 of 8.

→ [Basics](basics.en.md)

</details>

## 4. 🟢 Select all signs of a nano-service

- [ ] A) The service is named by a noun and does only CRUD over a table
- [ ] B) Most operations pass through several services
- [ ] C) The service has one owning team and business operations inside
- [ ] D) Any business action requires calling five services

<details><summary>Answer</summary>

**A, B, D.** C describes a healthy service.

→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which subdomain kind does email sending belong to?

- A) Core
- B) Supporting
- C) Generic
- D) None

<details><summary>Answer</summary>

**C.** It is a generic function: the same for everyone, better to take ready.

→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Which relationship between contexts to choose when integrating with a legacy foreign system?

- A) Shared kernel
- B) Anti-corruption layer
- C) Partnership
- D) Always conformist

<details><summary>Answer</summary>

**B.** An anti-corruption layer translates the foreign model into yours and keeps its terms out. A shared kernel couples releases, a partnership needs shared plans.

→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Which are signs of a bad cut?

- [ ] A) Services often change together
- [ ] B) Two services reference each other
- [ ] C) Each service owns its data
- [ ] D) A service calls another on every request

<details><summary>Answer</summary>

**A, B, D.** C is a sign of a healthy boundary.

→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does event storming do?

- A) Loads the system with events
- B) Lays out domain events to find contexts
- C) Generates service code
- D) Tests a broker

<details><summary>Answer</summary>

**B.** It is a workshop with domain experts; boundaries are searched by a change of terms, owners and points of dispute.

→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Change coupling `catalog+search` shows 100 % from one change. Which conclusion is right?

- A) Merge the services at once
- B) The sample is too small: a threshold on the number of changes and period is needed
- C) The boundaries are perfect
- D) Delete the `search` service

<details><summary>Answer</summary>

**B.** With a single change 100 % means nothing. If the regularity is stable, then choose between merging and revisiting the contract.

→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why must boundaries be checked against the whole set of operations rather than changing entities one by one?

<details><summary>Answer</summary>

Moving one entity affects many operations: in the example moving `price` from the catalog to sales raised the average number of services per operation from 1.75 to 2.00 and cut internal operations from 4 to 2. The assessment is made on the whole set at once.

→ [Expert](expert.en.md)

</details>
