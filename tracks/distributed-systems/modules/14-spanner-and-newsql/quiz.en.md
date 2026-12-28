---
title: "Quiz: spanner and NewSQL"
lang: en
track: distributed-systems
kind: module
doc: quiz
slug: 14-spanner-and-newsql
part: 3
tags: [spanner, newsql, truetime, commit-wait, external-consistency, distributed-sql, snapshot-isolation, two-phase-commit]
status: draft
updated: 2026-12-28
---

# Quiz: spanner and NewSQL

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a 2PC participant in such systems?

- A) one server without replicas
- B) the client
- C) a load balancer
- D) a consensus group

<details><summary>Answer</summary>

**D.** A participant is replicated and therefore survives a machine failure.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does TrueTime return?

- A) a time interval
- B) an exact instant
- C) a Lamport counter
- D) a Raft term number

<details><summary>Answer</summary>

**A.** The error is accounted for explicitly.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Why one timestamp for all writes of a transaction?

- A) to drop write locks
- B) so a snapshot sees all of it or none
- C) to save space
- D) to avoid consensus

<details><summary>Answer</summary>

**B.** Consensus and write locks stay.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What happened to `T2` on a slow clock without correction?

- A) it waited `2ε`
- B) it became leader
- C) it got a smaller timestamp than `T1`
- D) it was aborted

<details><summary>Answer</summary>

**C.** In the example of the basics, 998 against 1005.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is the added latency of commit wait in the model?

- A) `ε/2`
- B) zero
- C) the inter-region RTT
- D) `2ε`

<details><summary>Answer</summary>

**D.** 2 ms with ε=1 and 14 ms with ε=7.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What must be retried on a conflict?

- A) the whole transaction
- B) only the commit
- C) only the write
- D) nothing

<details><summary>Answer</summary>

**A.** Otherwise the write is computed from stale data.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why is a "2 close + 1 far" group fast?

- A) reads have no timestamps
- B) the majority forms from the close ones
- C) there is no replication
- D) no leader is needed

<details><summary>Answer</summary>

**B.** The leader needs only its nearest follower.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What happens with a monotonic key?

- A) TrueTime breaks
- B) JOIN is forbidden
- C) inserts land in one range
- D) keys duplicate

<details><summary>Answer</summary>

**C.** A hot range appears.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does Spanner do with the minority side during a partition?

- A) accepts and merges by LWW
- B) switches to 1PC
- C) turns clocks off
- D) accepts no writes there

<details><summary>Answer</summary>

**D.** Consistency is chosen.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Where does TiDB get timestamps?

- A) from a central timestamp oracle
- B) from TrueTime
- C) from local clocks with no coordination
- D) from gossip

<details><summary>Answer</summary>

**A.** ⚠️ From the paper.
→ [Expert](expert.en.md)

</details>
