---
title: "Quiz: pKI operations"
lang: en
track: infrastructure-security
kind: module
doc: quiz
slug: 13-pki-operations
part: 3
tags: [pki, certificate-authority, mtls, certificate-rotation, openssl, cert-manager, san, certificate-expiry, x509]
status: draft
updated: 2026-12-15
---

# Quiz: pKI operations

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a root CA?

- A) any server
- B) a client
- C) a trust anchor, a self-signed certificate
- D) a password

<details><summary>Answer</summary>

**C.** `CA:TRUE`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does a client check by SAN?

- A) the host name
- B) the lifetime
- C) the size
- D) the language

<details><summary>Answer</summary>

**A.** `hostname mismatch`.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `-attime` give in `openssl verify`?

- A) speed-up
- B) a new key
- C) encryption
- D) verification at a given moment

<details><summary>Answer</summary>

**D.** Simulating expiry.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does mTLS mean?

- A) one certificate
- B) mutual authentication by certificates
- C) no encryption
- D) server only

<details><summary>Answer</summary>

**B.** Both sides.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 Which outage is the most frequent?

- A) a disk failure
- B) a network failure
- C) an expired certificate
- D) a power failure

<details><summary>Answer</summary>

**C.** Expiry monitoring is needed.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 Where to keep the root key?

- A) in a repository
- B) offline or in an HSM
- C) on a server
- D) in chat

<details><summary>Answer</summary>

**B.** Rare use.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why short lifetimes?

- A) to pay more often
- B) for beauty
- C) for speed
- D) leaks and revocation lose significance

<details><summary>Answer</summary>

**D.** Automation is mandatory.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does cert-manager do?

- A) issues and renews certificates
- B) stores passwords
- C) scans images
- D) builds networks

<details><summary>Answer</summary>

**A.** `Certificate`, `Issuer`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Why are CRL/OCSP unreliable?

- A) too fast
- B) too big
- C) clients apply them inconsistently
- D) they are not

<details><summary>Answer</summary>

**C.** Short lifetimes are more reliable.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What must be monitored?

- A) colour
- B) the expiry of all certificates and chains
- C) only the root
- D) nothing

<details><summary>Answer</summary>

**B.** Including intermediates.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What did alert 116 mean in the example?

- A) a wrong password
- B) network unreachable
- C) lifetime expired
- D) a client certificate is required

<details><summary>Answer</summary>

**D.** `certificate required`.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What do `serverAuth` and `clientAuth` separate?

- A) certificate roles
- B) lifetimes
- C) names
- D) algorithms

<details><summary>Answer</summary>

**A.** With strict verification.
→ [Expert](expert.en.md)

</details>
