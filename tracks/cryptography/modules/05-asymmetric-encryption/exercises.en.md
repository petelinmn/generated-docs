---
title: "Exercises: public-key cryptography"
lang: en
track: cryptography
kind: module
doc: exercises
slug: 05-asymmetric-encryption
part: 2
tags: [security, cryptography, asymmetric-encryption, rsa, elliptic-curve, hpke, hybrid-encryption]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Exercises: public-key cryptography

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A key fingerprint

**Task:** write a public key fingerprint function and check that it gives the same value for a key and its PEM copy, and a different one for another key.

**Expected result:**

```text
True False
```

<details><summary>Hint</summary>

Hash the DER in `SubjectPublicKeyInfo` format.

</details>

<details><summary>Solution</summary>

```python
import hashlib
from cryptography.hazmat.primitives import serialization
from cryptography.hazmat.primitives.asymmetric import x25519

def fingerprint(public_key):
    der = public_key.public_bytes(serialization.Encoding.DER,
                                  serialization.PublicFormat.SubjectPublicKeyInfo)
    return hashlib.sha256(der).hexdigest()

key = x25519.X25519PrivateKey.generate().public_key()
pem = key.public_bytes(serialization.Encoding.PEM, serialization.PublicFormat.SubjectPublicKeyInfo)
other = x25519.X25519PrivateKey.generate().public_key()
print(fingerprint(key) == fingerprint(serialization.load_pem_public_key(pem)),
      fingerprint(key) == fingerprint(other))
```

```text
True False
```

A fingerprint is computed over the canonical binary form, not over PEM text with its line breaks.

</details>

## 2. 🟡 Several recipients

**Task:** encrypt data once so that either of two recipients can read it.

**Expected result:**

```text
b'quarterly report'
b'quarterly report'
```

<details><summary>Hint</summary>

One data key, wrapped with HPKE for each.

</details>

<details><summary>Solution</summary>

```python
import os
from cryptography.hazmat.primitives import hpke
from cryptography.hazmat.primitives.asymmetric import x25519
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

suite = hpke.Suite(hpke.KEM.X25519, hpke.KDF.HKDF_SHA256, hpke.AEAD.AES_128_GCM)

def seal(public_keys, data):
    key, nonce = AESGCM.generate_key(256), os.urandom(12)
    wrapped = {name: suite.encrypt(key, pk, info=name.encode()) for name, pk in public_keys.items()}
    return wrapped, nonce, AESGCM(key).encrypt(nonce, data, None)

def unseal(name, private_key, wrapped, nonce, body):
    key = suite.decrypt(wrapped[name], private_key, info=name.encode())
    return AESGCM(key).decrypt(nonce, body, None)

people = {n: x25519.X25519PrivateKey.generate() for n in ("alice", "bob")}
box = seal({n: k.public_key() for n, k in people.items()}, b"quarterly report")
for name, private_key in people.items():
    print(unseal(name, private_key, *box))
```

```text
b'quarterly report'
b'quarterly report'
```

Removing the wrapper is not enough to revoke access to a copy already handed out: the recipient could have kept the data key.

</details>

## 3. 🔴 Break "textbook" RSA

**Task:** given the public key `(n=3233, e=17)` and the ciphertext `2790`, find the plaintext without `d`.

**Expected result:**

```text
61 53 65
```

<details><summary>Hint</summary>

The modulus is tiny: search for divisors.

</details>

<details><summary>Solution</summary>

```python
def crack(n, e, c):
    p = next(i for i in range(2, n) if n % i == 0)
    q = n // p
    d = pow(e, -1, (p - 1) * (q - 1))
    return max(p, q), min(p, q), pow(c, d, n)

print(*crack(3233, 17, 2790))
```

```text
61 53 65
```

All the protection is the difficulty of factoring. For a 2048-bit modulus such a search is infeasible.

</details>
