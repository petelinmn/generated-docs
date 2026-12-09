---
title: "Quiz: post-quantum cryptography"
lang: en
track: cryptography
kind: module
doc: quiz
slug: 12-post-quantum
part: 3
tags: [security, cryptography, post-quantum, ml-kem, ml-dsa, crypto-agility]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Quiz: post-quantum cryptography

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is most at risk?

- A) AES-256
- B) SHA-256
- C) RSA-4096

<details><summary>Answer</summary>

**C.** RSA key length does not save it from Shor's algorithm.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is ML-KEM for?

- A) signing
- B) obtaining a shared secret
- C) hashing

<details><summary>Answer</summary>

**B.** ML-DSA and SLH-DSA are for signatures; hashing is the job of SHA-2 and SHA-3.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Do you need a quantum computer to use ML-KEM?

<details><summary>Answer</summary>

No, these are ordinary algorithms.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does the code print?

```python
from cryptography.hazmat.primitives.asymmetric import mlkem

key = mlkem.MLKEM768PrivateKey.generate()
secret, ciphertext = key.public_key().encapsulate()
print(len(secret), len(ciphertext))
```

<details><summary>Answer</summary>

```text
32 1088
```

The secret is 32 bytes, an ML-KEM-768 ciphertext is 1088.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Select what is true about a hybrid

- [ ] A) the secret is derived from both parts
- [ ] B) breaking one is enough
- [ ] C) messages become larger

<details><summary>Answer</summary>

**A, C.** Both must be broken.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What happens after 2035 under NIST IR 8547?

<details><summary>Answer</summary>

Quantum-vulnerable public-key algorithms are disallowed under NIST standards.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Which data should move first?

<details><summary>Answer</summary>

Data that must stay secret for long and travels over channels that may be recorded.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does crypto agility look like in practice?

<details><summary>Answer</summary>

An algorithm identifier in the format, an allow-list at the verifier, no hard-coded sizes.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Decapsulating a damaged ML-KEM ciphertext raised no exception. Is that a bug?

<details><summary>Answer</summary>

No: it is implicit rejection. A different secret is produced, and the protocol detects the mismatch.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

Devices with firmware will live 15 years. What do you design in?

<details><summary>Key points of a good answer</summary>

- Verification of a post-quantum (or hybrid) firmware signature.
- The ability to replace keys and algorithms by update.
- Memory headroom for large keys and signatures.
- A protected bootloader and no downgrade.

→ [Expert](expert.en.md)

</details>
