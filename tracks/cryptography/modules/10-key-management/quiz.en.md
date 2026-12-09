---
title: "Quiz: key management"
lang: en
track: cryptography
kind: module
doc: quiz
slug: 10-key-management
part: 3
tags: [security, cryptography, key-management, kms, hsm, envelope-encryption, key-rotation]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Quiz: key management

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where should the master key live?

- A) in code
- B) in the same database as the data
- C) in a KMS or HSM
- D) in a file next to the backup

<details><summary>Answer</summary>

**C.** The other places are compromised together with the data.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is a DEK?

- A) the key that encrypts data
- B) the key that encrypts keys
- C) a signing key

<details><summary>Answer</summary>

**A.** The key that encrypts keys is the KEK; a signing key does not encrypt data.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What do you do if a secret reached a public repository?

<details><summary>Answer</summary>

Treat it as compromised: replace it, check its use, then clean the history.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does the code print?

```python
from cryptography.fernet import Fernet, MultiFernet

old, new = Fernet(Fernet.generate_key()), Fernet(Fernet.generate_key())
print(MultiFernet([new, old]).decrypt(old.encrypt(b"v")))
```

<details><summary>Answer</summary>

```text
b'v'
```

`MultiFernet` tries all the keys.

→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is re-encrypted when the KEK rotates?

- A) all the data
- B) only the wrapped DEKs
- C) nothing ever

<details><summary>Answer</summary>

**B.** The data itself is encrypted with the DEK, which did not change. Doing nothing means the old KEK version stays necessary forever.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select the properties of an HSM

- [ ] A) the key cannot be extracted
- [ ] B) operations are performed inside
- [ ] C) it protects against any abuse by the application

<details><summary>Answer</summary>

**A, B.** A compromised application can still ask to decrypt — permissions and logging are needed.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How do you erase a user's data from backups without rewriting them?

<details><summary>Answer</summary>

Encrypt their data with a separate key and destroy that key.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why pass the key number as AEAD associated data?

<details><summary>Answer</summary>

So that tampering with it is detected by the tag check.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 May a deactivated key decrypt?

<details><summary>Answer</summary>

Yes: it must not protect new data, but old data still has to be read.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

Design encryption of user files in a SaaS.

<details><summary>Key points of a good answer</summary>

- A DEK per file, a KEK per tenant in a KMS.
- The wrapped DEK and KEK version in metadata.
- Access by service identity, with a log.
- KEK rotation by rewrapping.
- Removing a tenant by destroying their KEK.

→ [Expert](expert.en.md)

</details>
