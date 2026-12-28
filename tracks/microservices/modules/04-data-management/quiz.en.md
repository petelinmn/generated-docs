---
title: "Quiz: Data in microservices"
lang: en
track: microservices
kind: module
doc: quiz
slug: 04-data-management
part: 1
tags: [data, database-per-service, api-composition, replication, eventual-consistency, cqrs]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Quiz: Data in microservices

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does "database per service" mean?

- A) Each service has its own physical server
- B) Data belongs to the service, and only it reads and writes it directly
- C) All services read a common database
- D) The database is kept on the client

<details><summary>Answer</summary>

**B.** A separate schema with closed permissions is enough; the point is the ban on direct access by other services.

→ [Basics](basics.en.md)

</details>

## 2. 🟢 What broke in the shared-database experiment?

- A) The network
- B) The orders report, when customers renamed a column
- C) The broker
- D) A timeout

<details><summary>Answer</summary>

**B.** The report used another's schema, and changing it broke the report with no change in the orders code.

→ [Basics](basics.en.md)

</details>

## 3. 🟢 For ten orders naive composition makes 10 calls to the customers service. How many calls does the batch version make?

- A) 10
- B) 3
- C) 1
- D) 0

<details><summary>Answer</summary>

**C.** One call with the set of unique identifiers.

→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is true about a data replica on events?

- [ ] A) Reads are local and fast
- [ ] B) The replica may lag
- [ ] C) The replica is always current
- [ ] D) Idempotent handlers are needed

<details><summary>Answer</summary>

**A, B, D.** The replica lags by the event delivery time.

→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is a golden source of data?

- A) The fastest server
- B) The service whose value is considered true for a fact
- C) A backup
- D) A broker

<details><summary>Answer</summary>

**B.** It excludes a conflict of two owners of one fact.

→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How to build reports over data of many services?

- A) By joins over working databases
- B) In a separate analytical store filled by events
- C) Through a shared cache
- D) Manually

<details><summary>Answer</summary>

**B.** Then reports do not load working services and schemas stay closed.

→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Which ways of initially loading a replica are acceptable?

- [ ] A) A snapshot plus events after it
- [ ] B) Replaying the event log
- [ ] C) Requests to the owner as needed
- [ ] D) Copying its database directly

<details><summary>Answer</summary>

**A, B, C.** Copying the database directly bypasses the contract.

→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is a view (read model) for?

- A) To encrypt data
- B) To assemble data of many services for a specific query
- C) To replace a broker
- D) To remove duplicates

<details><summary>Answer</summary>

**B.** It is filled by events and optimized for a screen or a report.

→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 An order event arrived before the customer replica learned about the customer. Which approach is wrong?

- A) Delay and retry
- B) Store a reference without data
- C) Assume order between different sources is guaranteed
- D) Ask the owner on a miss

<details><summary>Answer</summary>

**C.** Order between different sources is not guaranteed; the other options are acceptable.

→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why must a replica be rebuildable?

<details><summary>Answer</summary>

A handler bug or lost events leave the replica wrong with no visible error. Without a way to rebuild it (from a log or a snapshot plus events) the divergence stays for good.

→ [Expert](expert.en.md)

</details>
