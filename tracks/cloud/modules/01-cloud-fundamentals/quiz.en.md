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
updated: 2026-12-07
---

# Quiz: 01 · Cloud and Azure fundamentals

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is the customer responsible for in PaaS?

- A) Disk replacement
- B) Data and access
- C) Hypervisor patching
- D) Physical security

<details><summary>Answer</summary>

**B.** These always stay yours.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Group in `westeurope`, resource in `eastus`:

- A) The resource moves
- B) Only in test subscriptions
- C) Allowed
- D) An error

<details><summary>Answer</summary>

**C.** The group's region is for metadata.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A zonal VM when its zone fails:

- A) It moves to another zone itself
- B) It notices nothing
- C) It moves to the paired region
- D) The VM is unavailable

<details><summary>Answer</summary>

**D.** You need instances in other zones.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 What do portal and CLI create requests go through?

- A) Azure Resource Manager
- B) Straight to the datacenter
- C) Microsoft Graph
- D) An agent on your machine

<details><summary>Answer</summary>

**A.** It is the single control plane.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Which lock allows changes but not deletion?

- A) `Protect`
- B) `CanNotDelete`
- C) `ReadOnly`
- D) `NoWrite`

<details><summary>Answer</summary>

**B.** `ReadOnly` forbids updates too.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Tag `env=prod` on a group. On the resources inside:

- A) Only on new ones
- B) Only on the bill
- C) It is absent
- D) It is there automatically

<details><summary>Answer</summary>

**C.** Tags are not inherited; policy can copy them.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Incremental deployment and a resource missing from the template:

- A) Is deleted
- B) Is stopped
- C) Causes an error
- D) Stays

<details><summary>Answer</summary>

**D.** Only complete mode deletes.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Every attempt gets `429` with default settings. Total attempts:

- A) 4
- B) 1
- C) 3
- D) Unlimited

<details><summary>Answer</summary>

**A.** One attempt and three retries.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What does an availability zone give against a whole region failure?

- A) A copy abroad
- B) Nothing: a second region is needed
- C) Full protection
- D) Automatic move to the pair

<details><summary>Answer</summary>

**B.** Zones are inside a region.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 You may modify a storage account but have no data roles. The risk:

- A) Deleting the region
- B) Changing the hypervisor
- C) Retrieving access keys and thus the data
- D) None

<details><summary>Answer</summary>

**C.** Management rights can open a path to data.
→ [Expert theory](expert.en.md)

</details>
