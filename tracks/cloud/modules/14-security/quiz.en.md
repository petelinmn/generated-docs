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
updated: 2026-12-07
---

# Quiz: 14 · Security

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 In SaaS, who is responsible for data access settings?

- A) The regulator
- B) The customer
- C) Microsoft
- D) The ISP

<details><summary>Answer</summary>

**B.** Data and access are always yours.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 "Assume breach" means:

- A) Trust the internal network
- B) Turn off logs
- C) Limit damage as if a breach already happened
- D) Do not defend

<details><summary>Answer</summary>

**C.** Hence segmentation and audit.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 After creating a private endpoint the public address:

- A) Is removed
- B) Becomes private
- C) Gets encrypted
- D) May still accept requests

<details><summary>Answer</summary>

**D.** Disable access separately.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 A Read-only SAS allows:

- A) Only reading that object until expiry
- B) Deleting the container
- C) Reading the whole account
- D) Unlimited access

<details><summary>Answer</summary>

**A.** Permissions and scope are signed.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Microsoft recommends for SAS:

- A) A SAS with no expiry
- B) User delegation SAS
- C) A year-long account SAS
- D) Sharing the account key

<details><summary>Answer</summary>

**B.** Signed through Entra ID, no account key.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Encryption at rest protects against:

- A) SQL injection
- B) A leaked SAS
- C) Access to media bypassing the service
- D) A user with a read role

<details><summary>Answer</summary>

**C.** Authorised callers get plaintext.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Secure score shows:

- A) The number of attacks
- B) Cost
- C) SLA
- D) Posture based on recommendations

<details><summary>Answer</summary>

**D.** It is a work list.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A customer-managed key was disabled. After a while:

- A) Data is inaccessible
- B) Nothing changes
- C) Data gets decrypted
- D) A new key appears

<details><summary>Answer</summary>

**A.** Without the KEK the DEK cannot be unwrapped.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 The best limit on damage from a leaked CI secret:

- A) The Owner role
- B) A narrow role and no long-lived secrets
- C) A long password
- D) The secret in two places

<details><summary>Answer</summary>

**B.** Fewer rights, less damage.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Rotating a storage account key during an incident also:

- A) Revokes Entra ID tokens
- B) Enables a WAF
- C) Revokes SAS signed with it
- D) Deletes blobs

<details><summary>Answer</summary>

**C.** Mind legitimate clients.
→ [Expert theory](expert.en.md)

</details>
