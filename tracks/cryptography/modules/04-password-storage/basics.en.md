---
title: "Password storage: basics"
lang: en
track: cryptography
kind: module
doc: basics
slug: 04-password-storage
part: 1
tags: [security, cryptography, password-hashing, argon2, scrypt, pbkdf2, hkdf]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Password storage: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [hash functions](../02-hashes-and-mac/basics.en.md) · **Time:** ~1 h

## Why it matters

Databases leak. If passwords are stored in the clear, decrypted with a key from the same server or hashed with a fast function, the attacker gets them almost at once.

## Salt

Without a salt equal passwords give equal hashes, and one guessing run opens them all.

```python
import hashlib
import os

print(hashlib.sha256(b"qwerty").digest() == hashlib.sha256(b"qwerty").digest())
print(hashlib.sha256(os.urandom(16) + b"qwerty").digest() == hashlib.sha256(os.urandom(16) + b"qwerty").digest())
```

```text
True
False
```

A salt solves repetition but not speed: that is why a slow function is needed.

## scrypt and PBKDF2 from the standard library

```python
import hashlib
import hmac
import os

def hash_password(password):
    salt = os.urandom(16)
    digest = hashlib.scrypt(password.encode(), salt=salt, n=2**17, r=8, p=1, maxmem=2**28, dklen=32)
    return salt, digest

def check(password, salt, digest):
    candidate = hashlib.scrypt(password.encode(), salt=salt, n=2**17, r=8, p=1, maxmem=2**28, dklen=32)
    return hmac.compare_digest(candidate, digest)

salt, digest = hash_password("correct horse")
print(check("correct horse", salt, digest), check("wrong", salt, digest))
```

```text
True False
```

```python
import hashlib
import os

salt = os.urandom(16)
key = hashlib.pbkdf2_hmac("sha256", b"correct horse", salt, 600_000)
print(len(key))
```

```text
32
```

## Argon2id

The winner of the Password Hashing Competition and today's first choice. In `cryptography` the result is encoded as a string that already contains the algorithm, parameters and salt:

```python
import os
from cryptography.hazmat.primitives.kdf.argon2 import Argon2id

record = Argon2id(salt=os.urandom(16), length=32, iterations=2,
                  lanes=1, memory_cost=19456).derive_phc_encoded(b"pw")
print(record.startswith("$argon2id$v=19$m=19456,t=2,p=1$"), record.count("$"))
```

```text
True 5
```

`memory_cost` is given in KiB.

## Beginner mistakes

- ❌ Storing passwords encrypted → ✅ they never need to be recovered, only checked.
- ❌ One salt for everyone → ✅ a new one for every password.
- ❌ Sending the user their old password → ✅ only a reset link.

## Related materials

- [Security in system design](../../../system-design/modules/15-security-architecture/overview.en.md)
- Next: [advanced theory](advanced.en.md)

## Sources

- [OWASP: Password Storage Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html)
- [Python: hashlib.scrypt](https://docs.python.org/3/library/hashlib.html#hashlib.scrypt)
- [cryptography: Key derivation functions](https://cryptography.io/en/latest/hazmat/primitives/key-derivation-functions/)
