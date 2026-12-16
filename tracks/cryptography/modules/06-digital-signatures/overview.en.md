---
title: "Digital signatures"
lang: en
track: cryptography
kind: module
doc: overview
slug: 06-digital-signatures
part: 2
levels: [1, 2, 3, 4]
tags: [security, cryptography, digital-signature, ed25519, ecdsa, rsa, jwt]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Digital signatures

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A digital signature is created with a private key and verified with a public one. It proves that the message was signed by the owner of the key and has not changed since. Unlike a [MAC](../02-hashes-and-mac/overview.en.md), the verifier needs no secret and therefore cannot forge a signature. Signatures stand behind certificates, software updates, tokens and commits.

## Key ideas

- The private key signs, the public key verifies.
- A signature does not hide the content.
- Ed25519 is the simple default; RSA-PSS and ECDSA are for compatibility.
- Verification either passes silently or raises an exception.
- A signature is only as good as the trust in the public key.
- You must sign the exact bytes and the right context.
- The verification algorithm is chosen by the recipient, not by the signed data.

## Minimal example

```python
from cryptography.exceptions import InvalidSignature
from cryptography.hazmat.primitives.asymmetric import ed25519

private_key = ed25519.Ed25519PrivateKey.generate()
public_key = private_key.public_key()

signature = private_key.sign(b"release 1.4.0")
print(len(signature))
public_key.verify(signature, b"release 1.4.0")
try:
    public_key.verify(signature, b"release 1.4.1")
except InvalidSignature:
    print("tampered")
```

```text
64
tampered
```

## When to use and when not

- ✅ There are many verifiers or they cannot be trusted with a secret.
- ✅ Origin must be proven: releases, updates, documents, tokens between services.
- ❌ Both sides are the same service: [HMAC](../02-hashes-and-mac/overview.en.md) is simpler and faster.
- ❌ Secrecy is needed: that is the job of [encryption](../05-asymmetric-encryption/overview.en.md).

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | signing and verifying, Ed25519, difference from a MAC |
| [2. Advanced](advanced.en.md) | RSA-PSS, ECDSA, signing files and tokens |
| [3. Expert](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn cryptography 06-digital-signatures level 5` |
| 6. Tests | not generated yet — `/learn cryptography 06-digital-signatures level 6` |

## Related materials

- Prerequisites: [02 · Hash functions and MAC](../02-hashes-and-mac/overview.en.md), [05 · Public-key cryptography](../05-asymmetric-encryption/overview.en.md)
- Next: [07 · Key exchange](../07-key-exchange/overview.en.md)
- Signing artifacts: [pipeline security](../../../cicd/modules/14-pipeline-security/overview.en.md), [Docker security](../../../docker/modules/13-security-deep-dive/overview.en.md)
- [Identity · Tokens and JWT](../../../identity/modules/04-tokens-and-jwt/overview.en.md)
- [Byzantine faults](../../../distributed-systems/modules/15-byzantine-faults/overview.en.md)
