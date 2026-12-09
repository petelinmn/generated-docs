---
title: "Public-key cryptography: advanced"
lang: en
track: cryptography
kind: module
doc: advanced
slug: 05-asymmetric-encryption
part: 2
tags: [security, cryptography, asymmetric-encryption, rsa, elliptic-curve, hpke, hybrid-encryption]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Public-key cryptography: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Elliptic curves

Elliptic-curve cryptography (ECC) rests on a different hard problem, and the keys come out much shorter:

```python
from cryptography.hazmat.primitives import serialization
from cryptography.hazmat.primitives.asymmetric import ec, rsa, x25519

def spki_size(private_key):
    return len(private_key.public_key().public_bytes(
        serialization.Encoding.DER, serialization.PublicFormat.SubjectPublicKeyInfo))

print("RSA-3072:", spki_size(rsa.generate_private_key(public_exponent=65537, key_size=3072)))
print("P-256:   ", spki_size(ec.generate_private_key(ec.SECP256R1())))
print("X25519:  ", spki_size(x25519.X25519PrivateKey.generate()))
```

```text
RSA-3072: 422
P-256:    91
X25519:   44
```

All three give roughly 128 bits of strength. Curve keys have no "encrypt" method: they are used to agree on a [shared secret](../07-key-exchange/overview.en.md) (ECDH) or to sign.

## Hybrid encryption

1. Generate a random symmetric key.
2. Encrypt the data with it ([AEAD](../03-symmetric-encryption/overview.en.md)).
3. Encrypt that key with the recipient's public key.

```python
import os
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import padding, rsa
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

OAEP = padding.OAEP(mgf=padding.MGF1(hashes.SHA256()), algorithm=hashes.SHA256(), label=None)

def seal(public_key, data):
    key, nonce = AESGCM.generate_key(256), os.urandom(12)
    return public_key.encrypt(key, OAEP), nonce, AESGCM(key).encrypt(nonce, data, None)

def unseal(private_key, wrapped, nonce, body):
    return AESGCM(private_key.decrypt(wrapped, OAEP)).decrypt(nonce, body, None)

key = rsa.generate_private_key(public_exponent=65537, key_size=2048)
parts = seal(key.public_key(), b"x" * 100_000)
print([len(p) for p in parts])
print(len(unseal(key, *parts)))
```

```text
[256, 12, 100016]
100000
```

Several recipients mean one data ciphertext and one wrapped key for each.

## HPKE

HPKE (Hybrid Public Key Encryption, RFC 9180) puts key exchange, key derivation and AEAD into one standard call:

```python
from cryptography.exceptions import InvalidTag
from cryptography.hazmat.primitives import hpke
from cryptography.hazmat.primitives.asymmetric import x25519

suite = hpke.Suite(hpke.KEM.X25519, hpke.KDF.HKDF_SHA256, hpke.AEAD.AES_128_GCM)
private_key = x25519.X25519PrivateKey.generate()

ciphertext = suite.encrypt(b"x" * 1000, private_key.public_key(), info=b"backup-v1")
print(len(ciphertext))
print(len(suite.decrypt(ciphertext, private_key, info=b"backup-v1")))
try:
    suite.decrypt(ciphertext, private_key, info=b"other")
except InvalidTag:
    print("wrong context")
```

```text
1048
1000
wrong context
```

The overhead here is 32 bytes of a one-time public key and 16 bytes of tag.

## Authenticity of a public key

If an attacker replaces the public key with their own, you will encrypt for them. Ways to check: certificates (PKI), comparing a fingerprint over another channel, pinning the key on first use (as in SSH).

```python
import hashlib
from cryptography.hazmat.primitives import serialization
from cryptography.hazmat.primitives.asymmetric import x25519

public_key = x25519.X25519PrivateKey.from_private_bytes(bytes(range(32))).public_key()
der = public_key.public_bytes(serialization.Encoding.DER, serialization.PublicFormat.SubjectPublicKeyInfo)
print(hashlib.sha256(der).hexdigest()[:32])
```

```text
c30703c0c265fc4a73267bf1ca5e77ff
```

## Best practices

- In new code use HPKE or a ready tool instead of assembling a hybrid by hand.
- Different key pairs for encryption and signing.
- Keep a key identifier next to the ciphertext so that keys can be changed.

## Common mistakes

- ❌ PKCS#1 v1.5 for encryption → ✅ OAEP.
- ❌ Treating a decrypted message as authentic → ✅ anyone could have encrypted it; a [signature](../06-digital-signatures/overview.en.md) is needed.
- ❌ One and the same key for all clients → ✅ a pair per owner.

## Comparison with other tracks

TLS and SSH use public keys for authentication and key agreement, and encrypt the traffic symmetrically.

## Related materials

- Next: [expert theory](expert.en.md)
- [Security in Kubernetes](../../../kubernetes/modules/17-security/overview.en.md)

## Sources

- [RFC 9180: HPKE](https://www.rfc-editor.org/rfc/rfc9180)
- [cryptography: HPKE](https://cryptography.io/en/latest/hazmat/primitives/hpke/)
- [cryptography: Elliptic curves](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/ec/)
- [cryptography: X25519](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/x25519/)
- [RFC 7748: Elliptic Curves for Security](https://www.rfc-editor.org/rfc/rfc7748)
