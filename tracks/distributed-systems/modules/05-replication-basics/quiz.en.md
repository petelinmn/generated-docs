---
title: "Quiz: replication basics"
lang: en
track: distributed-systems
kind: module
doc: quiz
slug: 05-replication-basics
part: 1
tags: [replication, primary-backup, chain-replication, quorum, split-brain, fencing-token, state-machine-replication, read-quorum, write-quorum]
status: draft
updated: 2026-12-15
---

# Quiz: replication basics

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What share of reads was stale at `N=3, W=1, R=1`?

- A) 0
- B) 12%
- C) 67%
- D) 100%

<details><summary>Answer</summary>

**C.** There is no intersection. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which condition guarantees the write and read sets intersect?

- A) `W + R > N`
- B) `W + R = N`
- C) `W = 1`
- D) `R = 1`

<details><summary>Answer</summary>

**A.** See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What happens on a write with `W=3` if 2 replicas are live?

- A) accepted
- B) accepted later
- C) accepted partially
- D) rejected

<details><summary>Answer</summary>

**D.** See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Which replication can lose an acknowledged write?

- A) synchronous
- B) asynchronous
- C) always quorum
- D) none

<details><summary>Answer</summary>

**B.** See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 5. 🟡 From which node do reads go in chain replication?

- A) the head
- B) the tail
- C) any
- D) the middle

<details><summary>Answer</summary>

**B.** The tail sees what all accepted. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What did the storage do with an epoch-1 write after epoch 2 with fencing?

- A) accepted
- B) accepted with a warning
- C) deleted data
- D) rejected

<details><summary>Answer</summary>

**D.** `REJECTED (stale epoch 1 < 2)`. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is state machine replication based on?

- A) the same sequence of commands on deterministic machines
- B) a random order
- C) different clocks
- D) shared memory

<details><summary>Answer</summary>

**A.** See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How many write failures does `N=5, W=3` survive?

- A) 0
- B) 1
- C) 2
- D) 3

<details><summary>Answer</summary>

**C.** `N − W = 2`. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What is wrong with reading from a lagging replica after a write?

- A) nothing
- B) you may not see your own write
- C) data is encrypted
- D) the write is deleted

<details><summary>Answer</summary>

**B.** See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 Does `W + R > N` guarantee linearizability?

- A) yes always
- B) yes at even N
- C) no, anomalies are possible with concurrent operations
- D) no, but only under failures

<details><summary>Answer</summary>

**C.** ⚠️ From literature. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 11. 🔴 What does a sloppy quorum lose?

- A) the intersection guarantee
- B) availability
- C) speed
- D) memory

<details><summary>Answer</summary>

**A.** ⚠️ From literature. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 12. 🔴 How many replicas are needed to survive f failures with a majority?

- A) f
- B) f + 1
- C) 3f
- D) 2f + 1

<details><summary>Answer</summary>

**D.** `N = 2f + 1`. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>
