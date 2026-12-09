---
title: "Applied protocols: advanced"
lang: en
track: cryptography
kind: module
doc: advanced
slug: 13-protocols
part: 3
tags: [security, cryptography, end-to-end-encryption, secret-sharing, zero-knowledge]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Applied protocols: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Double Ratchet

The Signal protocol joins the symmetric ratchet with a Diffie-Hellman ratchet: from time to time a new exchange is mixed into the root key. After that an attacker who stole the earlier state can no longer read the conversation.

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import x25519
from cryptography.hazmat.primitives.kdf.hkdf import HKDF

def mix(root, private_key, peer):
    return HKDF(hashes.SHA256(), 32, root, b"ratchet").derive(private_key.exchange(peer))

stolen_root = bytes(32)                    # the attacker has the current state
alice, bob = x25519.X25519PrivateKey.generate(), x25519.X25519PrivateKey.generate()

alice_root = mix(stolen_root, alice, bob.public_key())
bob_root = mix(stolen_root, bob, alice.public_key())
attacker = x25519.X25519PrivateKey.generate()
print(alice_root == bob_root, mix(stolen_root, attacker, bob.public_key()) == alice_root)
```

```text
True False
```

The initial secret with an offline peer comes from X3DH, or PQXDH in the post-quantum variant: the recipient publishes a bundle of public keys in advance.

## Groups

Pairwise encryption scales poorly with the number of participants. MLS (Messaging Layer Security, RFC 9420) builds a group key on a tree: adding and removing a member needs on the order of `log n` operations.

## Shamir's scheme: k of n

The secret is the constant term of a random polynomial of degree `k − 1`, the shares are its points. Any `k` points restore the polynomial, `k − 1` give nothing.

```python
import secrets

P = 2**127 - 1                             # a prime larger than the secret

def split(secret, threshold, parts):
    coefficients = [secret] + [secrets.randbelow(P) for _ in range(threshold - 1)]
    def f(x):
        return sum(c * pow(x, i, P) for i, c in enumerate(coefficients)) % P
    return [(x, f(x)) for x in range(1, parts + 1)]

def join(shares):
    secret = 0
    for x_i, y_i in shares:
        weight = 1
        for x_j, _ in shares:
            if x_j != x_i:
                weight = weight * x_j * pow(x_j - x_i, -1, P) % P
        secret = (secret + y_i * weight) % P
    return secret

shares = split(123456789, threshold=3, parts=5)
print(join(shares[:3]), join([shares[0], shares[2], shares[4]]))
print(join(shares[:2]) == 123456789)
```

```text
123456789 123456789
False
```

## Commitments

First a commitment is published, later the value is opened. It must hide the value and not allow it to be changed.

```python
import hashlib
import hmac
import secrets

def commit(value):
    opening = secrets.token_bytes(32)
    return hmac.digest(opening, value, "sha256"), opening

def check(commitment, value, opening):
    return hmac.compare_digest(commitment, hmac.digest(opening, value, "sha256"))

commitment, opening = commit(b"heads")     # published before the coin is tossed
print(check(commitment, b"heads", opening), check(commitment, b"tails", opening))
```

```text
True False
```

## Best practices

- Use proven implementations of the Signal Protocol or MLS.
- Let users compare fingerprints and notify about key changes.
- Test recovery from shares before it is needed.

## Common mistakes

- ❌ A chat backup not encrypted with the user's key → ✅ it bypasses all end-to-end encryption.
- ❌ A threshold of 1 of n "for convenience" → ✅ that is just n copies of the secret.
- ❌ A commitment to a value from a small set without randomness → ✅ add randomness.

## Comparison with other tracks

The idea of a threshold is familiar from [distributed systems](../../../system-design/overview.en.md): a quorum tolerates the failure of some participants, and secret sharing also their dishonesty within the threshold.

## Related materials

- Next: [expert theory](expert.en.md)
- [Post-quantum cryptography](../12-post-quantum/overview.en.md)

## Sources

- [Signal: X3DH](https://signal.org/docs/specifications/x3dh/)
- [Signal: PQXDH](https://signal.org/docs/specifications/pqxdh/)
- [RFC 9420: Messaging Layer Security](https://www.rfc-editor.org/rfc/rfc9420)
