---
title: "Hash functions and MAC: basics"
lang: en
track: cryptography
kind: module
doc: basics
slug: 02-hashes-and-mac
part: 1
tags: [security, cryptography, hashing, sha-256, hmac, merkle-tree]
versions: "Python 3.15"
status: verified
updated: 2026-12-09
---

# Hash functions and MAC: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [cryptography basics](../01-crypto-basics/basics.en.md) · **Time:** ~1 h

## Why it matters

You need to know whether a file, message or record changed — without comparing the whole content.

## Properties

| Property | What cannot be found |
|---|---|
| preimage resistance | data from its fingerprint |
| second preimage resistance | other data with the same fingerprint as given data |
| collision resistance | any pair of different data with one fingerprint |

## SHA-256

```python
import hashlib

a = hashlib.sha256(b"hello").digest()
b = hashlib.sha256(b"hellp").digest()
print(a.hex()[:16], len(a) * 8)
print(b.hex()[:16])
print(sum((x ^ y).bit_count() for x, y in zip(a, b)))
```

```text
2cf24dba5fb0a30e 256
fdd7585e08c4e2af
131
```

One changed character, and about half of the 256 bits differ.

Large data is fed in parts:

```python
import hashlib
import io

h = hashlib.sha256()
for chunk in (b"hello ", b"world"):
    h.update(chunk)
print(h.hexdigest() == hashlib.sha256(b"hello world").hexdigest())

stream = io.BytesIO(b"hello world")            # a file opened in "rb" works the same way
print(hashlib.file_digest(stream, "sha256").hexdigest() == h.hexdigest())
```

```text
True
True
```

## HMAC

If the attacker can replace both the data and the fingerprint, a hash does not help. HMAC depends on a secret key:

```python
import hmac
import secrets

key = secrets.token_bytes(32)

def sign(message):
    return hmac.digest(key, message, "sha256")

def verify(message, tag):
    return hmac.compare_digest(sign(message), tag)

tag = sign(b"user=ann")
print(verify(b"user=ann", tag), verify(b"user=admin", tag))
```

```text
True False
```

A MAC does not hide the message: it only protects it from tampering.

## Beginner mistakes

- ❌ "Hashed means encrypted" → ✅ a hash cannot be decrypted, and a MAC does not hide.
- ❌ Using MD5 or SHA-1 → ✅ SHA-256 or SHA-3.
- ❌ Comparing tags with `==` → ✅ `hmac.compare_digest`.

## Related materials

- [Working with files in Python](../../../python/modules/11-files-and-io/overview.en.md)
- Next: [advanced theory](advanced.en.md)

## Sources

- [Python: hashlib](https://docs.python.org/3/library/hashlib.html)
- [Python: hmac](https://docs.python.org/3/library/hmac.html)
