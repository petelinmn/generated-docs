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
updated: 2026-12-08
---

# Quiz: 05 · Networking

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How many addresses does Azure reserve per subnet?

- A) 0
- B) 5
- C) 2
- D) 3

<details><summary>Answer</summary>

**B.** The first four and the last.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A VNet is limited to:

- A) One subnet
- B) Nothing
- C) One region
- D) One zone

<details><summary>Answer</summary>

**C.** It spans the region's zones.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A lower NSG priority number means:

- A) Later
- B) It is just a label
- C) The rule is disabled
- D) The rule is evaluated first

<details><summary>Answer</summary>

**D.** The first match decides.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What is denied by default?

- A) Inbound traffic from the internet
- B) Outbound within the VNet
- C) Traffic between VNet subnets
- D) Load balancer probes

<details><summary>Answer</summary>

**A.** `DenyAllInbound` applies.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 A↔B and B↔C are peered. Does A see C?

- A) Only in one region
- B) No
- C) Yes
- D) Only by DNS

<details><summary>Answer</summary>

**B.** Peering is not transitive.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 After creating a private endpoint, public access:

- A) Moves to another port
- B) Requires a SAS
- C) Remains until disabled
- D) Is disabled automatically

<details><summary>Answer</summary>

**C.** It is a separate setting.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Path-based HTTP routing and WAF in one region:

- A) Load Balancer
- B) Traffic Manager
- C) NAT gateway
- D) Application Gateway

<details><summary>Answer</summary>

**D.** It is regional layer 7.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Which balancer works through DNS?

- A) Traffic Manager
- B) Front Door
- C) Load Balancer
- D) Application Gateway

<details><summary>Answer</summary>

**A.** Traffic does not pass through it.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 A new 2026 network: a VM without a public IP cannot reach the internet. Why?

- A) DNS is disabled
- B) The subnet is private by default
- C) The NSG denies all outbound
- D) Peering is needed

<details><summary>Answer</summary>

**B.** Define the outbound path explicitly.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 The subnet NSG allows, the NIC NSG denies. Inbound traffic:

- A) Depends on priority across NSGs
- B) Depends on creation order
- C) Is blocked
- D) Passes

<details><summary>Answer</summary>

**C.** Both must allow.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Two VNets with `10.0.0.0/16`. Peering:

- A) Works with automatic NAT
- B) Works one way
- C) Reassigns addresses
- D) Is impossible

<details><summary>Answer</summary>

**D.** Address spaces must not overlap.
→ [Expert theory](expert.en.md)

</details>
