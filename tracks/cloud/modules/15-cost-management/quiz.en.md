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
updated: 2026-12-08
---

# Quiz: 15 · Cost management

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A VM was powered off with `shutdown` inside the OS:

- A) The VM is deleted
- B) Compute is still billed
- C) Nothing is billed
- D) Only disks are billed

<details><summary>Answer</summary>

**B.** That is Stopped (allocated).
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 After `az vm deallocate` you still pay for:

- A) Inbound traffic
- B) Nothing
- C) Disks
- D) Compute

<details><summary>Answer</summary>

**C.** The storage is still there.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A budget of 1000 is exceeded. Azure:

- A) Stops all VMs
- B) Deletes resources
- C) Forbids new ones
- D) Sends alerts

<details><summary>Answer</summary>

**D.** A budget only notifies.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Cost data appears:

- A) Usually after 8–24 hours
- B) Instantly
- C) Once a year
- D) Only on the invoice

<details><summary>Answer</summary>

**A.** Allow for the delay.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 A VM runs 30% of the time. Cheaper:

- A) Two VMs
- B) Pay-as-you-go with deallocation
- C) A one-year reservation
- D) A three-year reservation

<details><summary>Answer</summary>

**B.** Below break-even.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Savings plan commitment unused in an hour:

- A) Is refunded
- B) Extends the term
- C) Is lost
- D) Carries over

<details><summary>Answer</summary>

**C.** The commitment is hourly.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A VM reservation covers:

- A) Windows, disks and network
- B) The whole subscription bill
- C) Logs
- D) Compute only

<details><summary>Answer</summary>

**D.** The rest is billed separately.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Before eviction a Spot VM gives:

- A) About 30 seconds
- B) A day
- C) An hour
- D) A 99.9% SLA

<details><summary>Answer</summary>

**A.** There is no SLA.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 The first optimization step:

- A) Change clouds
- B) See who spends on what
- C) Buy a 3-year reservation
- D) Rewrite as serverless

<details><summary>Answer</summary>

**B.** Without visibility you cannot tell what to optimize.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 The bill rose 30% while orders rose 60%. Cost per order:

- A) Is unchanged
- B) Rose 90%
- C) Fell
- D) Rose 30%

<details><summary>Answer</summary>

**C.** 1.3 / 1.6 is below one.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Cost Management tag inheritance:

- A) Changes tags on resources
- B) Deletes untagged resources
- C) Forbids creation without tags
- D) Adds tags to usage records

<details><summary>Answer</summary>

**D.** Resources are not modified.
→ [Expert theory](expert.en.md)

</details>
