---
title: "Quiz: digital signatures"
lang: en
track: cryptography
kind: module
doc: quiz
slug: 06-digital-signatures
part: 2
tags: [security, cryptography, digital-signature, ed25519, ecdsa, rsa, jwt]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Quiz: digital signatures

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which key verifies a signature?

- A) the sender's private key
- B) the sender's public key
- C) the recipient's public key
- D) a shared secret

<details><summary>Answer</summary>

**B.** The private one signs, the recipient's key is for encrypting to them, a shared secret is a MAC.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does a signature not give?

- A) integrity
- B) authenticity
- C) secrecy
- D) verification without a secret

<details><summary>Answer</summary>

**C.** Signed data stays readable.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
from cryptography.hazmat.primitives.asymmetric import ed25519

key = ed25519.Ed25519PrivateKey.generate()
signature = key.sign(b"a" * 10_000)
print(len(signature), key.public_key().verify(signature, b"a" * 10_000))
```

<details><summary>Answer</summary>

```text
64 None
```

The length of an Ed25519 signature does not depend on the message, and `verify` returns nothing on success.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Why does a SHA-256 next to a file on the same server not protect against replacement?

<details><summary>Answer</summary>

Anyone can compute a hash: whoever replaces the file replaces the hash. A signature with a trusted public key is needed.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Find the bug

```python
def verify(public_key, algorithms, header, signature, data):
    algorithm = algorithms[header["alg"]]
    return algorithm.verify(public_key, signature, data)
```

<details><summary>Answer</summary>

The sender of the token chooses the algorithm. The verifier must set the allowed algorithms for this key itself and reject the rest.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select everything that must be checked in a JWT

- [ ] A) the signature with the expected algorithm
- [ ] B) expiry
- [ ] C) the audience (`aud`)
- [ ] D) that the payload cannot be decoded without a key

<details><summary>Answer</summary>

**A, B, C.** Anyone can read the payload of a signed JWT.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why sign a manifest with hashes?

<details><summary>Answer</summary>

One signature protects the whole set of files, their names and composition; a file cannot be replaced or swapped unnoticed.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Which signature is the shortest at comparable strength?

- A) RSA-3072
- B) Ed25519
- C) ML-DSA-65

<details><summary>Answer</summary>

**B.** 64 bytes against 384 and 3309.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why did a signature stop verifying after a proxy "reformatted" the JSON?

<details><summary>Answer</summary>

Bytes are signed, not meaning. Whitespace or key order changed, so the digest changed.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

Design update verification for an application with the ability to replace the key.

<details><summary>Key points of a good answer</summary>

- Public keys are built into the application, a signature carries a key identifier.
- A manifest is signed: version, platform, hashes, expiry.
- Downgrade to an old version is forbidden.
- A backup offline key signs the introduction of a new one.
- Any verification error means refusing the update.

</details>
