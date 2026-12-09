---
title: "Post-quantum cryptography: basics"
lang: en
track: cryptography
kind: module
doc: basics
slug: 12-post-quantum
part: 3
tags: [security, cryptography, post-quantum, ml-kem, ml-dsa, crypto-agility]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Post-quantum cryptography: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [public-key cryptography](../05-asymmetric-encryption/basics.en.md) · **Time:** ~1 h

## Why it matters

A quantum computer able to break RSA-2048 does not exist yet. But traffic intercepted today can be stored and decrypted once it does, and replacing algorithms in large systems takes years.

## What is at risk

| Algorithm | Quantum attack | Outcome |
|---|---|---|
| RSA, DH, ECDH, ECDSA, Ed25519 | Shor | broken |
| AES, ChaCha20 | Grover | strength in bits is roughly halved in theory |
| SHA-2, SHA-3 | Grover and collision search | a long enough output holds |

```python
for bits in (128, 256):
    print(f"AES-{bits}: about 2^{bits // 2} quantum steps")
```

```text
AES-128: about 2^64 quantum steps
AES-256: about 2^128 quantum steps
```

This estimate favours the attacker: Grover's algorithm parallelizes poorly. AES-256 leaves a wide margin.

## ML-KEM: key encapsulation

From a public key the sender obtains a shared secret and a ciphertext; the receiver recovers the same secret with the private key.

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

## ML-DSA: signatures

The interface is the same as for an [ordinary signature](../06-digital-signatures/overview.en.md).

```python
from cryptography.exceptions import InvalidSignature
from cryptography.hazmat.primitives.asymmetric import mldsa

key = mldsa.MLDSA65PrivateKey.generate()
signature = key.sign(b"firmware 2.0")
print(len(key.public_key().public_bytes_raw()), len(signature))
key.public_key().verify(signature, b"firmware 2.0")
try:
    key.public_key().verify(signature, b"firmware 2.1")
except InvalidSignature:
    print("tampered")
```

```text
1952 3309
tampered
```

## Beginner mistakes

- ❌ "There are no quantum computers, no need to think" → ✅ consider how long data must stay secret.
- ❌ "AES must be replaced too" → ✅ the public-key part is the urgent one.
- ❌ Confusing post-quantum with quantum cryptography → ✅ the former runs on ordinary hardware.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Key exchange](../07-key-exchange/overview.en.md)

## Sources

- [FIPS 203: ML-KEM](https://csrc.nist.gov/pubs/fips/203/final)
- [FIPS 204: ML-DSA](https://csrc.nist.gov/pubs/fips/204/final)
- [cryptography: ML-KEM](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/mlkem/)
- [cryptography: ML-DSA](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/mldsa/)
