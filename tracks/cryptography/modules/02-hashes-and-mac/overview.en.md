---
title: "Hash functions and message authentication"
lang: en
track: cryptography
kind: module
doc: overview
slug: 02-hashes-and-mac
part: 1
levels: [1, 2, 3, 4]
tags: [security, cryptography, hashing, sha-256, hmac, merkle-tree]
versions: "Python 3.15"
status: verified
updated: 2026-12-09
---

# Hash functions and message authentication

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A cryptographic hash function turns data of any length into a fixed-length fingerprint from which the data cannot be recovered and for which other data cannot be fitted. The fingerprint shows that data did not change by accident. Against an attacker you need a key: HMAC confirms that a message was created by someone who knows the secret.

## Key ideas

- A secure hash: you cannot find a preimage, a second preimage or a collision.
- Changing one input bit changes about half of the output bits.
- A collision for an `n`-bit hash takes about `2^(n/2)` attempts.
- MD5 and SHA-1 are not fit for protection: collisions are built in practice.
- A hash without a key does not protect from tampering: the attacker recomputes it.
- HMAC is the standard way to get a MAC from a hash.
- Authentication codes are compared with `hmac.compare_digest`.

## Minimal example

```python
import hashlib
import hmac

message = b"amount=100"
print(hashlib.sha256(message).hexdigest()[:16])

key = b"k" * 32
tag = hmac.new(key, message, hashlib.sha256).digest()
print(hmac.compare_digest(tag, hmac.digest(key, message, "sha256")))
print(hmac.compare_digest(tag, hmac.digest(key, b"amount=900", "sha256")))
```

```text
e95a8448fe0cd731
True
False
```

## When to use and when not

- ✅ SHA-256 — checking file integrity against a fingerprint from a trusted source.
- ✅ HMAC — signing webhooks, cookies, links.
- ❌ A fast hash for passwords: you need [Argon2id, scrypt or PBKDF2](../04-password-storage/overview.en.md).
- ❌ `hash(key + message)` instead of HMAC.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | hash properties, SHA-256, files, HMAC |
| [2. Advanced](advanced.en.md) | birthday paradox, webhook verification, replay, Merkle tree |
| [3. Expert](expert.en.md) | constructions, length extension, reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn cryptography 02-hashes-and-mac level 5` |
| 6. Tests | not generated yet — `/learn cryptography 02-hashes-and-mac level 6` |

## Related materials

- Prerequisites: [01 · Cryptography basics](../01-crypto-basics/overview.en.md)
- Next: [03 · Symmetric encryption](../03-symmetric-encryption/overview.en.md)
- Hashes in data structures (a different task): [hash tables](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.en.md)
- [Byzantine faults](../../../distributed-systems/modules/15-byzantine-faults/overview.en.md)
