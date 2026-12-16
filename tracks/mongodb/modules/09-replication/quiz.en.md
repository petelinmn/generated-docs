---
title: "Quiz: replication"
lang: en
track: mongodb
kind: module
doc: quiz
slug: 09-replication
part: 2
tags: [mongodb, replication, replica-set, elections, oplog, read-preference]
status: draft
updated: 2026-12-16
---

# Quiz: replication

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How many primaries in a set?

- A) One
- B) All
- C) Two
- D) Always zero

<details><summary>Answer</summary>

**A.** Only it takes writes.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What do secondaries copy?

- A) Nothing
- B) Operations from the oplog
- C) A dump once a day
- D) Only indexes

<details><summary>Answer</summary>

**B.** Asynchronously and continuously.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What did the secondary answer to a write?

- A) A timeout forever
- B) A duplicate
- C) `NotWritablePrimary`
- D) Success

<details><summary>Answer</summary>

**C.** Writes go to the primary only.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What happens when the primary of three fails?

- A) All stops forever
- B) Data is deleted
- C) Nothing changes
- D) A new one is elected

<details><summary>Answer</summary>

**D.** The majority is kept.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why did one of three not become primary?

- A) There is no majority
- B) It has no data
- C) It is an arbiter
- D) A client network error

<details><summary>Answer</summary>

**A.** Protection from two primaries.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `$inc` look like in the oplog?

- A) The whole document always
- B) The result is written, the operation is idempotent
- C) The `$inc` command is written
- D) It is not written

<details><summary>Answer</summary>

**B.** It can be applied again.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why did rs1 become primary again?

- A) It was restarted
- B) By chance
- C) It has a higher priority
- D) It is always first alphabetically

<details><summary>Answer</summary>

**C.** priority: 2.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is the risk of reading from a secondary?

- A) A write error
- B) Losing indexes
- C) None
- D) Stale data

<details><summary>Answer</summary>

**D.** Replication is asynchronous.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What happens to a write of the old primary not acknowledged by the majority?

- A) It may be rolled back
- B) It is always kept
- C) It is moved to all
- D) It is duplicated

<details><summary>Answer</summary>

**A.** Rollback.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What should a secondary do that lagged beyond the oplog?

- A) Raise the priority
- B) A full sync
- C) It catches up itself
- D) Become primary

<details><summary>Answer</summary>

**B.** The entries are gone.
→ [Expert](expert.en.md)

</details>
