---
title: "Quiz: 01 · Cloud and Azure fundamentals"
lang: en
track: cloud
kind: module
doc: quiz
slug: 01-cloud-fundamentals
part: 1
tags: [cloud, azure, resource-manager, shared-responsibility, availability-zones]
versions: "Azure Resource Manager; Azure CLI 2.90.0; Azure.ResourceManager 1.14.0; .NET 11"
status: draft
updated: 2026-12-08
---

# Quiz: 01 · Cloud and Azure fundamentals

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is the boundary of billing and quotas?

- A) Tag
- B) Subscription
- C) Resource group
- D) Region

<details><summary>Answer</summary>

**B.** A subscription separates bills and limits.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is the customer responsible for in PaaS?

- A) Physical security
- B) Disk replacement
- C) Data and access
- D) Hypervisor patching

<details><summary>Answer</summary>

**C.** These always stay yours.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Group in `westeurope`, resource in `eastus`:

- A) An error
- B) The resource moves
- C) Only in test subscriptions
- D) Allowed

<details><summary>Answer</summary>

**D.** The group's region is for metadata.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 A zonal VM when its zone fails:

- A) The VM is unavailable
- B) It moves to another zone itself
- C) It notices nothing
- D) It moves to the paired region

<details><summary>Answer</summary>

**A.** You need instances in other zones.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What do portal and CLI create requests go through?

- A) An agent on your machine
- B) Azure Resource Manager
- C) Straight to the datacenter
- D) Microsoft Graph

<details><summary>Answer</summary>

**B.** It is the single control plane.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Which lock allows changes but not deletion?

- A) `NoWrite`
- B) `Protect`
- C) `CanNotDelete`
- D) `ReadOnly`

<details><summary>Answer</summary>

**C.** `ReadOnly` forbids updates too.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Tag `env=prod` on a group. On the resources inside:

- A) It is there automatically
- B) Only on new ones
- C) Only on the bill
- D) It is absent

<details><summary>Answer</summary>

**D.** Tags are not inherited; policy can copy them.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Incremental deployment and a resource missing from the template:

- A) Stays
- B) Is deleted
- C) Is stopped
- D) Causes an error

<details><summary>Answer</summary>

**A.** Only complete mode deletes.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Every attempt gets `429` with default settings. Total attempts:

- A) Unlimited
- B) 4
- C) 1
- D) 3

<details><summary>Answer</summary>

**B.** One attempt and three retries.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does an availability zone give against a whole region failure?

- A) Automatic move to the pair
- B) A copy abroad
- C) Nothing: a second region is needed
- D) Full protection

<details><summary>Answer</summary>

**C.** Zones are inside a region.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 You may modify a storage account but have no data roles. The risk:

- A) None
- B) Deleting the region
- C) Changing the hypervisor
- D) Retrieving access keys and thus the data

<details><summary>Answer</summary>

**D.** Management rights can open a path to data.
→ [Expert theory](expert.en.md)

</details>
