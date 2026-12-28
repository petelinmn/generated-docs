---
title: "Quiz: time and ordering of events"
lang: en
track: distributed-systems
kind: module
doc: quiz
slug: 02-time-and-ordering
part: 1
tags: [logical-clocks, lamport-clock, vector-clock, hybrid-logical-clock, happens-before, clock-skew, last-write-wins, causality, ntp]
status: draft
updated: 2026-12-28
---

# Quiz: time and ordering of events

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What happened in the LWW example?

- A) B's write was kept
- B) both writes were kept
- C) B's later write was lost due to A's clock
- D) a write error

<details><summary>Answer</summary>

**C.** A's stamp 1050 > B's 1020. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does it mean that events are concurrent?

- A) there is no causal link between them
- B) they happened at the same time
- C) one is before the other
- D) the same stamps

<details><summary>Answer</summary>

**A.** Not "simultaneously". See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is true for Lamport clocks?

- A) `L(a) < L(b) ⇒ a → b`
- B) recognize concurrency
- C) equal physical time
- D) `a → b ⇒ L(a) < L(b)`

<details><summary>Answer</summary>

**D.** The converse is false. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How are ties resolved in the Lamport total order?

- A) randomly
- B) by the process id
- C) by physical time
- D) not at all

<details><summary>Answer</summary>

**B.** The pair (stamp, pid). See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How is an HLC better than pure Lamport clocks?

- A) less memory
- B) stays close to physical time and never goes back
- C) recognizes concurrency
- D) needs no messages

<details><summary>Answer</summary>

**B.** `(wall, counter)`. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What did the HLC show after the physical clock stepped back?

- A) 990
- B) 0
- C) (990, 0)
- D) (1005, 1)

<details><summary>Answer</summary>

**D.** The timestamp did not decrease. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is used to recognize conflicts in leaderless systems?

- A) version (vector) clocks
- B) LWW
- C) NTP
- D) physical stamps only

<details><summary>Answer</summary>

**A.** See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What to use to measure intervals inside a process?

- A) wall clocks
- B) Lamport clocks
- C) monotonic clocks
- D) NTP

<details><summary>Answer</summary>

**C.** They never go back. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 The size of a vector clock grows with…

- A) the number of events
- B) the number of processes
- C) time
- D) the number of keys

<details><summary>Answer</summary>

**B.** O(n). See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 What does comparing the vectors `(2,1,0)` and `(0,0,1)` give?

- A) before
- B) after
- C) concurrent
- D) equal

<details><summary>Answer</summary>

**C.** Neither is ≤ the other. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 11. 🔴 What does truncating vector clocks risk?

- A) false concurrency
- B) losing messages
- C) an NTP failure
- D) nothing

<details><summary>Answer</summary>

**A.** ⚠️ From literature. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 12. 🔴 How does Spanner work around clock divergence?

- A) logical clocks
- B) ignores it
- C) vectors
- D) a TrueTime interval and commit wait

<details><summary>Answer</summary>

**D.** ⚠️ From literature. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>
