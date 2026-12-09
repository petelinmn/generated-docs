---
title: "Exercises: key exchange"
lang: en
track: cryptography
kind: module
doc: exercises
slug: 07-key-exchange
part: 2
tags: [security, cryptography, key-exchange, diffie-hellman, x25519, forward-secrecy]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Exercises: key exchange

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 An encrypted message

**Task:** after an X25519 exchange and HKDF, encrypt a message on one side and decrypt it on the other.

**Expected result:**

```text
b'hello bob'
```

<details><summary>Hint</summary>

`AESGCM` and a key from HKDF.

</details>

<details><summary>Solution</summary>

```python
import os
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import x25519
from cryptography.hazmat.primitives.ciphers.aead import AESGCM
from cryptography.hazmat.primitives.kdf.hkdf import HKDF

def derive(private_key, peer):
    return HKDF(hashes.SHA256(), 32, None, b"ex1").derive(private_key.exchange(peer))

alice, bob = x25519.X25519PrivateKey.generate(), x25519.X25519PrivateKey.generate()
nonce = os.urandom(12)
box = AESGCM(derive(alice, bob.public_key())).encrypt(nonce, b"hello bob", None)
print(AESGCM(derive(bob, alice.public_key())).decrypt(nonce, box, None))
```

```text
b'hello bob'
```

The nonce is not secret and travels with the ciphertext.

</details>

## 2. 🟡 A short verification code

**Task:** derive from the transcript a six-digit code that the participants can compare by voice. Show that with a middleman the codes differ.

**Expected result:**

```text
True False
```

<details><summary>Hint</summary>

Hash the two public keys in a fixed order.

</details>

<details><summary>Solution</summary>

```python
import hashlib
from cryptography.hazmat.primitives.asymmetric import x25519

def code(a, b):
    data = b"".join(sorted([a.public_bytes_raw(), b.public_bytes_raw()]))
    return f"{int.from_bytes(hashlib.sha256(data).digest()[:4], 'big') % 10**6:06d}"

alice, bob, mallory = (x25519.X25519PrivateKey.generate().public_key() for _ in range(3))
honest = code(alice, bob) == code(bob, alice)
attacked = code(alice, mallory) == code(mallory, bob)
print(honest, attacked)
```

```text
True False
```

This is how keys are compared in messengers. A match during an attack is possible with a probability of about one in a million per attempt; to stop a middleman from searching for keys in advance, real protocols first make a commitment.

</details>

## 3. 🔴 Breaking a small group

**Task:** given `p = 23`, `g = 5`, `A = 8`, `B = 19`, find the shared secret by exhaustive search.

**Expected result:**

```text
6 2
```

<details><summary>Hint</summary>

Find `a` such that `g^a ≡ A`.

</details>

<details><summary>Solution</summary>

```python
def crack(p, g, A, B):
    a = next(x for x in range(1, p) if pow(g, x, p) == A)
    return a, pow(B, a, p)

print(*crack(23, 5, 8, 19))
```

```text
6 2
```

The search time grows exponentially with the number of bits of `p`; real groups have thousands of bits.

</details>
