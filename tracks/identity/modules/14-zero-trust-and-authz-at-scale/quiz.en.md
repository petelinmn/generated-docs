---
title: "Quiz: zero Trust and authorization at scale"
lang: en
track: identity
kind: module
doc: quiz
slug: 14-zero-trust-and-authz-at-scale
part: 3
tags: [zero-trust, policy-engine, opa, cedar, zanzibar, rebac, pdp-pep, continuous-verification, authorization-at-scale]
status: draft
updated: 2026-12-15
---

# Quiz: zero Trust and authorization at scale

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does Zero Trust assert?

- A) inside the network we trust
- B) a VPN is enough
- C) every request is verified, rights are minimal
- D) a password once is enough

<details><summary>Answer</summary>

**C.** NIST SP 800-207.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does a PEP do?

- A) enforces the decision in the service
- B) stores the policy
- C) issues tokens
- D) encrypts the disk

<details><summary>Answer</summary>

**A.** The PDP makes the decision.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What wins in a `permit`/`forbid` conflict?

- A) `permit`
- B) the first rule
- C) the last rule
- D) `forbid`

<details><summary>Answer</summary>

**D.** Verified: `DENY (high-risk-session)`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What if there is no `permit`?

- A) allow
- B) a default refusal
- C) ask the user
- D) return a network error

<details><summary>Answer</summary>

**B.** Verified: `DENY (no matching permit)`.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 What are OPA and Cedar called?

- A) databases
- B) identity providers
- C) policy engines
- D) gateways

<details><summary>Answer</summary>

**C.** They make decisions by a policy.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 Why is a decision cache dangerous?

- A) it speeds up
- B) it encrypts
- C) it takes memory
- D) it may return a decision that held before a right was revoked

<details><summary>Answer</summary>

**D.** Verified: `cached answer: True | fresh answer: False`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What to do by default when the PDP is unavailable?

- A) allow everything
- B) close access (fail closed)
- C) wait forever
- D) disable the log

<details><summary>Answer</summary>

**B.** For critical availability — a limited cache.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What are consistency tokens (zookies) for?

- A) for reads not older than a given point
- B) for encryption
- C) for compression
- D) for sign-in

<details><summary>Answer</summary>

**A.** They solve the "new enemy problem".
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Where to take attributes for a policy?

- A) from client headers
- B) from comments
- C) from trusted sources
- D) from the URL

<details><summary>Answer</summary>

**C.** Client data is untrustworthy.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 Where to begin adoption?

- A) with disabling logs
- B) with an inventory and an observation mode
- C) with blocking everything
- D) with buying a product

<details><summary>Answer</summary>

**B.** Then default deny for the critical.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What mechanism limits the graph traversal depth in the model?

- A) no limit
- B) random choice
- C) the time of day
- D) the `depth` parameter with a limit

<details><summary>Answer</summary>

**D.** Otherwise a cycle hangs the check.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Can Zero Trust be "bought"?

- A) no, it is an architecture principle
- B) yes, with one device
- C) yes, with a licence
- D) yes, a VPN

<details><summary>Answer</summary>

**A.** Products only help.
→ [Expert](expert.en.md)

</details>
