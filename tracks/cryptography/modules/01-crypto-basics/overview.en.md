---
title: "Cryptography basics and threat model"
lang: en
track: cryptography
kind: module
doc: overview
slug: 01-crypto-basics
part: 1
levels: [1, 2, 3, 4]
tags: [security, cryptography, threat-model, randomness, encoding]
versions: "Python 3.15"
status: verified
updated: 2026-12-09
---

# Cryptography basics and threat model

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Cryptography solves specific problems: no outsider can read, nobody can alter unnoticed, the sender is who they claim to be. Before choosing an algorithm you need to understand what you protect and from whom. Many failures come from confusing encoding, hashing and encryption, or from predictable randomness.

## Key ideas

- Confidentiality, integrity and authenticity are different properties; encryption by itself gives only the first.
- Encoding (Base64) is reversible without a key and protects nothing.
- Hashing is one-way, encryption is reversible with the key.
- Kerckhoffs's principle: security rests on the secrecy of the key, not of the algorithm.
- Keys and tokens come from a cryptographic generator (`secrets`), not from `random`.
- A threat model describes what you protect, who attacks and what they can do.
- Do not invent your own algorithms and protocols.

## Minimal example

```python
import base64
import hashlib
import secrets

data = b"secret"
print(base64.b64decode(base64.b64encode(data)))   # no key needed
print(len(hashlib.sha256(data).digest()))         # one-way digest
print(len(secrets.token_bytes(32)))               # a 256-bit random key
```

```text
b'secret'
32
32
```

## When to use and when not

- ✅ TLS for transport, a proven library for storing sensitive data.
- ✅ `secrets` for tokens, reset codes, keys.
- ❌ Base64 or XOR with a "password" instead of encryption.
- ❌ Encryption as a replacement for access control.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | security goals, encoding, hashing, encryption, randomness |
| [2. Advanced](advanced.en.md) | threat model, XOR and the one-time pad, attacker capabilities |
| [3. Expert](expert.en.md) | security strength, attack models, reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn cryptography 01-crypto-basics level 5` |
| 6. Tests | not generated yet — `/learn cryptography 01-crypto-basics level 6` |

## Related materials

- Next: [02 · Hash functions and message authentication](../02-hashes-and-mac/overview.en.md)
- Security in architecture: [system design](../../../system-design/modules/15-security-architecture/overview.en.md)
- Application security: [JavaScript](../../../javascript/modules/20-security/overview.en.md), [Linux](../../../linux/modules/16-security/overview.en.md)
- Application security: [Security basics and threat modelling](../../../application-security/modules/01-security-basics/overview.en.md)
