---
title: "Quiz: paxos and relatives"
lang: en
track: distributed-systems
kind: module
doc: quiz
slug: 09-paxos-and-relatives
part: 2
tags: [paxos, multi-paxos, viewstamped-replication, zab, consensus, proposer, acceptor, ballot, flexible-paxos, livelock]
status: draft
updated: 2026-12-15
---

# Quiz: paxos and relatives

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does an acceptor do on `prepare(n)` with a larger number?

- A) accepts a value
- B) ignores
- C) promises not to accept lower numbers and returns what is accepted
- D) deletes its state

<details><summary>Answer</summary>

**C.** See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 2. 🟢 When is a value chosen?

- A) when a majority of acceptors accepted it
- B) when the first proposed it
- C) when all answered
- D) on a timeout

<details><summary>Answer</summary>

**A.** See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What did the second proposer, who wanted `B`, decide?

- A) `B`
- B) `C`
- C) nothing
- D) `A`

<details><summary>Answer</summary>

**D.** Adopted the chosen one. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 4. 🟢 A decision with 2 live acceptors of 5?

- A) made
- B) none
- C) made later
- D) depends on the value

<details><summary>Answer</summary>

**B.** No majority. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How many of 3000 schedules violated safety under real Paxos?

- A) 3000
- B) 300
- C) 30
- D) 0

<details><summary>Answer</summary>

**D.** See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How many violated broken Paxos without the rule?

- A) 3000
- B) 0
- C) 1500
- D) 10

<details><summary>Answer</summary>

**A.** See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What prevents Paxos from terminating?

- A) disk loss
- B) large values
- C) dueling proposers
- D) keys

<details><summary>Answer</summary>

**C.** See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What makes Multi-Paxos cheaper?

- A) no phases
- B) the leader executes phase 1 once
- C) fewer nodes
- D) no disk

<details><summary>Answer</summary>

**B.** ⚠️ From literature. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What do Paxos, VR, Zab and Raft have in common?

- A) one name
- B) one author
- C) language
- D) consensus safety under minority failures

<details><summary>Answer</summary>

**D.** ⚠️ From literature. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 What does the invariant P2c ensure?

- A) speed
- B) a chosen value does not change
- C) encryption
- D) message order

<details><summary>Answer</summary>

**B.** ⚠️ From the paper. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 11. 🔴 What suffices under Flexible Paxos?

- A) a majority in both phases
- B) all nodes
- C) the intersection of the phase 1 and 2 quorums
- D) one node

<details><summary>Answer</summary>

**C.** ⚠️ From literature. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What must an acceptor persist before replying?

- A) promised, accepted_n, accepted_v
- B) only the value
- C) nothing
- D) only the number

<details><summary>Answer</summary>

**A.** ⚠️ From literature. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>
