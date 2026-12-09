---
title: "Quiz: key exchange"
lang: en
track: cryptography
kind: module
doc: quiz
slug: 07-key-exchange
part: 2
tags: [security, cryptography, key-exchange, diffie-hellman, x25519, forward-secrecy]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Quiz: key exchange

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is sent over the network in a Diffie-Hellman exchange?

- A) the shared secret in encrypted form
- B) public values only
- C) private keys
- D) a password

<details><summary>Answer</summary>

**B.** The secret is not sent at all: each side computes it itself.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does the code print?

```python
p, g = 23, 5
print(pow(pow(g, 3, p), 4, p) == pow(pow(g, 4, p), 3, p))
```

<details><summary>Answer</summary>

```text
True
```

Both sides compute `g^12 mod p`.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does an exchange without authentication not protect against?

- A) passive eavesdropping
- B) an active middleman

<details><summary>Answer</summary>

**B.** A passive observer will not learn the secret, while a middleman replaces the public values.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Why HKDF after the exchange?

<details><summary>Answer</summary>

To get uniformly random keys and different keys for different purposes from one secret.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which scheme gives forward secrecy?

- A) the client encrypts the session key with the server's public RSA key
- B) both sides use permanent ECDH keys
- C) ephemeral ECDH, with the server signing the transcript

<details><summary>Answer</summary>

**C.** In A and B stealing a long-term key reveals recorded sessions.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the problem

The server signs only its own ephemeral public key.

<details><summary>Answer</summary>

The signature is not tied to the session: whoever once obtains the ephemeral private key can keep replaying this pair of key and signature. The whole transcript is signed, including the client's values.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What goes into `info` when deriving keys?

<details><summary>Answer</summary>

The protocol version and the public values of both sides in an unambiguous order.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why are the keys for the two directions different?

<details><summary>Answer</summary>

Each side keeps its own nonce counters; a shared key would lead to a repeated key and nonce pair.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 The peer sent the public value 1. What is the secret?

<details><summary>Answer</summary>

One, whatever your secret is. Such values must be rejected.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

Why a hybrid X25519 + ML-KEM exchange rather than ML-KEM alone?

<details><summary>Key points of a good answer</summary>

- New schemes have been studied less than classical ones.
- The secret is derived from both parts: the strength of one is enough.
- The price is a few kilobytes in the handshake.
- The motivation is "record now, decrypt later".

</details>
