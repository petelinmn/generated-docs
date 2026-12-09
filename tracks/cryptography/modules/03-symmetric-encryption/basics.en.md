---
title: "Symmetric encryption: basics"
lang: en
track: cryptography
kind: module
doc: basics
slug: 03-symmetric-encryption
part: 1
tags: [security, cryptography, encryption, aes-gcm, aead, nonce]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Symmetric encryption: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [cryptography basics](../01-crypto-basics/basics.en.md), `pip install cryptography` · **Time:** ~1 h

## Why it matters

A file, a backup or a database field must be stored so that without the key it is useless.

## AES-GCM

```python
import os
from cryptography.exceptions import InvalidTag
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

key = AESGCM.generate_key(bit_length=256)
box = AESGCM(key)
nonce = os.urandom(12)
sealed = box.encrypt(nonce, b"balance=100", None)

tampered = bytes([sealed[0] ^ 1]) + sealed[1:]
try:
    box.decrypt(nonce, tampered, None)
except InvalidTag:
    print("InvalidTag")
print(box.decrypt(nonce, sealed, None))
```

```text
InvalidTag
b'balance=100'
```

One bit changed, and decryption rejects the whole message.

Decryption needs the key, the nonce and the ciphertext. The nonce is stored next to the ciphertext, the key apart.

## ChaCha20-Poly1305

The same interface, a different cipher; it is fast where there is no hardware AES support.

```python
import os
from cryptography.hazmat.primitives.ciphers.aead import ChaCha20Poly1305

box = ChaCha20Poly1305(ChaCha20Poly1305.generate_key())
nonce = os.urandom(12)
print(box.decrypt(nonce, box.encrypt(nonce, b"hi", None), None))
```

```text
b'hi'
```

## Fernet: everything already chosen

```python
from cryptography.fernet import Fernet, InvalidToken

f = Fernet(Fernet.generate_key())
token = f.encrypt(b"secret")
print(f.decrypt(token))
try:
    Fernet(Fernet.generate_key()).decrypt(token)
except InvalidToken:
    print("InvalidToken")
```

```text
b'secret'
InvalidToken
```

The library takes care of the nonce and the format.

## Beginner mistakes

- ❌ Using a password as a key → ✅ a key from `generate_key`, and from a password only through a key derivation function.
- ❌ One nonce for all messages → ✅ a new one for each.
- ❌ The key next to the encrypted data → ✅ store it apart.

## Related materials

- [Python packages and uv](../../../python/modules/04-modules-and-packages/overview.en.md)
- Next: [advanced theory](advanced.en.md)

## Sources

- [cryptography: Authenticated encryption](https://cryptography.io/en/latest/hazmat/primitives/aead/)
- [cryptography: Fernet](https://cryptography.io/en/latest/fernet/)
