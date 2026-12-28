---
title: "Quiz: Gateway and service discovery"
lang: en
track: microservices
kind: module
doc: quiz
slug: 05-gateway-and-discovery
part: 1
tags: [api-gateway, bff, service-discovery, load-balancing, health-checks]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Quiz: Gateway and service discovery

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does an API gateway do?

- A) Stores services' data
- B) Serves as a single entry point: routes requests and performs shared checks
- C) Replaces a broker
- D) Encrypts the database

<details><summary>Answer</summary>

**B.** The client addresses one URL, and the gateway routes requests and performs shared checks.

→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is a BFF?

- A) A message broker
- B) A gateway for a specific kind of client
- C) A database
- D) A protocol

<details><summary>Answer</summary>

**B.** A BFF assembles data for the screens of a specific client.

→ [Basics](basics.en.md)

</details>

## 3. 🟢 What happens to a registry record if the instance stops renewing it?

- A) It stays for ever
- B) It expires and disappears from the answer
- C) It is copied
- D) It blocks the registry

<details><summary>Answer</summary>

**B.** The record's lifetime is limited: without renewal (heartbeat) it disappears, and the dead instance gets no requests.

→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does a gateway usually do?

- [ ] A) Authentication
- [ ] B) Discount business rules
- [ ] C) Rate limiting
- [ ] D) Routing

<details><summary>Answer</summary>

**A, C, D.** Business rules in a gateway make it a new monolith.

→ [Basics](basics.en.md)

</details>

## 5. 🟡 How do liveness and readiness differ?

- A) They do not
- B) Liveness is "alive" (restart), readiness is "ready" (take out of rotation)
- C) Liveness is for databases, readiness for networks
- D) Readiness restarts the process

<details><summary>Answer</summary>

**B.** When readiness fails the instance is taken out of rotation but not restarted.

→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why is a liveness check with a database query dangerous?

- A) It is slow
- B) If the database is unavailable all instances are restarted at once
- C) It does not work in a container
- D) It breaks the format

<details><summary>Answer</summary>

**B.** A dependency failure becomes a full outage of the service.

→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is true about a gateway and a service mesh?

- [ ] A) The gateway handles client → system traffic
- [ ] B) The mesh handles service → service traffic
- [ ] C) The mesh fully replaces the gateway
- [ ] D) They complement each other

<details><summary>Answer</summary>

**A, B, D.**

→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Which solution suits instances of unequal power?

- A) Only random choice
- B) Load-aware balancing
- C) Only round robin
- D) One copy

<details><summary>Answer</summary>

**B.** With round robin the slow instance is overloaded.

→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Three instances, one four times slower. Why does the wait grow to hundreds of milliseconds under round-robin?

- A) The network is slow
- B) The slow instance gets a third of the flow and cannot cope, its queue grows
- C) A registry bug
- D) Little memory

<details><summary>Answer</summary>

**B.** The arrival rate at the slow instance is above its processing rate: the queue is unbounded.

→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why does a gateway turn into an enterprise bus over time and how to avoid it?

<details><summary>Answer</summary>

Transformations, joins and rules are added to it, and it becomes a bottleneck with a shared release cycle. Complex scenarios go into a separate aggregator service with an owner, and the gateway is kept thin.

→ [Expert](expert.en.md)

</details>
