---
title: "Quiz: cAP and PACELC"
lang: en
track: distributed-systems
kind: module
doc: quiz
slug: 07-cap-and-pacelc
part: 2
tags: [cap-theorem, pacelc, partition-tolerance, availability, linearizability, latency-consistency-tradeoff, network-partition]
status: draft
updated: 2026-12-15
---

# Quiz: cAP and PACELC

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is chosen on a partition in CAP?

- A) P or A
- B) P or C
- C) C or A
- D) C or L

<details><summary>Answer</summary>

**C.** P is unavoidable. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is C in CAP?

- A) linearizability
- B) ACID
- C) encryption
- D) cache

<details><summary>Answer</summary>

**A.** See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How many writes did CP accept on the minority side?

- A) 50
- B) 25
- C) 10
- D) 0

<details><summary>Answer</summary>

**D.** 0 of 50. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What did the AP system lose in the example?

- A) nothing
- B) the acknowledged write `x1`
- C) all data
- D) a message

<details><summary>Answer</summary>

**B.** `y1` won. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which statement about CAP is true?

- A) A means low latency
- B) any two of three can be chosen
- C) CAP describes the whole DBMS
- D) the C/A choice arises on a partition

<details><summary>Answer</summary>

**D.** See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does PC/EC mean?

- A) availability and latency
- B) consistency with and without a partition
- C) latency and availability
- D) nothing

<details><summary>Answer</summary>

**B.** ⚠️ From literature. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How to avoid losing writes in AP?

- A) keep conflicting versions or use CRDTs
- B) use LWW
- C) increase the timeout
- D) disable the network

<details><summary>Answer</summary>

**A.** See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is the write latency for `W=3` in the 1/40/120 ms model?

- A) 1 ms
- B) 40 ms
- C) 120 ms
- D) 161 ms

<details><summary>Answer</summary>

**C.** The third fastest answer. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Who is unavailable in CP on a partition?

- A) everyone
- B) the minority
- C) the majority
- D) nobody

<details><summary>Answer</summary>

**B.** See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 Why does the CAP proof need two nodes?

- A) a write to one and a read from the other on a partition
- B) for encryption
- C) for cache
- D) for clocks

<details><summary>Answer</summary>

**A.** ⚠️ From literature. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 11. 🔴 What are harvest and yield?

- A) types of clocks
- B) index kinds
- C) answer completeness and the share of fulfilled requests
- D) protocols

<details><summary>Answer</summary>

**C.** ⚠️ From literature. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What makes "CP/AP" a poor classification of a product?

- A) too many letters
- B) no formulas
- C) forbidden
- D) behavior depends on the operation and settings

<details><summary>Answer</summary>

**D.** ⚠️ From literature. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>
