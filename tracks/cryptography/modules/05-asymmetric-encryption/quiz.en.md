---
title: "Quiz: public-key cryptography"
lang: en
track: cryptography
kind: module
doc: quiz
slug: 05-asymmetric-encryption
part: 2
tags: [security, cryptography, asymmetric-encryption, rsa, elliptic-curve, hpke, hybrid-encryption]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Quiz: public-key cryptography

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which key do you encrypt a message to Alice with?

- A) Alice's private key
- B) Alice's public key
- C) your private key
- D) your public key

<details><summary>Answer</summary>

**B.** Only Alice, the owner of the private key, can decrypt. A is not available to the sender, C and D do not let Alice decrypt.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What should be used for RSA encryption?

- A) no padding
- B) PKCS#1 v1.5
- C) OAEP
- D) CBC mode

<details><summary>Answer</summary>

**C.** A is malleable and deterministic, B is kept for old systems, D is a block cipher mode.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import padding, rsa

public_key = rsa.generate_private_key(public_exponent=65537, key_size=2048).public_key()
oaep = padding.OAEP(mgf=padding.MGF1(hashes.SHA256()), algorithm=hashes.SHA256(), label=None)
print(len(public_key.encrypt(b"a", oaep)), public_key.encrypt(b"a", oaep) == public_key.encrypt(b"a", oaep))
```

<details><summary>Answer</summary>

```text
256 False
```

The ciphertext is always the size of the modulus, and OAEP is randomized.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Why is a 1 MB file not encrypted with RSA directly?

<details><summary>Answer</summary>

The length is limited by the key size (190 bytes for RSA-2048 with SHA-256), and it is slow. A hybrid scheme is used.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Order the steps of hybrid encryption

- A) encrypt the symmetric key with the recipient's public key
- B) create a random symmetric key
- C) encrypt the data with it

<details><summary>Answer</summary>

**B, C, A.** C and A can swap, but the key must be created first.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select the true statements

- [ ] A) an X25519 key can sign a document
- [ ] B) HPKE performs key derivation and AEAD itself
- [ ] C) a message decrypted by HPKE in base mode confirms the sender
- [ ] D) a public key must come from a trusted source

<details><summary>Answer</summary>

**B, D.** X25519 is key exchange only; in base mode anyone can send a message.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How do you encrypt one file for three recipients?

<details><summary>Answer</summary>

Encrypt the file once with a random key and wrap that key three times, with each recipient's public key.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the problem

On every connection a client downloads the server's public key over HTTP and encrypts the password with it.

<details><summary>Answer</summary>

Nothing vouches for the key: a middleman replaces it with their own and reads the password. TLS with certificate verification or a pinned key is needed.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why must "textbook" RSA not be used?

<details><summary>Answer</summary>

It is deterministic (equal messages are visible) and multiplicative: a ciphertext can be altered so that the plaintext is multiplied by a chosen number.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

Backups are encrypted with a public key, the private one is offline. What does this give and what not?

<details><summary>Key points of a good answer</summary>

- A compromised backup server can create new copies but not read old ones.
- The authenticity of copies is not guaranteed: a signature is needed.
- There is no forward secrecy: stealing the offline key opens everything.
- Losing the key means losing the copies: a plan for storing it and testing restores is needed.

</details>
