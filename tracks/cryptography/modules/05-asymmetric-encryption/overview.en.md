---
title: "Public-key cryptography"
lang: en
track: cryptography
kind: module
doc: overview
slug: 05-asymmetric-encryption
part: 2
levels: [1, 2, 3, 4]
tags: [security, cryptography, asymmetric-encryption, rsa, elliptic-curve, hpke, hybrid-encryption]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Public-key cryptography

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Public-key cryptography has two keys: the public one can be handed to everyone, the private one stays with its owner. What is encrypted with the public key can be decrypted only by the owner of the private one. This solves the problem of delivering a shared secret, but it is slow and works on small messages, so in practice encryption is hybrid: the data with a symmetric key, and that key asymmetrically.

## Key ideas

- A public key is not secret, but it must be authentic.
- RSA encrypts only short messages and only with OAEP padding.
- Elliptic curves give the same strength with much smaller keys.
- Large data is encrypted with a hybrid scheme.
- HPKE is a ready standard for hybrid encryption.
- Public-key encryption does not tell who the sender is.
- A powerful enough quantum computer would break both RSA and elliptic curves.

## Minimal example

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import padding, rsa

private_key = rsa.generate_private_key(public_exponent=65537, key_size=2048)
public_key = private_key.public_key()
oaep = padding.OAEP(mgf=padding.MGF1(hashes.SHA256()), algorithm=hashes.SHA256(), label=None)

ciphertext = public_key.encrypt(b"session key", oaep)
print(len(ciphertext))
print(private_key.decrypt(ciphertext, oaep))
```

```text
256
b'session key'
```

## When to use and when not

- ✅ Sending a secret to someone you share no key with.
- ✅ Encryption towards a recipient: backups, files, messages (through HPKE).
- ❌ Encrypting large data directly.
- ❌ Your own scheme where [TLS](../09-tls/overview.en.md) fits.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | key pair, RSA-OAEP, limits, key storage |
| [2. Advanced](advanced.en.md) | elliptic curves, hybrid encryption, HPKE, key authenticity |
| [3. Expert](expert.en.md) | RSA math, reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn cryptography 05-asymmetric-encryption level 5` |
| 6. Tests | not generated yet — `/learn cryptography 05-asymmetric-encryption level 6` |

## Related materials

- Prerequisites: [03 · Symmetric encryption](../03-symmetric-encryption/overview.en.md)
- Next: [06 · Digital signatures](../06-digital-signatures/overview.en.md)
- Keys in practice: [Linux security (SSH)](../../../linux/modules/16-security/overview.en.md)
- Mathematics: [number theory](../../../theory-of-computation/modules/05-number-theory/overview.en.md) (modular arithmetic, RSA in miniature)
