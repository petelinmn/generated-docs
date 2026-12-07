---
title: "Quiz: 04 · Storage"
lang: en
track: cloud
kind: module
doc: quiz
slug: 04-storage
part: 1
tags: [storage, blob-storage, queues, sas, optimistic-concurrency]
versions: "Azure Storage; Azurite 3.38.0; Azure.Storage.Blobs 12.30.2; Azure.Storage.Queues 12.28.2; Azure.Data.Tables 12.13.0; .NET 11"
status: draft
updated: 2026-12-07
---

# Quiz: 04 · Storage

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 The blob type for an append-only log:

- A) Log
- B) Append
- C) Block
- D) Page

<details><summary>Answer</summary>

**B.** That is what it is for.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 You received a queue message but did not delete it:

- A) It stays hidden forever
- B) It moves to an error queue by itself
- C) It returns after the visibility timeout
- D) It disappears

<details><summary>Answer</summary>

**C.** Deletion is explicit.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Rows of a table partition are sorted by:

- A) Insertion order
- B) `Timestamp`
- C) They are unsorted
- D) `RowKey`

<details><summary>Answer</summary>

**D.** It is part of the key.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 A write with `IfMatch` and a stale ETag gives:

- A) `412`
- B) `200` and an overwrite
- C) `404`
- D) always `409`

<details><summary>Answer</summary>

**A.** The condition is not met.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A read-only SAS, the client tries to write:

- A) Permissions widen
- B) Refused
- C) Success
- D) A copy is created

<details><summary>Answer</summary>

**B.** Permissions are signed into the link.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 An archived blob deleted after 45 days. You pay:

- A) A flat penalty
- B) Nothing
- C) For 135 more days
- D) For 45 days only

<details><summary>Answer</summary>

**C.** The minimum is 180 days.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What is recommended instead of the account key in an app?

- A) A one-year account SAS
- B) A public container
- C) The key in code
- D) Data roles and a managed identity

<details><summary>Answer</summary>

**D.** Least privilege, no secrets.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Survive a zone failure with writes, no second region:

- A) ZRS
- B) LRS
- C) GRS
- D) RA-GRS

<details><summary>Answer</summary>

**A.** GRS keeps LRS-style copies in the primary.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 After a region disaster with GRS the latest writes:

- A) Are restored from ETags
- B) May be lost
- C) Are guaranteed intact
- D) Sit in a queue

<details><summary>Answer</summary>

**B.** Replication is asynchronous.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 The emulator accepted an operation. The real service:

- A) Will accept it faster
- B) Always returns the same code
- C) Will not necessarily accept it
- D) Surely will

<details><summary>Answer</summary>

**C.** Limits differ.
→ [Expert theory](expert.en.md)

</details>
