---
title: "Quiz: partitioning and hashing"
lang: en
track: distributed-systems
kind: module
doc: quiz
slug: 12-partitioning-and-hashing
part: 3
tags: [partitioning, sharding, consistent-hashing, rendezvous-hashing, virtual-nodes, rebalancing, hot-key, range-partitioning]
status: draft
updated: 2026-12-28
---

# Quiz: partitioning and hashing

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does partitioning give that replication does not?

- A) lower network latency
- B) more capacity and write throughput
- C) copies for failures
- D) linearizability

<details><summary>Answer</summary>

**B.** Copies come from replication; partitioning by itself changes neither consistency nor network latency.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How many keys moved with `mod N`, 4→5 nodes?

- A) exactly half
- B) none
- C) about 80%
- D) about 20%

<details><summary>Answer</summary>

**C.** The remainders of division by 4 and by 5 coincide for only a fifth of the keys, so about 80% move. About 20% is the ring and rendezvous.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Where do keys move when a node joins the ring?

- A) evenly among all
- B) to the neighbour of the new node
- C) they stay
- D) only to the new node

<details><summary>Answer</summary>

**D.** A new node takes only the arcs before its points; nothing is shuffled between the old nodes.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What do virtual nodes even out?

- A) the sizes of the ring arcs
- B) network latency
- C) the request rate of one key
- D) value sizes

<details><summary>Answer</summary>

**A.** They affect how keys spread across nodes, not the popularity of a single key.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which scheme picks the node with the highest score?

- A) hash mod N
- B) rendezvous hashing
- C) consistent hashing
- D) range partitioning

<details><summary>Answer</summary>

**B.** Rendezvous scores all nodes; a ring looks up the next point.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 The price of splitting a hot key into sub-keys?

- A) lost writes
- B) no replication
- C) a read collects all sub-keys
- D) moving 80% of data

<details><summary>Answer</summary>

**C.** The value is spread out, so all parts must be read.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What happens with a time key and ranges?

- A) scans stop working
- B) the load becomes perfect
- C) keys get lost
- D) all fresh writes hit one partition

<details><summary>Answer</summary>

**D.** Fresh keys are greater than all earlier ones and land in the last range. Scans are in fact efficient.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why is timeout-driven auto-rebalancing dangerous?

- A) a slow node is taken for dead and copying adds load
- B) the hash function changes
- C) key order is lost
- D) replication switches off

<details><summary>Answer</summary>

**A.** A failure detector makes mistakes, and copying amplifies overload.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 The cost of finding the owner in rendezvous?

- A) O(N²)
- B) O(N) in the number of nodes
- C) O(1)
- D) O(log K) in the number of keys

<details><summary>Answer</summary>

**B.** Every node must be scored; the number of keys does not matter.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What matters when choosing replicas on a ring with vnodes?

- A) only the vnode number
- B) the key insertion order
- C) the physical nodes must differ
- D) neighbouring points are enough

<details><summary>Answer</summary>

**C.** Neighbouring points may belong to one machine — then the copies protect nothing.
→ [Expert](expert.en.md)

</details>
