---
title: "Key exchange"
lang: en
track: cryptography
kind: module
doc: overview
slug: 07-key-exchange
part: 2
levels: [1, 2, 3, 4]
tags: [security, cryptography, key-exchange, diffie-hellman, x25519, forward-secrecy]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Key exchange

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The Diffie-Hellman protocol lets two parties obtain a shared secret over an open channel: an eavesdropper sees everything sent but cannot compute the secret. Today this is usually ECDH on the X25519 curve. By itself the exchange does not tell you whom you are doing it with, so it is always combined with authentication.

## Key ideas

- The parties exchange public values only.
- The raw shared secret is passed through a KDF.
- Without authentication a man-in-the-middle attack is possible.
- One-time (ephemeral) keys give forward secrecy.
- X25519 is the default choice.
- The transcript of the exchange is bound to the derived keys and to the signature.
- Hybrid schemes with ML-KEM protect against a quantum computer.

## Minimal example

```python
from cryptography.hazmat.primitives.asymmetric import x25519

alice = x25519.X25519PrivateKey.generate()
bob = x25519.X25519PrivateKey.generate()

secret_a = alice.exchange(bob.public_key())
secret_b = bob.exchange(alice.public_key())
print(secret_a == secret_b, len(secret_a))
```

```text
True 32
```

## When to use and when not

- ✅ Session keys must be established between two online participants.
- ✅ Forward secrecy is needed.
- ❌ The recipient is offline and you just need to encrypt for them: [HPKE](../05-asymmetric-encryption/overview.en.md) is more convenient.
- ❌ Your own protocol on top of the exchange where [TLS](../09-tls/overview.en.md) fits.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | the Diffie-Hellman idea, X25519, KDF, man in the middle |
| [2. Advanced](advanced.en.md) | authenticated exchange, forward secrecy, transcript |
| [3. Expert](expert.en.md) | groups and curves, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn cryptography 07-key-exchange level 5` |
| 6. Tests | not generated yet — `/learn cryptography 07-key-exchange level 6` |

## Related materials

- Prerequisites: [05 · Public-key cryptography](../05-asymmetric-encryption/overview.en.md), [04 · HKDF](../04-password-storage/overview.en.md)
- Next: [08 · PKI and certificates](../08-pki-and-certificates/overview.en.md)
- Where it works: [computer networks](../../../networks/overview.en.md), [SSH in Linux](../../../linux/modules/16-security/overview.en.md)
