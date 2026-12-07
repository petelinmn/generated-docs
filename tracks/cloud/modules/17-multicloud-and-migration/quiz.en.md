---
title: "Quiz: 17 · Multicloud and migration"
lang: en
track: cloud
kind: module
doc: quiz
slug: 17-multicloud-and-migration
part: 3
tags: [multicloud, migration, portability, aws, gcp]
versions: "Azure Catalyst (formerly Azure Migrate); Azure.Storage.Blobs 12.30.2; Azurite 3.38.0; .NET 11"
status: draft
updated: 2026-12-07
---

# Quiz: 17 · Multicloud and migration

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Moving a VM as it is, is:

- A) Replace
- B) Rehost
- C) Refactor
- D) Rebuild

<details><summary>Answer</summary>

**B.** Only the location changes.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Nobody uses the application. Best:

- A) Rearchitect
- B) Retain forever
- C) Retire
- D) Rehost

<details><summary>Answer</summary>

**C.** Do not move what is not needed.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A matching API across two providers:

- A) Guarantees identical behaviour
- B) Guarantees one price
- C) Carries permissions over
- D) Does not guarantee feature parity

<details><summary>Answer</summary>

**D.** Behaviour must be tested.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 A portability interface should reflect:

- A) The application's needs
- B) One cloud's whole SDK
- C) Every feature of every cloud
- D) The provider's REST API

<details><summary>Answer</summary>

**A.** A narrow contract is easier to satisfy.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 The source changed after the bulk copy. You need:

- A) Raise the TTL
- B) A sync and another verification
- C) Nothing
- D) Delete the source

<details><summary>Answer</summary>

**B.** The copy is behind.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Before cutover the DNS TTL should be:

- A) Irrelevant
- B) Set to a year
- C) Lowered in advance
- D) Raised

<details><summary>Answer</summary>

**C.** So switching and reverting are quicker.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 The app moved but its database stayed in another cloud:

- A) It is free
- B) The SLA improves
- C) Nothing changes
- D) Latency and traffic grow

<details><summary>Answer</summary>

**D.** Move dependencies together.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Active-active across two clouds is justified:

- A) By an explicit requirement worth the complexity
- B) Always
- C) To save money
- D) To avoid writing tests

<details><summary>Answer</summary>

**A.** It is very expensive.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 The main source of lock-in is usually:

- A) The portal
- B) Data
- C) The programming language
- D) Resource names

<details><summary>Answer</summary>

**B.** Moving them is hard and costly.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Verifying migrated data:

- A) The size of the bill
- B) No copy errors
- C) Checksums or content comparison
- D) Object counts only

<details><summary>Answer</summary>

**C.** Anything less is not enough.
→ [Expert theory](expert.en.md)

</details>
