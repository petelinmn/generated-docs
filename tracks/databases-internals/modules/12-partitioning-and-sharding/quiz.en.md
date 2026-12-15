---
title: "Quiz: partitioning and sharding"
lang: en
track: databases-internals
kind: module
doc: quiz
slug: 12-partitioning-and-sharding
part: 3
tags: [partitioning, sharding, partition-pruning, consistent-hashing, hash-partitioning, range-partitioning, shard-key, scatter-gather, postgres-fdw, hotspot]
status: draft
updated: 2026-12-15
---

# Quiz: partitioning and sharding

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How many partitions did the query `WHERE ts = '2024-02-10'` read?

- A) all four
- B) one
- C) two
- D) none

<details><summary>Answer</summary>

**B.** Partition pruning by the key. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Why was `PRIMARY KEY (id)` on a table partitioned by `ts` rejected?

- A) `id` is too long
- B) too many partitions
- C) an index is needed
- D) the key must include the partition column

<details><summary>Answer</summary>

**D.** Uniqueness is checked within a partition. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Where did the row dated 2030 go?

- A) into `events_default`
- B) it was lost
- C) into the last partition
- D) into `events_2024_03`

<details><summary>Answer</summary>

**A.** The default partition accepts rows outside ranges. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How evenly did hash partitioning spread 40,000 rows over 4 partitions?

- A) all into one
- B) 3:1
- C) from 9868 to 10067 rows per partition
- D) exactly 10,000

<details><summary>Answer</summary>

**C.** A hash evens out the load but not perfectly. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What happened to 10,000 new writes under range sharding?

- A) spread evenly
- B) went to two shards
- C) all landed on one shard
- D) were lost

<details><summary>Answer</summary>

**C.** A hotspot. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How many keys move under `mod N` when nodes go from 4 to 5?

- A) ≈ 80%
- B) ≈ 20%
- C) ≈ 5%
- D) 0

<details><summary>Answer</summary>

**A.** 79.7% against 19.4% for the ring. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why virtual nodes on a ring?

- A) speed up the network
- B) compress data
- C) encrypt keys
- D) even out the load among nodes

<details><summary>Answer</summary>

**D.** The skew falls from 4.40 to 1.05. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How many shards did the query `WHERE name = 'user42'` touch if the shard key is `id`?

- A) one
- B) all (an `Append` over both)
- C) none
- D) half

<details><summary>Answer</summary>

**B.** Without the shard key — scatter–gather. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 How many rows did the coordinator receive in the scatter–gather top 5 of 10,000?

- A) 10,000
- B) 5
- C) 20
- D) 1000

<details><summary>Answer</summary>

**C.** 4 shards × 5 best. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 What is rendezvous hashing?

- A) a salted hash
- B) a password hash
- C) a hash by time
- D) a key belongs to the node with the highest `hash(key, node)`

<details><summary>Answer</summary>

**D.** An alternative to the ring. ⚠️ From literature. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 11. 🔴 What is bad about a local secondary index in sharding?

- A) a lookup by it goes to all shards
- B) it cannot be updated
- C) it takes too much space
- D) it does not support uniqueness

<details><summary>Answer</summary>

**A.** This is scatter–gather. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 12. 🔴 How is a hot key handled with hashing?

- A) nothing is done
- B) raise `N`
- C) a salt in the key, caching, key splitting
- D) sharding is disabled

<details><summary>Answer</summary>

**C.** A hash does not save from one popular key. ⚠️ From literature. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>
