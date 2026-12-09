---
title: "Attacks and common mistakes: basics"
lang: en
track: cryptography
kind: module
doc: basics
slug: 11-attacks-and-pitfalls
part: 3
tags: [security, cryptography, padding-oracle, side-channel, nonce-reuse, replay]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Attacks and common mistakes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [symmetric encryption](../03-symmetric-encryption/basics.en.md) · **Time:** ~1 h

## Why it matters

Code using AES-256 can look right, pass tests and still give away the plaintext.

## Nonce reuse

In CTR and GCM the ciphertext is the plaintext XOR a keystream. The same key and nonce give the same stream.

```python
from cryptography.hazmat.primitives.ciphers import Cipher, algorithms, modes

key, nonce = bytes(32), bytes(16)

def encrypt(data):
    encryptor = Cipher(algorithms.AES(key), modes.CTR(nonce)).encryptor()
    return encryptor.update(data)

def xor(a, b):
    return bytes(x ^ y for x, y in zip(a, b))

c1 = encrypt(b"attack at dawn!!")
c2 = encrypt(b"retreat at noon!")
# knowing one plaintext reveals the other without the key
print(xor(xor(c1, c2), b"attack at dawn!!"))
```

```text
b'retreat at noon!'
```

## ECB reveals structure

```python
from cryptography.hazmat.primitives.ciphers import Cipher, algorithms, modes

encryptor = Cipher(algorithms.AES(bytes(32)), modes.ECB()).encryptor()
data = b"SALARY=100000 $$" * 3 + b"SALARY=999999 $$"
out = encryptor.update(data)
blocks = [out[i:i + 16] for i in range(0, len(out), 16)]
print(len(blocks), len(set(blocks)))
```

```text
4 2
```

Equal plaintext blocks give equal ciphertext blocks.

## Tampering without the key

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

[AEAD](../03-symmetric-encryption/overview.en.md) would reject such a ciphertext.

## Weak randomness

The `random` module is predictable from its seed and outputs; for secrets use `secrets` and `os.urandom`.

```python
import random
import secrets

def weak_token(seed):
    return random.Random(seed).randbytes(8).hex()

print(weak_token(1700000000) == weak_token(1700000000))     # the "time of login" is guessable
print(len(secrets.token_hex(16)))
```

```text
True
32
```

## Beginner mistakes

- ❌ A constant IV "for simplicity" → ✅ a new nonce per message.
- ❌ `random` for tokens and keys → ✅ `secrets`.
- ❌ A home-made "cipher" of XOR with a password → ✅ an AEAD from a library.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Hash functions and MAC](../02-hashes-and-mac/overview.en.md)

## Sources

- [Python: secrets](https://docs.python.org/3/library/secrets.html)
- [Python: random](https://docs.python.org/3/library/random.html)
- [OWASP: Cryptographic Storage Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Cryptographic_Storage_Cheat_Sheet.html)
