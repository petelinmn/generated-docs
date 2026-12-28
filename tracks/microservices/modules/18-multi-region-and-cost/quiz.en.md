---
title: "Quiz: Multiple regions and cost"
lang: en
track: microservices
kind: module
doc: quiz
slug: 18-multi-region-and-cost
part: 3
tags: [multi-region, replication, rpo-rto, active-active, finops, data-residency]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Quiz: Multiple regions and cost

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What do several regions give?

- A) Only a lower price
- B) Lower latency for remote users and surviving a region failure
- C) No replication
- D) A single database

<details><summary>Answer</summary>

**B.** The price is complexity and cost.

→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is active-active?

- A) One region serves, a second is on standby
- B) Regions serve traffic at the same time
- C) Two standbys
- D) One region

<details><summary>Answer</summary>

**B.**

→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is RPO?

- A) Recovery time
- B) The allowed data loss in time
- C) Database size
- D) The number of regions

<details><summary>Answer</summary>

**B.** Recovery time is RTO.

→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is true about asynchronous replication?

- [ ] A) A write is acknowledged without waiting for the remote copy
- [ ] B) The latest writes may be lost on failure
- [ ] C) It has no lag
- [ ] D) It is faster than synchronous

<details><summary>Answer</summary>

**A, B, D.**

→ [Basics](basics.en.md)

</details>

## 5. 🟡 How is split brain prevented?

- A) By caching
- B) By a quorum and a single leader
- C) By adding memory
- D) By retries

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What protects against a data centre failure more cheaply than a region?

- A) Availability zones within a region
- B) More nodes
- C) Fewer logs
- D) One node

<details><summary>Answer</summary>

**A.**

→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is data residency?

- A) Storage size
- B) A requirement to store data in particular regions or countries
- C) A database type
- D) An encryption method

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why does DNS slow switching on failure?

- A) DNS encrypts traffic
- B) Clients and resolvers cache records until the TTL expires
- C) DNS does not support regions
- D) DNS is slow

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why is "last write wins" dangerous in active-active?

- A) It is slow
- B) It silently loses one of the conflicting changes
- C) It encrypts
- D) It is expensive

<details><summary>Answer</summary>

**B.** Merge, CRDTs or tying ownership to a region are needed.

→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why must a standby region be tested with drills?

<details><summary>Answer</summary>

A standby that never took real traffic often cannot cope on failure: not enough capacity and limits, no warm caches and current configuration, hidden shared dependencies. The real RTO and RPO are visible only when tested.

→ [Expert](expert.en.md)

</details>
