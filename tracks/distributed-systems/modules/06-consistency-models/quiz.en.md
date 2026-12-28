---
title: "Quiz: consistency models"
lang: en
track: distributed-systems
kind: module
doc: quiz
slug: 06-consistency-models
part: 2
tags: [consistency-models, linearizability, sequential-consistency, causal-consistency, eventual-consistency, read-your-writes, monotonic-reads, session-guarantees, jepsen]
status: draft
updated: 2026-12-28
---

# Quiz: consistency models

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which history is linearizable?

- A) a stale read after a completed write
- B) a read of a completed write
- C) new, then old
- D) writes in reverse order

<details><summary>Answer</summary>

**B.** H1. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What can be said about H2 (a stale read)?

- A) linearizable and sequentially consistent
- B) not sequential
- C) linearizable
- D) not linearizable but sequentially consistent

<details><summary>Answer</summary>

**D.** See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does causal delivery ensure?

- A) an effect is not visible before its cause
- B) only speed
- C) a random order
- D) no writes

<details><summary>Answer</summary>

**A.** The reply after the photo. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does eventual consistency give without a merge rule?

- A) always convergence
- B) linearizability
- C) possible permanent divergence
- D) a write failure

<details><summary>Answer</summary>

**C.** Without a merge rule the delivery order decides the result on each replica. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which is stronger: sequential or causal?

- A) causal
- B) they are equal
- C) sequential
- D) incomparable

<details><summary>Answer</summary>

**C.** The hierarchy. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does read-your-writes mean?

- A) a client sees its own writes
- B) everyone sees all writes
- C) reads are faster
- D) writes are globally ordered

<details><summary>Answer</summary>

**A.** See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Which model remains available under a partition and is the strongest of those?

- A) linearizability
- B) sequential
- C) eventual
- D) causal

<details><summary>Answer</summary>

**D.** ⚠️ From literature. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is needed for money operations?

- A) eventual consistency
- B) linearizability or serializable transactions
- C) only a cache
- D) only causal

<details><summary>Answer</summary>

**B.** See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What is monotonic reads?

- A) writes are ordered
- B) reads are faster
- C) a client's reads do not go back
- D) reads see all writes

<details><summary>Answer</summary>

**C.** See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 What does strict serializability combine?

- A) two quorums
- B) serializability and linearizability (real time)
- C) replication and sharding
- D) clocks and vectors

<details><summary>Answer</summary>

**B.** ⚠️ From literature. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 11. 🔴 What is true about composition?

- A) sequential composes, linearizable does not
- B) neither composes
- C) both compose
- D) linearizability is local (composes), sequential does not

<details><summary>Answer</summary>

**D.** ⚠️ From literature. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why is checking linearizability expensive?

- A) an NP-complete problem (searching for an order)
- B) clocks are needed
- C) a network is needed
- D) a disk is needed

<details><summary>Answer</summary>

**A.** ⚠️ From literature. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>
