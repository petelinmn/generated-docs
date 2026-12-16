---
title: "Quiz: sharding"
lang: en
track: mongodb
kind: module
doc: quiz
slug: 12-sharding
part: 3
tags: [mongodb, sharding, shard-key, mongos, balancer]
status: draft
updated: 2026-12-16
---

# Quiz: sharding

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Who routes queries?

- A) Any shard directly
- B) `mongos`
- C) The client itself
- D) The config server runs the query

<details><summary>Answer</summary>

**B.** A router.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is a shard?

- A) A user
- B) A copy of the whole database
- C) A replica set with part of the data
- D) An index

<details><summary>Answer</summary>

**C.** Horizontal splitting.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What did the hashed key give?

- A) One shard
- B) Encryption
- C) Transactions
- D) An even distribution

<details><summary>Answer</summary>

**D.** 48% and 52%.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 A query without the key goes…

- A) To all shards
- B) To one random
- C) Nowhere
- D) To the config server

<details><summary>Answer</summary>

**A.** Scatter-gather.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why is a time key bad?

- A) It is not
- B) A hot shard
- C) Always low cardinality
- D) It cannot be indexed

<details><summary>Answer</summary>

**B.** All inserts at the end.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does the balancer do?

- A) Changes the primary
- B) Removes duplicates
- C) Moves ranges between shards
- D) Balances connections

<details><summary>Answer</summary>

**C.** It evens data.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why was the unique index not created?

- A) No rights
- B) There are duplicates
- C) The collection is empty
- D) It does not start with the shard key

<details><summary>Answer</summary>

**D.** Uniqueness cannot be checked across shards.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does the config server store?

- A) Cluster metadata
- B) All documents
- C) Logs
- D) User indexes

<details><summary>Answer</summary>

**A.** The range map.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does low cardinality threaten?

- A) Nothing
- B) Indivisible ranges
- C) More shards
- D) Fast queries

<details><summary>Answer</summary>

**B.** Jumbo chunks.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 How to change the key?

- A) Restarting `mongos`
- B) `renameCollection`
- C) `reshardCollection`
- D) `dropIndex`

<details><summary>Answer</summary>

**C.** An expensive operation.
→ [Expert](expert.en.md)

</details>
