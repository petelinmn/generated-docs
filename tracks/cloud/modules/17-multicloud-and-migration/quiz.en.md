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
updated: 2026-12-08
---

# Quiz: 17 · Multicloud and migration

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 The Azure equivalent of AWS Lambda:

- A) Batch
- B) Azure Functions
- C) Logic Apps
- D) AKS

<details><summary>Answer</summary>

**B.** Event-driven functions.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Moving a VM as it is, is:

- A) Rebuild
- B) Replace
- C) Rehost
- D) Refactor

<details><summary>Answer</summary>

**C.** Only the location changes.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Nobody uses the application. Best:

- A) Rehost
- B) Rearchitect
- C) Retain forever
- D) Retire

<details><summary>Answer</summary>

**D.** Do not move what is not needed.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 A matching API across two providers:

- A) Does not guarantee feature parity
- B) Guarantees identical behaviour
- C) Guarantees one price
- D) Carries permissions over

<details><summary>Answer</summary>

**A.** Behaviour must be tested.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 A portability interface should reflect:

- A) The provider's REST API
- B) The application's needs
- C) One cloud's whole SDK
- D) Every feature of every cloud

<details><summary>Answer</summary>

**B.** A narrow contract is easier to satisfy.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 The source changed after the bulk copy. You need:

- A) Delete the source
- B) Raise the TTL
- C) A sync and another verification
- D) Nothing

<details><summary>Answer</summary>

**C.** The copy is behind.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Before cutover the DNS TTL should be:

- A) Raised
- B) Irrelevant
- C) Set to a year
- D) Lowered in advance

<details><summary>Answer</summary>

**D.** So switching and reverting are quicker.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 The app moved but its database stayed in another cloud:

- A) Latency and traffic grow
- B) It is free
- C) The SLA improves
- D) Nothing changes

<details><summary>Answer</summary>

**A.** Move dependencies together.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Active-active across two clouds is justified:

- A) To avoid writing tests
- B) By an explicit requirement worth the complexity
- C) Always
- D) To save money

<details><summary>Answer</summary>

**B.** It is very expensive.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 The main source of lock-in is usually:

- A) Resource names
- B) The portal
- C) Data
- D) The programming language

<details><summary>Answer</summary>

**C.** Moving them is hard and costly.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Verifying migrated data:

- A) Object counts only
- B) The size of the bill
- C) No copy errors
- D) Checksums or content comparison

<details><summary>Answer</summary>

**D.** Anything less is not enough.
→ [Expert theory](expert.en.md)

</details>
