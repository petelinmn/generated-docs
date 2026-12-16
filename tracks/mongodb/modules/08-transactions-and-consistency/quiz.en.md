---
title: "Quiz: transactions and consistency"
lang: en
track: mongodb
kind: module
doc: quiz
slug: 08-transactions-and-consistency
part: 2
tags: [mongodb, transactions, write-concern, read-concern, consistency]
status: draft
updated: 2026-12-16
---

# Quiz: transactions and consistency

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is atomic without a transaction?

- A) The whole set
- B) A change of one document
- C) Any `updateMany`
- D) Two queries

<details><summary>Answer</summary>

**B.** A document level guarantee.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Where are transactions needed?

- A) For indexes
- B) Always
- C) When changing several documents all or nothing
- D) For `find`

<details><summary>Answer</summary>

**C.** And a replica set.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `abortTransaction` do?

- A) Commits
- B) Deletes the database session
- C) Waits
- D) Cancels the changes

<details><summary>Answer</summary>

**D.** Nothing is seen outside.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `w: "majority"` mean?

- A) The majority acknowledged
- B) One node wrote
- C) The client wrote
- D) No acknowledgement

<details><summary>Answer</summary>

**A.** It survives a primary change.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does the second transaction on the same document get?

- A) A deadlock without error
- B) `WriteConflict`
- C) Waits silently forever
- D) Success

<details><summary>Answer</summary>

**B.** Retry.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does a snapshot see after an outside change?

- A) An error
- B) Null
- C) The old value
- D) The new one

<details><summary>Answer</summary>

**C.** The snapshot of the start.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why did `w: 3` fail?

- A) No rights
- B) No index
- C) A syntax error
- D) There is one node

<details><summary>Answer</summary>

**D.** The condition is unreachable.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `withTransaction` do?

- A) Retries on transient errors
- B) Switches conflicts off
- C) Speeds up
- D) Locks the database

<details><summary>Answer</summary>

**A.** A handy helper.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does `UnknownTransactionCommitResult` mean?

- A) A schema error
- B) The commit may have happened; retry the commit
- C) All rolled back
- D) No connection forever

<details><summary>Answer</summary>

**B.** Do not repeat the whole transaction.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Where does `linearizable` run?

- A) On mongos without limits
- B) In the client
- C) Only on the primary
- D) On any secondary

<details><summary>Answer</summary>

**C.** The strictest level.
→ [Expert](expert.en.md)

</details>
