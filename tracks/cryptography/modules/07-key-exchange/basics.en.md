---
title: "Key exchange: basics"
lang: en
track: cryptography
kind: module
doc: basics
slug: 07-key-exchange
part: 2
tags: [security, cryptography, key-exchange, diffie-hellman, x25519, forward-secrecy]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Key exchange: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [public-key cryptography](../05-asymmetric-encryption/basics.en.md) · **Time:** ~1 h

## Why it matters

Two programs need a shared encryption key, and between them is a network somebody may be listening to. The key cannot be sent openly, but each side can be made to compute it itself.

## The idea on small numbers

There are public `p` and `g`. Each side picks a secret number and sends `g` to that power modulo `p`.

```python
p, g = 23, 5                 # public
a, b = 6, 15                 # secrets of Alice and Bob
A, B = pow(g, a, p), pow(g, b, p)
print(A, B)
print(pow(B, a, p), pow(A, b, p))
```

```text
8 19
2 2
```

Both sides got `2`. An eavesdropper sees `23, 5, 8, 19`; finding the secret requires a discrete logarithm, which is practically impossible for large numbers.

## X25519

The modern version of the same on an elliptic curve:

```python
from cryptography.hazmat.primitives.asymmetric import x25519

alice = x25519.X25519PrivateKey.generate()
bob = x25519.X25519PrivateKey.generate()
print(len(alice.public_key().public_bytes_raw()))
print(alice.exchange(bob.public_key()) == bob.exchange(alice.public_key()))
```

```text
32
True
```

## Keys from the secret

The result of the exchange is not used as a key directly: it goes through [HKDF](../04-password-storage/advanced.en.md), which also yields a separate key for each direction.

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import x25519
from cryptography.hazmat.primitives.kdf.hkdf import HKDF

alice = x25519.X25519PrivateKey.generate()
bob = x25519.X25519PrivateKey.generate()
shared = alice.exchange(bob.public_key())

okm = HKDF(hashes.SHA256(), length=64, salt=None, info=b"chat-v1").derive(shared)
client_to_server, server_to_client = okm[:32], okm[32:]
print(len(client_to_server), client_to_server != server_to_client)
```

```text
32 True
```

## Man in the middle

If nothing vouches for the public values, an attacker runs two separate exchanges and forwards the messages, reading them.

```python
from cryptography.hazmat.primitives.asymmetric import x25519

alice, bob, mallory = (x25519.X25519PrivateKey.generate() for _ in range(3))

# Mallory replaces both public keys with her own
alice_secret = alice.exchange(mallory.public_key())
bob_secret = bob.exchange(mallory.public_key())

print(alice_secret == mallory.exchange(alice.public_key()))
print(bob_secret == mallory.exchange(bob.public_key()))
print(alice_secret == bob_secret)
```

```text
True
True
False
```

Alice and Bob think they are talking to each other, while in fact each is talking to Mallory.

## Beginner mistakes

- ❌ Using the shared secret as an AES key → ✅ a KDF first.
- ❌ Assuming a key exchange protects against substitution → ✅ authentication is needed.
- ❌ Inventing your own `p` and `g` → ✅ standard groups or X25519.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Computer networks](../../../networks/overview.en.md)

## Sources

- [cryptography: X25519 key exchange](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/x25519/)
- [RFC 7748: Elliptic Curves for Security](https://www.rfc-editor.org/rfc/rfc7748)
