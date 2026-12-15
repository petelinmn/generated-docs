---
title: "Password storage and key derivation"
lang: en
track: cryptography
kind: module
doc: overview
slug: 04-password-storage
part: 1
levels: [1, 2, 3, 4]
tags: [security, cryptography, password-hashing, argon2, scrypt, pbkdf2, hkdf]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Password storage and key derivation

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Passwords are not encrypted and not hashed with plain SHA-256. They are passed through a deliberately slow, memory-hungry function with a unique salt — Argon2id, scrypt or PBKDF2 — so that guessing through a stolen database is expensive. Deriving keys from an already random secret needs a different, fast function — HKDF.

## Key ideas

- A database of hashes should be as useless as possible to an attacker even after theft.
- A salt is unique for every password and is not secret.
- The cost is set by parameters and raised over time.
- Argon2id is the first choice; scrypt and PBKDF2 when it is unavailable or certification is required.
- Parameters and salt are stored together with the hash.
- A pepper is a shared secret outside the database, an extra layer.
- HKDF is for keys from random material, not from passwords.

## Minimal example

```python
import os
from cryptography.exceptions import InvalidKey
from cryptography.hazmat.primitives.kdf.argon2 import Argon2id

kdf = Argon2id(salt=os.urandom(16), length=32, iterations=2, lanes=1, memory_cost=19456)
record = kdf.derive_phc_encoded(b"correct horse")
print(record.split("$")[1:4])

Argon2id.verify_phc_encoded(b"correct horse", record)
try:
    Argon2id.verify_phc_encoded(b"wrong", record)
except InvalidKey:
    print("rejected")
```

```text
['argon2id', 'v=19', 'm=19456,t=2,p=1']
rejected
```

## When to use and when not

- ✅ Argon2id for user passwords.
- ✅ HKDF to get several keys from one random secret.
- ❌ SHA-256, even salted, for passwords.
- ❌ Your own sign-in scheme where you can use an external provider or the framework's ready library.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | salt, scrypt, PBKDF2, Argon2id, password verification |
| [2. Advanced](advanced.en.md) | parameters, upgrading hashes, pepper, password rules, HKDF |
| [3. Expert](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn cryptography 04-password-storage level 5` |
| 6. Tests | not generated yet — `/learn cryptography 04-password-storage level 6` |

## Related materials

- Prerequisites: [02 · Hash functions and MAC](../02-hashes-and-mac/overview.en.md)
- Next: [05 · Public-key cryptography](../05-asymmetric-encryption/overview.en.md)
- Authentication in applications: [security architecture](../../../system-design/modules/15-security-architecture/overview.en.md), [JavaScript security](../../../javascript/modules/20-security/overview.en.md)
- [Securing a Blazor UI](../../../blazor/modules/18-security/overview.en.md)
- [Identity · Passwords and multi-factor authentication](../../../identity/modules/02-passwords-and-mfa/overview.en.md)
