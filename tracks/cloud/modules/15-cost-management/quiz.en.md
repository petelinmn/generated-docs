---
title: "Quiz: 15 · Cost management"
lang: en
track: cloud
kind: module
doc: quiz
slug: 15-cost-management
part: 3
tags: [cost, finops, reservations, spot-vm, budget]
versions: "Microsoft Cost Management; Azure Retail Prices API 2023-01-01-preview; .NET 11"
status: draft
updated: 2026-12-07
---

# Quiz: 15 · Cost management

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 After `az vm deallocate` you still pay for:

- A) Nothing
- B) Disks
- C) Compute
- D) Inbound traffic

<details><summary>Answer</summary>

**B.** The storage is still there.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A budget of 1000 is exceeded. Azure:

- A) Deletes resources
- B) Forbids new ones
- C) Sends alerts
- D) Stops all VMs

<details><summary>Answer</summary>

**C.** A budget only notifies.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Cost data appears:

- A) Instantly
- B) Once a year
- C) Only on the invoice
- D) Usually after 8–24 hours

<details><summary>Answer</summary>

**D.** Allow for the delay.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 A VM runs 30% of the time. Cheaper:

- A) Pay-as-you-go with deallocation
- B) A one-year reservation
- C) A three-year reservation
- D) Two VMs

<details><summary>Answer</summary>

**A.** Below break-even.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Savings plan commitment unused in an hour:

- A) Extends the term
- B) Is lost
- C) Carries over
- D) Is refunded

<details><summary>Answer</summary>

**B.** The commitment is hourly.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A VM reservation covers:

- A) The whole subscription bill
- B) Logs
- C) Compute only
- D) Windows, disks and network

<details><summary>Answer</summary>

**C.** The rest is billed separately.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Before eviction a Spot VM gives:

- A) A day
- B) An hour
- C) A 99.9% SLA
- D) About 30 seconds

<details><summary>Answer</summary>

**D.** There is no SLA.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 The first optimization step:

- A) See who spends on what
- B) Buy a 3-year reservation
- C) Rewrite as serverless
- D) Change clouds

<details><summary>Answer</summary>

**A.** Without visibility you cannot tell what to optimize.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 The bill rose 30% while orders rose 60%. Cost per order:

- A) Rose 90%
- B) Fell
- C) Rose 30%
- D) Is unchanged

<details><summary>Answer</summary>

**B.** 1.3 / 1.6 is below one.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Cost Management tag inheritance:

- A) Deletes untagged resources
- B) Forbids creation without tags
- C) Adds tags to usage records
- D) Changes tags on resources

<details><summary>Answer</summary>

**C.** Resources are not modified.
→ [Expert theory](expert.en.md)

</details>
