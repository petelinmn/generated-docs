---
title: "Symmetric encryption"
lang: en
track: cryptography
kind: module
doc: overview
slug: 03-symmetric-encryption
part: 1
levels: [1, 2, 3, 4]
tags: [security, cryptography, encryption, aes-gcm, aead, nonce]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Symmetric encryption

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

In symmetric encryption the same secret key encrypts and decrypts. The modern choice is authenticated encryption (AEAD), which hides data and detects any change at the same time: AES-GCM or ChaCha20-Poly1305. The main operating rule: a "key and nonce" pair must never repeat.

## Key ideas

- AES is a block cipher with a 128-bit block and a key of 128, 192 or 256 bits.
- The mode defines how the cipher is applied to long data; ECB reveals repetitions.
- AEAD returns a ciphertext with a tag and rejects modified data.
- A nonce is not secret but is unique for every message under that key.
- Associated data (AAD) is not encrypted but is protected from tampering.
- A key is random bytes, not a password.
- For simple tasks there is the high-level `Fernet`.

## Minimal example

```python
import os
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

key = AESGCM.generate_key(bit_length=256)
nonce = os.urandom(12)                       # new for every message
box = AESGCM(key)

sealed = box.encrypt(nonce, b"secret", b"user=42")
print(len(sealed), box.decrypt(nonce, sealed, b"user=42"))
```

```text
22 b'secret'
```

22 bytes are 6 bytes of ciphertext and 16 bytes of tag.

## When to use and when not

- ✅ Data encrypted and read by one system or by parties with a shared key.
- ✅ Fast encryption of large volumes.
- ❌ Network transport: use TLS.
- ❌ User passwords: they are not encrypted but hashed with a slow function.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | AES-GCM, nonce, tag, `Fernet` |
| [2. Advanced](advanced.en.md) | modes, the danger of nonce reuse, AAD, record format, key rotation |
| [3. Expert](expert.en.md) | how GCM works, limits, reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn cryptography 03-symmetric-encryption level 5` |
| 6. Tests | not generated yet — `/learn cryptography 03-symmetric-encryption level 6` |

## Related materials

- Prerequisites: [01 · Cryptography basics](../01-crypto-basics/overview.en.md), [02 · Hash functions and MAC](../02-hashes-and-mac/overview.en.md)
- Next: [04 · Password storage and key derivation](../04-password-storage/overview.en.md)
- Encryption in infrastructure: [cloud security](../../../cloud/modules/14-security/overview.en.md), [PostgreSQL security](../../../postgresql/modules/13-security/overview.en.md)
