---
title: "Digital signatures: basics"
lang: en
track: cryptography
kind: module
doc: basics
slug: 06-digital-signatures
part: 2
tags: [security, cryptography, digital-signature, ed25519, ecdsa, rsa, jwt]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Digital signatures: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [public-key cryptography](../05-asymmetric-encryption/basics.en.md) · **Time:** ~1 h

## Why it matters

You downloaded an update. A hash next to the file does not help: whoever replaced the file replaces the hash too. A signature is verified with the publisher's public key that you already have, and it cannot be created without the private key.

## Signing and verifying

```python
from cryptography.exceptions import InvalidSignature
from cryptography.hazmat.primitives.asymmetric import ed25519

publisher = ed25519.Ed25519PrivateKey.generate()
trusted = publisher.public_key()

def is_authentic(public_key, data, signature):
    try:
        public_key.verify(signature, data)
        return True
    except InvalidSignature:
        return False

data = b"installer bytes"
signature = publisher.sign(data)
forger = ed25519.Ed25519PrivateKey.generate()
print(is_authentic(trusted, data, signature))
print(is_authentic(trusted, data + b"!", signature))
print(is_authentic(trusted, data, forger.sign(data)))
```

```text
True
False
False
```

## What a signature guarantees and what not

| Guarantees | Does not guarantee |
|---|---|
| the owner of the private key signed | that the owner is who they claim to be |
| the data has not changed | secrecy of the data |
| it is harder for the signer to deny authorship | that the message is fresh and not replayed |

## Signature or MAC

| | HMAC | Signature |
|---|---|---|
| Keys | one shared | a pair |
| Who can create | anyone who verifies | only the owner of the private key |
| Size for SHA-256 / Ed25519 | 32 bytes | 64 bytes |
| Speed | faster | slower |

## Beginner mistakes

- ❌ Taking the public key from the same archive as the signature → ✅ the trusted key is obtained in advance.
- ❌ Verifying after using the data → ✅ verify first.
- ❌ Catching the exception and carrying on → ✅ refuse on any verification error.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Pipeline security](../../../cicd/modules/14-pipeline-security/overview.en.md)

## Sources

- [cryptography: Ed25519 signing](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/ed25519/)
- [RFC 8032: EdDSA](https://www.rfc-editor.org/rfc/rfc8032)
