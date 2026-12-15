---
title: "Quiz: network security"
lang: en
track: infrastructure-security
kind: module
doc: quiz
slug: 03-network-security
part: 1
tags: [network-segmentation, firewall, vpn, wireguard, zero-trust-network, cidr, default-deny, bastion, x25519]
status: draft
updated: 2026-12-15
---

# Quiz: network security

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is dividing a network into zones with different rules called?

- A) aggregation
- B) segmentation
- C) routing
- D) translation

<details><summary>Answer</summary>

**B.** Limits lateral movement.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does a deny-by-default policy do?

- A) allows everything
- B) encrypts traffic
- C) disables the log
- D) denies everything not explicitly allowed

<details><summary>Answer</summary>

**D.** With no rule match — `deny`.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How many hosts are in a `/24` subnet?

- A) 254
- B) 256
- C) 255
- D) 250

<details><summary>Answer</summary>

**A.** Verified: `254 hosts`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does a bastion give?

- A) speeds up the network
- B) replaces the firewall
- C) a single hardened entry to management
- D) stores secrets

<details><summary>Answer</summary>

**C.** A log and hardened protection.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 What size is a WireGuard private key?

- A) 16 bytes
- B) 32 bytes
- C) 64 bytes
- D) 128 bytes

<details><summary>Answer</summary>

**B.** Curve25519; in Base64 — 44 characters.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 Which will the router choose among `/32`, `/24` and `/0` for an address in the `/32`?

- A) `/0`
- B) `/24`
- C) `/32`
- D) random

<details><summary>Answer</summary>

**C.** The longest prefix.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why does rule order matter?

- A) the first match wins
- B) the last match wins
- C) order does not matter
- D) the shortest wins

<details><summary>Answer</summary>

**A.** Specific denies go before general allows.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does zero trust mean for the internal network?

- A) full trust
- B) dropping encryption
- C) dropping rules
- D) authenticating each request even inside

<details><summary>Answer</summary>

**D.** NIST SP 800-207.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Why restrict outbound traffic?

- A) for speed
- B) against exfiltration and command-server contact
- C) for DNS
- D) for NAT

<details><summary>Answer</summary>

**B.** Often forgotten.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What is dangerous about "any → any temporarily"?

- A) nothing
- B) it is faster
- C) it gets forgotten and becomes permanent
- D) it encrypts

<details><summary>Answer</summary>

**C.** Rule review is needed.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 Which key-exchange primitive does WireGuard use?

- A) Curve25519 (X25519)
- B) RSA-2048
- C) DH-1024
- D) AES-ECB

<details><summary>Answer</summary>

**A.** Verified: the 32-byte shared secret matched.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What role does a peer's `AllowedIPs` play?

- A) only a cipher
- B) only a port
- C) only a name
- D) a filter for incoming addresses and a routing table

<details><summary>Answer</summary>

**D.** Cryptographic routing.
→ [Expert](expert.en.md)

</details>
