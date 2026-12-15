---
title: "Quiz: secrets management"
lang: en
track: infrastructure-security
kind: module
doc: quiz
slug: 04-secrets-management
part: 1
tags: [secrets-management, vault, shamir-secret-sharing, envelope-encryption, dynamic-secrets, secret-rotation, secret-scanning, kms]
status: draft
updated: 2026-12-15
---

# Quiz: secrets management

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where must secrets NOT be kept?

- A) in a secrets store
- B) in a cloud secret manager
- C) in code and a repository
- D) in a KMS

<details><summary>Answer</summary>

**C.** Git history keeps the value.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does the master key encrypt in envelope encryption?

- A) the data keys
- B) every byte of data
- C) only names
- D) logs

<details><summary>Answer</summary>

**A.** Changing the master key is cheap.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How many shares are needed in a 3-of-5 scheme?

- A) 5
- B) 1
- C) 4
- D) any 3

<details><summary>Answer</summary>

**D.** Verified: 2 shares do not give the key.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is a dynamic secret?

- A) a secret in code
- B) credentials on request with a limited lifetime
- C) a shared password
- D) a file

<details><summary>Answer</summary>

**B.** Expires by lease.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 What to do with a secret that got into Git?

- A) nothing
- B) rename the file
- C) revoke and issue a new one
- D) reboot

<details><summary>Answer</summary>

**C.** Removal from history is not enough.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 What does AAD give in AES-GCM?

- A) compression
- B) binding the ciphertext to a context
- C) speed
- D) key length

<details><summary>Answer</summary>

**B.** A different context — `InvalidTag`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Is a Kubernetes Secret encrypted by default?

- A) yes, AES
- B) yes, RSA
- C) yes, TLS
- D) no, only Base64

<details><summary>Answer</summary>

**D.** Enable encryption in etcd.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is good about dynamic secrets?

- A) they expire themselves and are unique per request
- B) need no store
- C) are not logged
- D) are eternal

<details><summary>Answer</summary>

**A.** Rotation is not needed.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Where is it better to get cloud access in CI?

- A) from a shared key in the repository
- B) from a file
- C) short-lived tokens via OIDC
- D) from chat

<details><summary>Answer</summary>

**C.** Do not store keys.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What is wrong with secrets in environment variables?

- A) they are slow
- B) they end up in dumps, logs and child processes
- C) they are short
- D) they are encrypted

<details><summary>Answer</summary>

**B.** Access control is needed.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What happens when a nonce repeats in AES-GCM under one key?

- A) nothing
- B) the ciphertext compresses
- C) the key changes
- D) data and the authentication key are exposed

<details><summary>Answer</summary>

**D.** Hence a random nonce and a key per record.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why is Shamir's scheme secure with k−1 shares?

- A) k−1 points do not determine the polynomial — all secret values are equally likely
- B) shares are encrypted
- C) k−1 shares are too few to compute
- D) the secret is stored separately

<details><summary>Answer</summary>

**A.** Information-theoretic security.
→ [Expert](expert.en.md)

</details>
