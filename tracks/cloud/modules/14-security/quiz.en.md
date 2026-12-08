---
title: "Quiz: 14 · Security"
lang: en
track: cloud
kind: module
doc: quiz
slug: 14-security
part: 3
tags: [security, zero-trust, private-link, encryption, defender-for-cloud]
versions: "Azure security services; Azure.Storage.Blobs 12.30.2; Azurite 3.38.0; .NET 11"
status: draft
updated: 2026-12-08
---

# Quiz: 14 · Security

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 In PaaS the operating system is maintained by:

- A) Nobody
- B) Microsoft
- C) The customer
- D) Both equally

<details><summary>Answer</summary>

**B.** In IaaS it is the customer.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 In SaaS, who is responsible for data access settings?

- A) The ISP
- B) The regulator
- C) The customer
- D) Microsoft

<details><summary>Answer</summary>

**C.** Data and access are always yours.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 "Assume breach" means:

- A) Do not defend
- B) Trust the internal network
- C) Turn off logs
- D) Limit damage as if a breach already happened

<details><summary>Answer</summary>

**D.** Hence segmentation and audit.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 After creating a private endpoint the public address:

- A) May still accept requests
- B) Is removed
- C) Becomes private
- D) Gets encrypted

<details><summary>Answer</summary>

**A.** Disable access separately.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 A Read-only SAS allows:

- A) Unlimited access
- B) Only reading that object until expiry
- C) Deleting the container
- D) Reading the whole account

<details><summary>Answer</summary>

**B.** Permissions and scope are signed.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Microsoft recommends for SAS:

- A) Sharing the account key
- B) A SAS with no expiry
- C) User delegation SAS
- D) A year-long account SAS

<details><summary>Answer</summary>

**C.** Signed through Entra ID, no account key.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Encryption at rest protects against:

- A) A user with a read role
- B) SQL injection
- C) A leaked SAS
- D) Access to media bypassing the service

<details><summary>Answer</summary>

**D.** Authorised callers get plaintext.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Secure score shows:

- A) Posture based on recommendations
- B) The number of attacks
- C) Cost
- D) SLA

<details><summary>Answer</summary>

**A.** It is a work list.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 A customer-managed key was disabled. After a while:

- A) A new key appears
- B) Data is inaccessible
- C) Nothing changes
- D) Data gets decrypted

<details><summary>Answer</summary>

**B.** Without the KEK the DEK cannot be unwrapped.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 The best limit on damage from a leaked CI secret:

- A) The secret in two places
- B) The Owner role
- C) A narrow role and no long-lived secrets
- D) A long password

<details><summary>Answer</summary>

**C.** Fewer rights, less damage.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Rotating a storage account key during an incident also:

- A) Deletes blobs
- B) Revokes Entra ID tokens
- C) Enables a WAF
- D) Revokes SAS signed with it

<details><summary>Answer</summary>

**D.** Mind legitimate clients.
→ [Expert theory](expert.en.md)

</details>
