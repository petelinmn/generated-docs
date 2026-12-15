---
title: "Quiz: infrastructure security fundamentals"
lang: en
track: infrastructure-security
kind: module
doc: quiz
slug: 01-fundamentals
part: 1
tags: [infrastructure-security, attack-surface, defense-in-depth, least-privilege, shared-responsibility, threat-model, risk]
status: draft
updated: 2026-12-15
---

# Quiz: infrastructure security fundamentals

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What reduces the attack surface?

- A) more services
- B) closing unneeded ports and interfaces
- C) more administrators
- D) disabling logs

<details><summary>Answer</summary>

**B.** The unneeded is closed.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is risk in the simple model?

- A) impact minus likelihood
- B) only likelihood
- C) only impact
- D) likelihood × impact

<details><summary>Answer</summary>

**D.** Verified: 5 × 4 = 20.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Why several protection layers?

- A) the failure of one does not lead to compromise
- B) to make life harder
- C) to replace monitoring
- D) to save money

<details><summary>Answer</summary>

**A.** Defence in depth.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Who is responsible for access configuration in the cloud?

- A) the provider
- B) nobody
- C) you
- D) the government

<details><summary>Answer</summary>

**C.** Shared responsibility.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 What does "secure by default" mean?

- A) everything is open
- B) the system is closed, opened explicitly
- C) a default password
- D) no logs

<details><summary>Answer</summary>

**B.** Closed until opened.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 When does the independent-layers formula overstate protection?

- A) with three layers
- B) with HTTPS
- C) with monitoring
- D) with a common point of failure

<details><summary>Answer</summary>

**D.** Verified: 99.9% → 94.9%.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is STRIDE?

- A) a classification of threats
- B) an encryption protocol
- C) a port scanner
- D) a password standard

<details><summary>Answer</summary>

**A.** Spoofing, tampering, repudiation, disclosure, denial of service, elevation of privilege.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why must environments be separated?

- A) for beauty
- B) for speed
- C) so that a mistake does not affect production
- D) to save licences

<details><summary>Answer</summary>

**C.** Different accounts, secrets, networks.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Why is a risk register without owners useless?

- A) it is too short
- B) nobody is responsible for fixing
- C) it is encrypted
- D) auditors do not need it

<details><summary>Answer</summary>

**B.** A responsible person and a date are needed.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What best characterizes security?

- A) a one-off setup
- B) buying a product
- C) a certificate
- D) a continuous process

<details><summary>Answer</summary>

**D.** Updates, monitoring, response.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 Which Saltzer–Schroeder principle requires checking every access?

- A) open design
- B) economy of mechanism
- C) complete mediation
- D) psychological acceptability

<details><summary>Answer</summary>

**C.** The basis of Zero Trust.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why is a "closed perimeter" not enough?

- A) after a breach everything inside is open
- B) a perimeter always breaks
- C) it does not work with the cloud
- D) it is forbidden

<details><summary>Answer</summary>

**A.** Segmentation and checks inside are needed.
→ [Expert](expert.en.md)

</details>
