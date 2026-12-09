---
title: "Post-quantum cryptography"
lang: en
track: cryptography
kind: module
doc: overview
slug: 12-post-quantum
part: 3
levels: [1, 2, 3, 4]
tags: [security, cryptography, post-quantum, ml-kem, ml-dsa, crypto-agility]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Post-quantum cryptography

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A powerful enough quantum computer running Shor's algorithm would break RSA, Diffie-Hellman and elliptic curves. Post-quantum algorithms run on ordinary computers but rest on problems for which no quantum speed-up has been found. NIST has standardized ML-KEM, ML-DSA and SLH-DSA, and the migration is under way.

## Key ideas

- Public-key algorithms are at risk; symmetric ones and hashes mostly stand.
- "Harvest now, decrypt later" makes key exchange urgent today.
- ML-KEM is key encapsulation, ML-DSA and SLH-DSA are signatures.
- The migration goes through hybrids: classical plus post-quantum.
- Keys and signatures are much larger.
- Crypto agility and an inventory of what is used where are needed.

## Minimal example

```python
from cryptography.hazmat.primitives.asymmetric import mlkem

receiver = mlkem.MLKEM768PrivateKey.generate()
public_key = receiver.public_key()

shared, ciphertext = public_key.encapsulate()
print(len(public_key.public_bytes_raw()), len(ciphertext), len(shared))
print(receiver.decapsulate(ciphertext) == shared)
```

```text
1184 1088 32
True
```

## When to use and when not

- ✅ Data must stay secret for many years — hybrid key exchange now.
- ✅ New long-lived systems and firmware — design for replacing algorithms.
- ❌ Your own implementation of post-quantum algorithms.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | the threat, ML-KEM and ML-DSA in code |
| [2. Advanced](advanced.en.md) | sizes, hybrids, migration plan and timelines |
| [3. Expert](expert.en.md) | lattices, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn cryptography 12-post-quantum level 5` |
| 6. Tests | not generated yet — `/learn cryptography 12-post-quantum level 6` |

## Related materials

- Prerequisites: [05 · Public-key cryptography](../05-asymmetric-encryption/overview.en.md), [06 · Digital signatures](../06-digital-signatures/overview.en.md)
- Next: [13 · Applied protocols](../13-protocols/overview.en.md)
- Theory of hard problems: [theory of computation](../../../theory-of-computation/overview.en.md), [09 · complexity classes](../../../theory-of-computation/modules/09-complexity-classes/overview.en.md)
