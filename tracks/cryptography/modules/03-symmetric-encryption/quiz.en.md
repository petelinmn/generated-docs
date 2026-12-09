---
title: "Quiz: symmetric encryption"
lang: en
track: cryptography
kind: module
doc: quiz
slug: 03-symmetric-encryption
part: 1
tags: [security, cryptography, encryption, aes-gcm, aead, nonce]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Quiz: symmetric encryption

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is needed to decrypt AES-GCM?

- A) only the key
- B) the key, the nonce and the ciphertext with the tag (and the same AAD)
- C) public and private keys
- D) the user's password

<details><summary>Answer</summary>

**B.** C belongs to public-key cryptography.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What happens when one bit of a GCM ciphertext is changed?

- A) one bit of the result changes
- B) decryption rejects the message
- C) garbage is returned without an error
- D) nothing

<details><summary>Answer</summary>

**B.** The tag does not match, you get `InvalidTag`.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
from cryptography.fernet import Fernet

f = Fernet(Fernet.generate_key())
print(f.decrypt(f.encrypt(b"ok")))
```

<details><summary>Answer</summary>

```text
b'ok'
```

One key encrypts and decrypts.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Find the bug

```python
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

box = AESGCM(AESGCM.generate_key(256))
NONCE = b"\x00" * 12

def seal(data):
    return NONCE + box.encrypt(NONCE, data, None)

print(len(seal(b"abc")))
```

<details><summary>Answer</summary>

A constant nonce. Use `nonce = os.urandom(12)` inside `seal`.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which modes do not detect tampering by themselves?

- [ ] A) CBC
- [ ] B) CTR
- [ ] C) GCM
- [ ] D) ECB

<details><summary>Answer</summary>

**A, B, D.** Of the list only GCM authenticates data.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why pass the user identifier in AAD?

- A) to encrypt it
- B) so that the ciphertext cannot be moved into another user's record
- C) to make the nonce unique
- D) to shorten the tag

<details><summary>Answer</summary>

**B.** AAD is not encrypted but is part of the tag check.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does ECB mode reveal in an image with large flat areas?

<details><summary>Answer</summary>

The outlines: equal blocks of pixels turn into equal blocks of ciphertext.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How do you organize key changes?

<details><summary>Answer</summary>

Store the key identifier together with the nonce and ciphertext (protecting it as AAD), encrypt new data with the new key and re-encrypt old data gradually.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does `AESGCMSIV` give?

- A) removes the need for a key
- B) on nonce reuse reveals only that the messages are identical
- C) hides the length
- D) works without a tag

<details><summary>Answer</summary>

**B.** This is resistance to nonce misuse, not a reason to reuse it on purpose.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

How do you encrypt a 50 GB file?

<details><summary>Key points of a good answer</summary>

- Do not hold everything in memory: split into chunks.
- Each chunk has a unique nonce, its number and a last-chunk flag in AAD.
- Protection against reordering and truncation.
- A ready format or library is better than your own scheme.

</details>
