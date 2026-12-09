---
title: "Quiz: attacks and common mistakes"
lang: en
track: cryptography
kind: module
doc: quiz
slug: 11-attacks-and-pitfalls
part: 3
tags: [security, cryptography, padding-oracle, side-channel, nonce-reuse, replay]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Quiz: attacks and common mistakes

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does nonce reuse in CTR give?

- A) nothing if the key is long
- B) the XOR of the plaintexts
- C) the key itself

<details><summary>Answer</summary>

**B.** Key length does not help, and the key itself is not revealed.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which mode shows repetitions in the data?

- A) ECB
- B) GCM
- C) CTR

<details><summary>Answer</summary>

**A.** ECB encrypts equal blocks identically. GCM and CTR with a unique nonce give different results.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
import random

print(random.Random(5).random() == random.Random(5).random())
```

<details><summary>Answer</summary>

```text
True
```

One seed, one sequence.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Find the bug: `ciphertext = aes_ctr(key, iv=b"0" * 16, data)` for every message

<details><summary>Answer</summary>

A constant nonce: all messages are encrypted with one keystream. And there is no authentication.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does a padding oracle attack need?

- A) the key
- B) a distinguishable answer about padding validity
- C) a quantum computer

<details><summary>Answer</summary>

**B.** The attacker needs no key, and a quantum computer is irrelevant: ordinary requests are enough.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select the defenses against replay

- [ ] A) a message number
- [ ] B) a longer key
- [ ] C) an expiry

<details><summary>Answer</summary>

**A, C.** Key length has no effect on replay.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why must a response containing both a secret and a request parameter not be compressed?

<details><summary>Answer</summary>

The secret can be guessed from the size.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What protects against flipping ciphertext bits?

<details><summary>Answer</summary>

Authentication: AEAD or a MAC over the ciphertext.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What happens to an ECDSA key after two signatures with the same `k`?

<details><summary>Answer</summary>

It is computed from the two signatures with simple modular arithmetic.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

An API accepts an encrypted cookie: AES-CBC without a MAC, errors differ. What do you do?

<details><summary>Key points of a good answer</summary>

- Unify responses at once and limit the request rate.
- Move to AEAD with a format version.
- Rotate the key, since data may have been read or forged.
- Add a test that changing any byte is rejected.

→ [Expert](expert.en.md)

</details>
