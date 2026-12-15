---
title: "Key management"
lang: en
track: cryptography
kind: module
doc: overview
slug: 10-key-management
part: 3
levels: [1, 2, 3, 4]
tags: [security, cryptography, key-management, kms, hsm, envelope-encryption, key-rotation]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Key management

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A strong algorithm is useless if the key sits in a repository, never changes or gets lost. Key management is creating, storing, handing out, rotating, revoking and destroying keys. This is where most real encryption failures happen.

## Key ideas

- Every key has one purpose, an owner and a lifetime.
- Keys are kept apart from data: KMS, HSM, a secret store.
- Envelope encryption: data with a data key, the data key with a master key.
- Rotation is designed in advance: a ciphertext carries a key identifier.
- Destroying a key destroys the data.
- Access to keys is minimal and logged.

## Minimal example

```python
from cryptography.fernet import Fernet, InvalidToken, MultiFernet

old, new = Fernet(Fernet.generate_key()), Fernet(Fernet.generate_key())
token = old.encrypt(b"card 4242")

ring = MultiFernet([new, old])        # encrypts with the first, decrypts with any
rotated = ring.rotate(token)
print(ring.decrypt(token), new.decrypt(rotated))
try:
    old.decrypt(rotated)
except InvalidToken:
    print("old key cannot read rotated data")
```

```text
b'card 4242' b'card 4242'
old key cannot read rotated data
```

## When to use and when not

- ✅ Any system encrypting something for longer than one session.
- ✅ A cloud KMS by default.
- ❌ Your own "key store" in a table of the same database.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | lifecycle, storage, rotation |
| [2. Advanced](advanced.en.md) | envelope encryption, KMS and HSM, crypto-shredding |
| [3. Expert](expert.en.md) | key states, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn cryptography 10-key-management level 5` |
| 6. Tests | not generated yet — `/learn cryptography 10-key-management level 6` |

## Related materials

- Prerequisites: [03 · Symmetric encryption](../03-symmetric-encryption/overview.en.md)
- Next: [11 · Attacks and common mistakes](../11-attacks-and-pitfalls/overview.en.md)
- Secret stores: [cloud security](../../../cloud/modules/14-security/overview.en.md), [pipeline security](../../../cicd/modules/14-pipeline-security/overview.en.md)
- [Identity · Identity lifecycle](../../../identity/modules/15-identity-lifecycle/overview.en.md)
- [Infrastructure security: secrets management](../../../infrastructure-security/modules/04-secrets-management/overview.en.md)
