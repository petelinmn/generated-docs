---
title: "Quiz: leaderless systems"
lang: en
track: distributed-systems
kind: module
doc: quiz
slug: 13-dynamo-and-leaderless
part: 3
tags: [leaderless, dynamo, quorum, sloppy-quorum, hinted-handoff, read-repair, anti-entropy, merkle-tree, tombstone]
status: draft
updated: 2026-12-16
---

# Quiz: leaderless systems

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a stand-in node do in a sloppy quorum?

- A) stores the write with a hint about the owner
- B) becomes the leader
- C) rejects the write
- D) deletes the old version

<details><summary>Answer</summary>

**A.** There are no leaders; the write is accepted, not rejected.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does read repair fix?

- A) node clocks
- B) stale replicas of the key being read
- C) all keys of the cluster
- D) lost hints

<details><summary>Answer</summary>

**B.** It acts only on what is read.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is a tombstone?

- A) a mark of a dead node
- B) an empty log file
- C) a record version meaning "deleted"
- D) a backup of deleted data

<details><summary>Answer</summary>

**C.** It is a write with a newer version so that it wins over old copies.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 N=3, W=2, R=2: what holds for a strict quorum?

- A) the system is linearizable
- B) it survives two node failures
- C) reads use one replica
- D) read and write quorums intersect

<details><summary>Answer</summary>

**D.** There is overlap; linearizability does not follow, and with two failures no quorum forms.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What did the read from `B` and `C` see before the handoff?

- A) an empty value
- B) the latest write
- C) a network error
- D) two versions

<details><summary>Answer</summary>

**A.** The writes sat on the stand-ins.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How many hashes were compared for one difference in 1024 keys?

- A) 2047
- B) 21
- C) 1024
- D) 10

<details><summary>Answer</summary>

**B.** 1 at the root and 2 on each of 10 levels. 2047 is all the hashes of the tree.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why did a deleted record come back?

- A) the quorum failed
- B) the Merkle tree broke
- C) a replica missed the deletion and the tombstone was already removed
- D) a fast clock

<details><summary>Answer</summary>

**C.** Without the tombstone the old copy looks like new data.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Which conflict resolution loses data?

- A) siblings
- B) a CRDT set
- C) returning all versions
- D) LWW

<details><summary>Answer</summary>

**D.** The others keep concurrent changes.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why is a failed write dangerous?

- A) some replicas may have stored it
- B) it locks the key
- C) it deletes the old value everywhere
- D) it changes N

<details><summary>Answer</summary>

**A.** There is no rollback and readers may see the value.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What does compare-and-set need in such a system?

- A) more vnodes
- B) consensus per key
- C) R=1
- D) read repair

<details><summary>Answer</summary>

**B.** Quorums do not give an atomic condition check.
→ [Expert](expert.en.md)

</details>
