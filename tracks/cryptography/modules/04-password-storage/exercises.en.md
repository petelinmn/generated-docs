---
title: "Exercises: password storage"
lang: en
track: cryptography
kind: module
doc: exercises
slug: 04-password-storage
part: 1
tags: [security, cryptography, password-hashing, argon2, scrypt, pbkdf2, hkdf]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Exercises: password storage

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A one-line record

**Task:** encode a PBKDF2 result as `pbkdf2$iterations$salt$hash` and verify against it.

**Expected result:**

```text
True False
```

<details><summary>Hint</summary>

Parameters are taken from the string, not from constants.

</details>

<details><summary>Solution</summary>

```python
import hashlib
import hmac
import os

def make(password, iterations=600_000):
    salt = os.urandom(16)
    digest = hashlib.pbkdf2_hmac("sha256", password.encode(), salt, iterations)
    return f"pbkdf2${iterations}${salt.hex()}${digest.hex()}"

def check(password, record):
    _, iterations, salt, digest = record.split("$")
    candidate = hashlib.pbkdf2_hmac("sha256", password.encode(), bytes.fromhex(salt), int(iterations))
    return hmac.compare_digest(candidate.hex(), digest)

record = make("s3cret")
print(check("s3cret", record), check("secret", record))
```

```text
True False
```

Old records are verified even after the default is raised.

</details>

## 2. 🟡 Attempt limiting

**Task:** lock an account for 60 seconds after three failures. Pass the time as a parameter.

**Expected result:**

```text
['fail', 'fail', 'fail', 'locked', 'ok']
```

<details><summary>Hint</summary>

Store the number of failures and the time the lock ends.

</details>

<details><summary>Solution</summary>

```python
class Limiter:
    def __init__(self, attempts=3, lock_seconds=60):
        self.attempts, self.lock_seconds = attempts, lock_seconds
        self.failures, self.locked_until = 0, 0

    def try_login(self, correct, now):
        if now < self.locked_until:
            return "locked"
        if correct:
            self.failures = 0
            return "ok"
        self.failures += 1
        if self.failures >= self.attempts:
            self.failures, self.locked_until = 0, now + self.lock_seconds
        return "fail"

l = Limiter()
events = [(False, 0), (False, 1), (False, 2), (True, 3), (True, 100)]
print([l.try_login(ok, now) for ok, now in events])
```

```text
['fail', 'fail', 'fail', 'locked', 'ok']
```

Account locking lets an attacker lock other people out, so in practice limits per account and per source are combined.

</details>

## 3. 🔴 A key from a password for encryption

**Task:** encrypt data with a password: keep the salt and nonce next to the ciphertext.

**Expected result:**

```text
b'diary'
wrong password
```

<details><summary>Hint</summary>

`hashlib.scrypt` gives the key, `AESGCM` encrypts.

</details>

<details><summary>Solution</summary>

```python
import hashlib
import os
from cryptography.exceptions import InvalidTag
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

def key_from(password, salt):
    return hashlib.scrypt(password.encode(), salt=salt, n=2**17, r=8, p=1, maxmem=2**28, dklen=32)

def seal(password, data):
    salt, nonce = os.urandom(16), os.urandom(12)
    return salt + nonce + AESGCM(key_from(password, salt)).encrypt(nonce, data, None)

def unseal(password, blob):
    salt, nonce, body = blob[:16], blob[16:28], blob[28:]
    return AESGCM(key_from(password, salt)).decrypt(nonce, body, None)

blob = seal("passphrase", b"diary")
print(unseal("passphrase", blob))
try:
    unseal("guess", blob)
except InvalidTag:
    print("wrong password")
```

```text
b'diary'
wrong password
```

Strength is limited by the strength of the password: the slow function only makes guessing dearer. A real format also stores the parameters.

</details>
