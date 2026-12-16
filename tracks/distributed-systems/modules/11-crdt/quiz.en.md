---
title: "Quiz: CRDT and conflict resolution"
lang: en
track: distributed-systems
kind: module
doc: quiz
slug: 11-crdt
part: 2
tags: [crdt, conflict-resolution, last-write-wins, or-set, g-counter, operational-transformation, eventual-consistency, replication]
status: draft
updated: 2026-12-16
---

# Quiz: CRDT and conflict resolution

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does it mean that two writes are concurrent?

- A) they arrived at the same replica
- B) they have the same value
- C) neither has seen the other
- D) they were made in the same millisecond

<details><summary>Answer</summary>

**C.** Concurrency is the absence of a causal link. Matching clock readings are neither needed nor proof; the replica and the value do not matter.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How does a G-Counter merge two states?

- A) the sum of all slots
- B) takes the state with the larger value
- C) takes the later one by clock
- D) the maximum of every replica slot

<details><summary>Answer</summary>

**D.** A per-slot maximum is idempotent. A sum counts the shared past twice; picking a whole state loses the other increments; clocks are not needed.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does an LWW register lose?

- A) concurrent writes with a smaller timestamp
- B) nothing
- C) only duplicates
- D) replica ids

<details><summary>Answer</summary>

**A.** One write with the largest timestamp stays, the others are dropped even if made later in real time.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 A concurrent add and remove of one element in an OR-Set give…

- A) two elements
- B) the element is present
- C) the element is removed
- D) a merge error

<details><summary>Answer</summary>

**B.** Remove deletes only seen tags. The new tag is untouched. A CRDT has no merge errors, and the value is a set without repeats.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which property does an addition merge lack?

- A) associativity
- B) all three
- C) idempotency
- D) commutativity

<details><summary>Answer</summary>

**C.** Addition is commutative and associative (0 violations), but `m(x, x) != x`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does an operation-based CRDT require of delivery?

- A) nothing
- B) synchronized clocks
- C) consensus per operation
- D) causal order and a single effect

<details><summary>Answer</summary>

**D.** An operation is not idempotent by itself, so repeats are not allowed; neither clocks nor consensus are needed.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why is a PN-Counter unfit for stock?

- A) it cannot keep a lower bound
- B) it cannot subtract
- C) it does not converge
- D) it is too slow

<details><summary>Answer</summary>

**A.** It subtracts and converges, but each replica checks the stock locally.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What remains in an OR-Set after an element is removed?

- A) only the clock
- B) add tags and tombstones
- C) nothing
- D) only the value

<details><summary>Answer</summary>

**B.** Without them a merge with a lagging replica would bring the element back.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does strong eventual consistency guarantee?

- A) writes arrive within a bounded time
- B) all operations are linearizable
- C) the same set of updates gives the same state
- D) a read sees the latest write

<details><summary>Answer</summary>

**C.** It is a guarantee about state for equal update sets. It says nothing about read freshness or delivery deadlines.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 When is it safe to drop a tombstone?

- A) right after the removal
- B) after a fixed second
- C) never
- D) when all replicas have received it

<details><summary>Answer</summary>

**D.** Otherwise a lagging replica resurrects the element. A fixed period is safe only if replicas lagging beyond it are rebuilt.
→ [Expert](expert.en.md)

</details>
