---
title: "Attacks and common mistakes"
lang: en
track: cryptography
kind: module
doc: overview
slug: 11-attacks-and-pitfalls
part: 3
levels: [1, 2, 3, 4]
tags: [security, cryptography, padding-oracle, side-channel, nonce-reuse, replay]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Attacks and common mistakes

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Cryptography is usually broken not by cracking AES but by mistakes around it: a repeated nonce, decryption without authentication, distinguishable error messages, a weak random generator. Studying attacks shows why the rules of the previous modules are what they are. The examples attack only their own toy functions.

## Key ideas

- The weakest link is attacked, and it is rarely the algorithm.
- A repeated nonce destroys stream encryption.
- Encryption without authentication lets data be altered.
- Any difference in responses is information.
- Randomness must be cryptographic.
- Old protocol variants must be switched off, not kept "just in case".

## Minimal example

```python
from cryptography.hazmat.primitives.ciphers import Cipher, algorithms, modes

key, nonce = bytes(32), bytes(16)
ct = Cipher(algorithms.AES(key), modes.CTR(nonce)).encryptor().update(b"pay=0100")
forged = bytearray(ct)
forged[4] ^= ord("0") ^ ord("9")          # no key needed
print(Cipher(algorithms.AES(key), modes.CTR(nonce)).decryptor().update(bytes(forged)))
```

```text
b'pay=9100'
```

## When to use and when not

- ✅ For code review and design: check yourself against the list.
- ✅ In a training environment and in tests of your own systems.
- ❌ Against other people's systems without written permission.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | nonce reuse, ECB, weak randomness, tampering |
| [2. Advanced](advanced.en.md) | padding oracle, leaks through compression and time, downgrade |
| [3. Expert](expert.en.md) | k reuse in ECDSA, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn cryptography 11-attacks-and-pitfalls level 5` |
| 6. Tests | not generated yet — `/learn cryptography 11-attacks-and-pitfalls level 6` |

## Related materials

- Prerequisites: [03 · Symmetric encryption](../03-symmetric-encryption/overview.en.md), [06 · Digital signatures](../06-digital-signatures/overview.en.md)
- Next: [12 · Post-quantum cryptography](../12-post-quantum/overview.en.md)
- Attacks on applications: [JavaScript security](../../../javascript/modules/20-security/overview.en.md)
