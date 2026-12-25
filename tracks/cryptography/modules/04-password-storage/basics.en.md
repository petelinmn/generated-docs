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
status: draft
updated: 2026-12-24
---

# Password storage: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [hash functions](../02-hashes-and-mac/basics.en.md) · **Time:** ~1 h

## What this module is about

[Module 02](../02-hashes-and-mac/basics.en.md) showed that SHA-256 is fast and therefore bad for passwords by itself. Here password storage is studied: a salt, slow functions and an upgrade of parameters. By the end of the module the reader can:

- explain why a password must be stored neither in the open, nor encrypted, nor with a fast hash;
- store a password with a salt through scrypt, PBKDF2 or Argon2id;
- verify a password in constant time;
- upgrade cost parameters at the user's login.

## The model: a lock that takes long to open

Databases leak, so a system must store not the password but something it can be checked by and cannot be restored from. A **salt** is a random string, unique for each password and stored beside the hash; it makes equal passwords look different and kills ready-made tables. A **key derivation function** (KDF) for passwords is deliberately slow and (scrypt and Argon2id) needs a lot of memory: one check costs the owner a fraction of a second, and an attacker trying billions of guesses — prohibitively much. The analogy is a lock that takes long to open: for the owner a second, for a burglar with a million keys — years. A password is not encrypted: encryption is reversible, and a password need not be restored, only checked.

```mermaid
flowchart LR
  P["password"] --> K["scrypt / Argon2id"]
  S["salt"] --> K
  C["cost parameters"] --> K
  K --> R["record: algorithm$parameters$salt$hash"]
```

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

## Preparation for the scenario

Python 3.12 or newer built with OpenSSL that provides `hashlib.scrypt` is needed; no libraries have to be installed. Run: `python app.py`. The parameter `n=2**14` is taken for the speed of the example; recommended values are in the advanced theory.

## A scenario: a leaked user database

The database has three users; `ann` and `bob` have the same password. First the passwords are stored as plain SHA-256, then as salted scrypt with the parameters inside the record. An attacker who stole the database tries a dictionary of five popular passwords. In addition the price of a slow function is measured and an upgrade of parameters at login is shown.

`app.py`:

```python
import hashlib
import hmac
import os
import time

COMMON = ["123456", "qwerty", "letmein", "password", "dragon"]
users = {"ann": "qwerty", "bob": "qwerty", "eve": "dragon"}

# 1. Unsalted fast hash: one table cracks everyone
leak = {u: hashlib.sha256(p.encode()).hexdigest() for u, p in users.items()}
table = {hashlib.sha256(p.encode()).hexdigest(): p for p in COMMON}
print("unsalted leak cracked with", len(COMMON), "hashes:",
      {u: table.get(h) for u, h in leak.items()})
print("ann and bob share a hash:", leak["ann"] == leak["bob"])

# 2. Salted scrypt with parameters stored in the record
def scrypt(password, salt, n):
    return hashlib.scrypt(password.encode(), salt=salt, n=n, r=8, p=1,
                          maxmem=2**28, dklen=32)

def register(password, n=2**14):
    salt = os.urandom(16)
    return f"scrypt${n}${salt.hex()}${scrypt(password, salt, n).hex()}"

def login(password, record):
    _, n, salt, digest = record.split("$")
    cand = scrypt(password, bytes.fromhex(salt), int(n))
    return hmac.compare_digest(cand, bytes.fromhex(digest))

def needs_rehash(record, n=2**15):
    return int(record.split("$")[1]) < n

db = {u: register(p) for u, p in users.items()}
print("ann and bob records differ:", db["ann"] != db["bob"])
print("login ok / wrong:", login("qwerty", db["ann"]), login("dragon", db["ann"]))
print("record format:", db["ann"].split("$")[0], db["ann"].split("$")[1], "...")

# attacker must redo the work for every salt
tries = len(users) * len(COMMON)
print("salted attack needs up to", tries, "slow hashes instead of", len(COMMON))

# 3. Cost: fast vs slow hash
t = time.perf_counter()
for _ in range(2000):
    hashlib.sha256(b"qwerty").digest()
fast = (time.perf_counter() - t) / 2000
t = time.perf_counter()
for _ in range(5):
    scrypt("qwerty", bytes(16), 2**14)
slow = (time.perf_counter() - t) / 5
print("scrypt at least 1000x slower than sha256:", slow / fast > 1000)

# 4. Upgrade cost on login
rec = db["ann"]
print("needs rehash at n=2**15:", needs_rehash(rec))
if login("qwerty", rec):
    rec = register("qwerty", 2**15)
print("after upgrade:", needs_rehash(rec), login("qwerty", rec))
```

```text
unsalted leak cracked with 5 hashes: {'ann': 'qwerty', 'bob': 'qwerty', 'eve': 'dragon'}
ann and bob share a hash: True
ann and bob records differ: True
login ok / wrong: True False
record format: scrypt 16384 ...
salted attack needs up to 15 slow hashes instead of 5
scrypt at least 1000x slower than sha256: True
needs rehash at n=2**15: True
after upgrade: False True
```

### Walkthrough

- Without a salt the hashes of `ann` and `bob` coincide (`True`), so it is seen at once that the password is the same. A table of 5 hashes opened all three: `qwerty`, `qwerty`, `dragon`.
- With a salt the records of `ann` and `bob` differ though the password is the same. A record stores the algorithm, the cost parameter `n` and the salt (`scrypt$16384$…`), so verification works even after the parameters change.
- The attack now needs up to 15 slow hashes (3 users × 5 words) instead of 5 fast ones: one table for everyone cannot be built, the work is repeated for each salt.
- scrypt is thousands of times slower than SHA-256 (`True` for the threshold of 1000): for the service owner it costs a fraction of a second per login, and for the attacker it multiplies the price of each guess.
- At login a record with the old `n` is upgraded: `needs rehash` → `True`, after the move to `2**15` — `False`, and the password still fits. An upgrade is possible only at login, while the plain password is known.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| storing user passwords | Argon2id, scrypt | SHA-256, MD5: too fast |
| compatibility with standards (FIPS) is needed | PBKDF2-HMAC-SHA256 with many iterations | one pass of a hash |
| deriving an encryption key from a password | the same KDF, keep the salt ([module 03](../03-symmetric-encryption/basics.en.md)) | a password as a key |
| storing API tokens and keys | a fast hash (SHA-256): the value is random and long | a slow KDF: load without benefit |
| login without passwords | passkeys, OAuth ([identity](../../../identity/overview.en.md)) | home-made password schemes |
| checking a record | `hmac.compare_digest` | `==`: timing leak |

Comparison with analogues: Argon2id is the first choice for new systems (resistant to GPU brute force by memory), scrypt is a mature alternative in the standard library, PBKDF2 is the most compatible but weaker against GPUs, bcrypt is an old option with a password length limit. Parameters are chosen by OWASP recommendations and measured on one's own hardware. In addition passwords are protected from guessing by attempt limits and multi-factor authentication ([application security](../../../application-security/overview.en.md)), and an encryption key derived from a password lives by the same rules ([key management](../10-key-management/overview.en.md)).

## Try it yourself

1. Replace the salt with a constant `bytes(16)` in `register`. What happens to the records of `ann` and `bob`?
2. Raise `n` from `2**14` to `2**15`. How do the time and memory of one check change?
3. Increase the `COMMON` dictionary to 1000 words. How many hashes does the attack need with a salt and without?

<details>
<summary>Answers</summary>

1. The records coincide again: `ann and bob records differ: False`. A constant salt brings back the problem of repeats and allows one table for everyone.
2. Time and memory grow about twofold: scrypt memory is proportional to `128·n·r` bytes (16 MiB at `2**14`, 32 MiB at `2**15`). Doubling `n` is a simple way to raise the cost.
3. Without a salt — up to 1000 hashes for all users; with a salt — up to 3000 (3 users × 1000), and each hash is slow. As the number of users grows the difference increases.

</details>

## Summary

- A password is stored neither in the open nor encrypted: a verification record is stored.
- A salt is unique for each password; it kills shared tables and hash matches.
- KDFs for passwords (Argon2id, scrypt, PBKDF2) are deliberately slow; plain SHA-256 is not suitable.
- A record contains the algorithm, parameters and salt; checking is in constant time.
- Parameters are raised at the user's login, while the password is known.

**Next:** how to encrypt data for someone with whom there is no shared secret — asymmetric encryption — is in [module 05](../05-asymmetric-encryption/basics.en.md).

## Related materials

- [Security in system design](../../../system-design/modules/15-security-architecture/overview.en.md)
- Next: [advanced theory](advanced.en.md)

## Sources

- [OWASP: Password Storage Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html)
- [Python: hashlib.scrypt](https://docs.python.org/3/library/hashlib.html#hashlib.scrypt)
- [cryptography: Key derivation functions](https://cryptography.io/en/latest/hazmat/primitives/key-derivation-functions/)
