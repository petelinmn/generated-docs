---
title: "Cryptography basics: basics"
lang: en
track: cryptography
kind: module
doc: basics
slug: 01-crypto-basics
part: 1
tags: [security, cryptography, threat-model, randomness, encoding]
versions: "Python 3.15"
status: verified
updated: 2026-12-09
---

# Cryptography basics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** bytes and strings in Python · **Time:** ~1 h

## Why it matters

Data travels over other people's networks and sits on other people's disks. It must not be read or changed.

| Property | Question | Achieved with |
|---|---|---|
| confidentiality | who can read it? | encryption |
| integrity | was it changed? | MAC, signature, AEAD |
| authenticity | who sent it? | MAC, signature, certificates |
| non-repudiation | can the sender deny it? | digital signature |

## Three different operations

```python
import base64
import hashlib

data = b"card=4111"
encoded = base64.b64encode(data)
print(encoded, base64.b64decode(encoded))
print(hashlib.sha256(data).hexdigest()[:32])
```

```text
b'Y2FyZD00MTEx' b'card=4111'
c4391dbf1a3e98b112af757abec5e24f
```

| Operation | Key | Reversible | Purpose |
|---|---|---|---|
| encoding | no | yes, by anyone | carry bytes as text |
| hashing | no | no | a fingerprint of data |
| encryption | yes | yes, with the key | hide content |

## Kerckhoffs's principle

Assume the attacker knows the algorithm and the code. Only the key must be secret. Public algorithms such as AES have been examined by the whole world for years.

## Randomness

The `random` module is predictable: knowing the state, you can repeat all values.

```python
import random

random.seed(1234)
first = [random.randrange(100) for _ in range(5)]
random.seed(1234)
print(first == [random.randrange(100) for _ in range(5)])
```

```text
True
```

For secrets there is `secrets`:

```python
import secrets
import string

token = secrets.token_urlsafe(32)
password = "".join(secrets.choice(string.ascii_letters + string.digits) for _ in range(16))
print(len(token), len(password), len(secrets.token_hex(16)))
```

```text
43 16 32
```

## Beginner mistakes

- ❌ "The data is in Base64, so it is hidden" → ✅ that is only a notation.
- ❌ `random.randint` for a confirmation code → ✅ `secrets.randbelow`.
- ❌ A secret "own algorithm" → ✅ a standard algorithm and a secret key.

## Related materials

- [Python types and data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)
- Next: [advanced theory](advanced.en.md)

## Sources

- [Python: secrets](https://docs.python.org/3/library/secrets.html)
- [Python: random](https://docs.python.org/3/library/random.html)
- [Python: base64](https://docs.python.org/3/library/base64.html)
