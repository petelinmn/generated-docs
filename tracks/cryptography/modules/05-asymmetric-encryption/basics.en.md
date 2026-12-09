---
title: "Public-key cryptography: basics"
lang: en
track: cryptography
kind: module
doc: basics
slug: 05-asymmetric-encryption
part: 2
tags: [security, cryptography, asymmetric-encryption, rsa, elliptic-curve, hpke, hybrid-encryption]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Public-key cryptography: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [symmetric encryption](../03-symmetric-encryption/basics.en.md) · **Time:** ~1 h

## Why it matters

Symmetric encryption needs a shared key, and it has to be delivered somehow. With a key pair the recipient publishes the public key, and the sender encrypts with it without knowing any secret in advance.

## A key pair

```python
from cryptography.hazmat.primitives.asymmetric import rsa

private_key = rsa.generate_private_key(public_exponent=65537, key_size=2048)
numbers = private_key.public_key().public_numbers()
print(private_key.key_size, numbers.e, numbers.n.bit_length())
```

```text
2048 65537 2048
```

The public key is computed from the private one, the reverse is practically impossible. For RSA, 2048 or 4096 bits are reasonable default sizes.

## Encryption with OAEP

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import padding, rsa

private_key = rsa.generate_private_key(public_exponent=65537, key_size=2048)
oaep = padding.OAEP(mgf=padding.MGF1(hashes.SHA256()), algorithm=hashes.SHA256(), label=None)

a = private_key.public_key().encrypt(b"yes", oaep)
b = private_key.public_key().encrypt(b"yes", oaep)
print(a == b)
print(private_key.decrypt(a, oaep), private_key.decrypt(b, oaep))
```

```text
False
b'yes' b'yes'
```

OAEP adds randomness: the ciphertext does not reveal that two messages are equal.

## Short messages only

For RSA-2048 with SHA-256 the limit is 190 bytes.

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import padding, rsa

public_key = rsa.generate_private_key(public_exponent=65537, key_size=2048).public_key()
oaep = padding.OAEP(mgf=padding.MGF1(hashes.SHA256()), algorithm=hashes.SHA256(), label=None)

print(len(public_key.encrypt(bytes(190), oaep)))
try:
    public_key.encrypt(bytes(191), oaep)
except ValueError:
    print("too long")
```

```text
256
too long
```

## Storing keys

The private key is saved encrypted with a password, the public one as is.

```python
from cryptography.hazmat.primitives import serialization
from cryptography.hazmat.primitives.asymmetric import rsa

key = rsa.generate_private_key(public_exponent=65537, key_size=2048)
pem = key.private_bytes(serialization.Encoding.PEM, serialization.PrivateFormat.PKCS8,
                        serialization.BestAvailableEncryption(b"passphrase"))
public = key.public_key().public_bytes(serialization.Encoding.PEM,
                                       serialization.PublicFormat.SubjectPublicKeyInfo)
print(pem.decode().splitlines()[0])
print(public.decode().splitlines()[0])
restored = serialization.load_pem_private_key(pem, password=b"passphrase")
print(restored.private_numbers() == key.private_numbers())
```

```text
-----BEGIN ENCRYPTED PRIVATE KEY-----
-----BEGIN PUBLIC KEY-----
True
```

## Beginner mistakes

- ❌ Encrypting a file directly with RSA → ✅ a hybrid scheme.
- ❌ Putting a private key into a repository → ✅ a secret store.
- ❌ Assuming a public key can be taken from anywhere because it is public → ✅ check authenticity.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Linux security (SSH keys)](../../../linux/modules/16-security/overview.en.md)

## Sources

- [cryptography: RSA](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/rsa/)
- [cryptography: Key serialization](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/serialization/)
- [RFC 8017: PKCS #1](https://www.rfc-editor.org/rfc/rfc8017)
