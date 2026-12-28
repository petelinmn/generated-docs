---
title: "Quiz: byzantine faults"
lang: en
track: distributed-systems
kind: module
doc: quiz
slug: 15-byzantine-faults
part: 3
tags: [byzantine-faults, bft, pbft, quorum, consensus, blockchain, proof-of-work, message-authentication]
status: draft
updated: 2026-12-28
---

# Quiz: byzantine faults

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How does a Byzantine node differ from a crashed one?

- A) it replies slower
- B) it loses its disk
- C) it can send false and differing messages
- D) it is always silent

<details><summary>Answer</summary>

**C.** Silence and disk loss belong to weaker models.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How many nodes are needed for one Byzantine one?

- A) 3
- B) 2
- C) 5
- D) 4

<details><summary>Answer</summary>

**D.** `3f+1`; with three the honest ones diverge.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What happened to the three generals?

- A) the honest ones decided differently
- B) all chose attack
- C) nobody replied
- D) the traitor was expelled

<details><summary>Answer</summary>

**A.** The traitor told each something else.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What protects against forging others' messages?

- A) a random leader
- B) signatures or MACs
- C) a longer timeout
- D) sorting

<details><summary>Answer</summary>

**B.** Cryptographic authentication is needed.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Give the order of PBFT phases.

- A) vote, decide, ack
- B) commit, prepare, reply
- C) pre-prepare, prepare, commit
- D) prepare, accept, learn

<details><summary>Answer</summary>

**C.** The second option resembles Paxos.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What happened when a PBFT leader sent three different values to three replicas?

- A) everyone decided x
- B) everyone decided differently
- C) the network broke
- D) nobody decided

<details><summary>Answer</summary>

**D.** Safety is kept at the price of progress.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What happened with a quorum of `f+1`?

- A) honest replicas decided differently
- B) nothing changed
- C) progress stopped
- D) the leader changed

<details><summary>Answer</summary>

**A.** `x, x, y`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Message complexity of classic PBFT?

- A) `O(log n)`
- B) `O(n²)`
- C) `O(1)`
- D) `O(n)`

<details><summary>Answer</summary>

**B.** All-to-all phases.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why does a client need `f+1` identical replies?

- A) to change the leader
- B) to compress data
- C) at least one of them is from an honest node
- D) to form a write quorum

<details><summary>Answer</summary>

**C.** Not all of `f+1` replies can be false.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why proof of work or stake in an open network?

- A) to encrypt blocks
- B) to drop replication
- C) to synchronize clocks
- D) so that votes cannot be created for free

<details><summary>Answer</summary>

**D.** Protection from Sybil attacks.
→ [Expert](expert.en.md)

</details>
