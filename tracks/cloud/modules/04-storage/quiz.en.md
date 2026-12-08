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
updated: 2026-12-08
---

# Quiz: 04 · Storage

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `2026/12/a.csv` in Blob Storage is:

- A) Metadata
- B) A blob name with a prefix
- C) Two nested folders
- D) Two containers

<details><summary>Answer</summary>

**B.** The namespace is flat.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 The blob type for an append-only log:

- A) Page
- B) Log
- C) Append
- D) Block

<details><summary>Answer</summary>

**C.** That is what it is for.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 You received a queue message but did not delete it:

- A) It disappears
- B) It stays hidden forever
- C) It moves to an error queue by itself
- D) It returns after the visibility timeout

<details><summary>Answer</summary>

**D.** Deletion is explicit.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Rows of a table partition are sorted by:

- A) `RowKey`
- B) Insertion order
- C) `Timestamp`
- D) They are unsorted

<details><summary>Answer</summary>

**A.** It is part of the key.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 A write with `IfMatch` and a stale ETag gives:

- A) always `409`
- B) `412`
- C) `200` and an overwrite
- D) `404`

<details><summary>Answer</summary>

**B.** The condition is not met.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A read-only SAS, the client tries to write:

- A) A copy is created
- B) Permissions widen
- C) Refused
- D) Success

<details><summary>Answer</summary>

**C.** Permissions are signed into the link.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 An archived blob deleted after 45 days. You pay:

- A) For 45 days only
- B) A flat penalty
- C) Nothing
- D) For 135 more days

<details><summary>Answer</summary>

**D.** The minimum is 180 days.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What is recommended instead of the account key in an app?

- A) Data roles and a managed identity
- B) A one-year account SAS
- C) A public container
- D) The key in code

<details><summary>Answer</summary>

**A.** Least privilege, no secrets.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Survive a zone failure with writes, no second region:

- A) RA-GRS
- B) ZRS
- C) LRS
- D) GRS

<details><summary>Answer</summary>

**B.** GRS keeps LRS-style copies in the primary.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 After a region disaster with GRS the latest writes:

- A) Sit in a queue
- B) Are restored from ETags
- C) May be lost
- D) Are guaranteed intact

<details><summary>Answer</summary>

**C.** Replication is asynchronous.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 The emulator accepted an operation. The real service:

- A) Surely will
- B) Will accept it faster
- C) Always returns the same code
- D) Will not necessarily accept it

<details><summary>Answer</summary>

**D.** Limits differ.
→ [Expert theory](expert.en.md)

</details>
