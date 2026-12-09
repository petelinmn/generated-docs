---
title: "Password storage: advanced"
lang: en
track: cryptography
kind: module
doc: advanced
slug: 04-password-storage
part: 1
tags: [security, cryptography, password-hashing, argon2, scrypt, pbkdf2, hkdf]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Password storage: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Parameters

Minimums from the OWASP Password Storage Cheat Sheet:

| Function | Minimum parameters |
|---|---|
| Argon2id | 19 MiB of memory, 2 passes, parallelism 1 |
| scrypt | `N = 2¹⁷`, `r = 8`, `p = 1` (128 MiB) |
| bcrypt (legacy systems only) | work factor at least 10, password at most 72 bytes |
| PBKDF2-HMAC-SHA256 | 600,000 iterations |

This is the lower bound. Tune the cost on your hardware so that sign-in stays fast and the server survives a peak of simultaneous sign-ins: memory is multiplied by the number of parallel checks.

## Upgrading hashes

The parameters are written in the string, so they can be raised gradually: on a successful sign-in the password is known, and the hash is recomputed.

```python
import os
from cryptography.hazmat.primitives.kdf.argon2 import Argon2id

CURRENT = "m=19456,t=2,p=1"

def make(password, iterations=2, memory=19456):
    return Argon2id(salt=os.urandom(16), length=32, iterations=iterations,
                    lanes=1, memory_cost=memory).derive_phc_encoded(password)

def login(password, record):
    Argon2id.verify_phc_encoded(password, record)       # raises InvalidKey on mismatch
    if record.split("$")[3] != CURRENT:
        return make(password)                           # upgrade on successful login
    return record

old = make(b"pw", iterations=1, memory=8192)
new = login(b"pw", old)
print(old.split("$")[3], "->", new.split("$")[3])
```

```text
m=8192,t=1,p=1 -> m=19456,t=2,p=1
```

## Pepper

A pepper is a shared secret stored outside the database (a secret store, an HSM). Having stolen only the database, the attacker cannot guess passwords.

```python
import hashlib
import hmac

def peppered(password, salt, pepper):
    mixed = hmac.digest(pepper, password, "sha256")
    return hashlib.pbkdf2_hmac("sha256", mixed, salt, 10_000)    # use 600_000+ in real code

a = peppered(b"pw", b"salt-of-16-bytes", b"pepper-one")
b = peppered(b"pw", b"salt-of-16-bytes", b"pepper-two")
print(a == b)
```

```text
False
```

A pepper complements the salt and the slow function but does not replace them. Changing it requires password resets or a layered scheme.

## Password rules (NIST SP 800-63B-4)

- at least 15 characters if the password is the only factor; at least 8 as part of multi-factor sign-in;
- allow at least 64 characters, spaces and Unicode;
- do not require "a digit and a special character";
- do not force changes on a schedule, only on signs of compromise;
- check against a list of common and breached passwords.

Besides hashing you need attempt limits and a second factor.

## HKDF: keys from a random secret

HKDF quickly derives several independent keys from one random secret; the `info` parameter separates the purposes.

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.kdf.hkdf import HKDF

def derive(master, purpose):
    return HKDF(algorithm=hashes.SHA256(), length=32, salt=None, info=purpose).derive(master)

master = bytes(range(32))
print(derive(master, b"encryption") != derive(master, b"mac"))
print(derive(master, b"mac") == derive(master, b"mac"))
```

```text
True
True
```

HKDF does not slow guessing down, so it is not fit for passwords.

## Best practices

- The same error message for a wrong login and a wrong password.
- Do not write passwords to logs and traces.
- Limit the input length with a sensible upper bound to avoid denial of service.

## Common mistakes

- ❌ A fast hash with "a thousand hand-made rounds" → ✅ a standard function.
- ❌ Silently truncating a long password → ✅ accept it whole or reject it.
- ❌ Parameters in configuration apart from the hash → ✅ store them in the record.

## Comparison with other tracks

.NET has `Rfc2898DeriveBytes.Pbkdf2`; ASP.NET Core Identity has a ready `PasswordHasher`.

## Related materials

- Next: [expert theory](expert.en.md)
- [Web APIs in ASP.NET Core](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md)

## Sources

- [OWASP: Password Storage Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html)
- [NIST SP 800-63B-4](https://pages.nist.gov/800-63-4/sp800-63b.html)
- [RFC 5869: HKDF](https://www.rfc-editor.org/rfc/rfc5869)
- [.NET: Rfc2898DeriveBytes.Pbkdf2](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.rfc2898derivebytes.pbkdf2)
