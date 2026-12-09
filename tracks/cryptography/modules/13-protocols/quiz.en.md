---
title: "Quiz: applied protocols"
lang: en
track: cryptography
kind: module
doc: quiz
slug: 13-protocols
part: 3
tags: [security, cryptography, end-to-end-encryption, secret-sharing, zero-knowledge]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Quiz: applied protocols

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Who can read messages under end-to-end encryption?

- A) the server and participants
- B) participants only
- C) the network provider

<details><summary>Answer</summary>

**B.** Only the participants' devices hold the keys; the server and the provider see ciphertext and metadata.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does the symmetric ratchet give?

- A) stealing the current key does not reveal past messages
- B) protection of future messages after the state is stolen
- C) authentication of the peer

<details><summary>Answer</summary>

**A.** B requires a new key exchange.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How many shares are needed with XOR splitting into 5 parts?

<details><summary>Answer</summary>

All five.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does the code print?

```python
a, b = 0b1010, 0b0110
print((a ^ b) ^ b == a)
```

<details><summary>Answer</summary>

```text
True
```

XOR with the same value cancels itself.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Select what is true about 3-of-5 Shamir

- [ ] A) any three shares restore the secret
- [ ] B) two shares reveal half of the secret
- [ ] C) a wrong share is detected automatically

<details><summary>Answer</summary>

**A.** Two reveal nothing, and the scheme does not check integrity.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does the Diffie-Hellman ratchet add?

<details><summary>Answer</summary>

Fresh entropy: after a new exchange whoever stole the earlier state no longer knows the keys.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why randomness in a commitment?

<details><summary>Answer</summary>

Without it a value from a small set is found by trying them all.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why MLS if you can encrypt to each separately?

<details><summary>Answer</summary>

The pairwise scheme grows linearly; a key tree updates the group in `log n`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why is reusing the one-time value in the Schnorr protocol fatal?

<details><summary>Answer</summary>

Two responses to different challenges give a linear system from which the secret is found.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

How would you design recovery of a company's master key?

<details><summary>Key points of a good answer</summary>

- A threshold, for example 3 of 5, with different people and places.
- Integrity checks of shares.
- Regular recovery drills.
- Replacing shares when a custodian leaves (and rotating the key if shares may have been copied).
- A log of every assembly.

→ [Expert](expert.en.md)

</details>
