---
title: "Quiz: 05 · Networking"
lang: en
track: cloud
kind: module
doc: quiz
slug: 05-networking
part: 1
tags: [networking, vnet, network-security-group, private-endpoint, load-balancing]
versions: "Azure Virtual Network; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-07
---

# Quiz: 05 · Networking

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A VNet is limited to:

- A) Nothing
- B) One region
- C) One zone
- D) One subnet

<details><summary>Answer</summary>

**B.** It spans the region's zones.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A lower NSG priority number means:

- A) It is just a label
- B) The rule is disabled
- C) The rule is evaluated first
- D) Later

<details><summary>Answer</summary>

**C.** The first match decides.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What is denied by default?

- A) Outbound within the VNet
- B) Traffic between VNet subnets
- C) Load balancer probes
- D) Inbound traffic from the internet

<details><summary>Answer</summary>

**D.** `DenyAllInbound` applies.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 A↔B and B↔C are peered. Does A see C?

- A) No
- B) Yes
- C) Only by DNS
- D) Only in one region

<details><summary>Answer</summary>

**A.** Peering is not transitive.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 After creating a private endpoint, public access:

- A) Requires a SAS
- B) Remains until disabled
- C) Is disabled automatically
- D) Moves to another port

<details><summary>Answer</summary>

**B.** It is a separate setting.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Path-based HTTP routing and WAF in one region:

- A) Traffic Manager
- B) NAT gateway
- C) Application Gateway
- D) Load Balancer

<details><summary>Answer</summary>

**C.** It is regional layer 7.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which balancer works through DNS?

- A) Front Door
- B) Load Balancer
- C) Application Gateway
- D) Traffic Manager

<details><summary>Answer</summary>

**D.** Traffic does not pass through it.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A new 2026 network: a VM without a public IP cannot reach the internet. Why?

- A) The subnet is private by default
- B) The NSG denies all outbound
- C) Peering is needed
- D) DNS is disabled

<details><summary>Answer</summary>

**A.** Define the outbound path explicitly.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 The subnet NSG allows, the NIC NSG denies. Inbound traffic:

- A) Depends on creation order
- B) Is blocked
- C) Passes
- D) Depends on priority across NSGs

<details><summary>Answer</summary>

**B.** Both must allow.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Two VNets with `10.0.0.0/16`. Peering:

- A) Works one way
- B) Reassigns addresses
- C) Is impossible
- D) Works with automatic NAT

<details><summary>Answer</summary>

**C.** Address spaces must not overlap.
→ [Expert theory](expert.en.md)

</details>
